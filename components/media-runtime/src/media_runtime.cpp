#include "media_runtime.h"

#include <exception>
#include <filesystem>
#include <memory>
#include <mutex>
#include <string>

#include "diagnostics.h"
#include "runtime_stream.h"

namespace fs = std::filesystem;

namespace {

constexpr const char* kDefaultOriginRoot = "sample-data/origin";
constexpr const char* kDefaultEdgeRoot = "sample-data/edges";

std::mutex g_config_mutex;
std::string g_origin_root = kDefaultOriginRoot;
std::string g_edge_root = kDefaultEdgeRoot;

thread_local std::string t_last_error;

int Fail(int status, const std::string& message) {
    t_last_error = message;
    return status;
}

bool IsSafeName(const char* name) {
    if (name == nullptr || *name == '\0')
        return false;
    const std::string value(name);
    return value.find_first_of("/\\:") == std::string::npos && value.find("..") == std::string::npos;
}

}  // namespace

struct MediaHandle {
    RuntimeMediaStream stream;
    std::string source;
};

extern "C" {

int media_abi_version(void) {
    return MEDIA_RUNTIME_ABI_VERSION;
}

int media_configure(const char* origin_root, const char* edge_root) {
    if (origin_root == nullptr || edge_root == nullptr)
        return Fail(MEDIA_INVALID_ARGUMENT, "origin_root and edge_root are required");

    std::lock_guard<std::mutex> lock(g_config_mutex);
    g_origin_root = origin_root;
    g_edge_root = edge_root;
    return MEDIA_OK;
}

int media_open(const char* media_id, const char* preferred_edge, MediaHandle** handle) {
    if (handle == nullptr)
        return Fail(MEDIA_INVALID_ARGUMENT, "handle is required");
    *handle = nullptr;

    if (!IsSafeName(media_id) || (preferred_edge != nullptr && !IsSafeName(preferred_edge)))
        return Fail(MEDIA_INVALID_ARGUMENT, "invalid media id or edge name");

    std::string origin_root;
    std::string edge_root;
    {
        std::lock_guard<std::mutex> lock(g_config_mutex);
        origin_root = g_origin_root;
        edge_root = g_edge_root;
    }

    try {
        const std::string file_name = std::string(media_id) + ".bin";
        auto result = std::make_unique<MediaHandle>();

        // Edge first; any miss or edge problem quietly continues with origin.
        if (preferred_edge != nullptr) {
            const fs::path edge_file = fs::path(edge_root) / preferred_edge / file_name;
            if (RuntimeMediaStream::Open(edge_file, result->stream) == MEDIA_OK) {
                result->source = std::string("edge:") + preferred_edge;
                diag::open_handles++;
                *handle = result.release();
                return MEDIA_OK;
            }
        }

        const fs::path origin_file = fs::path(origin_root) / file_name;
        const int status = RuntimeMediaStream::Open(origin_file, result->stream);
        if (status == MEDIA_NOT_FOUND)
            return Fail(status, "not found: " + file_name);
        if (status != MEDIA_OK)
            return Fail(status, "read failed: " + origin_file.string());

        result->source = "origin";
        diag::open_handles++;
        *handle = result.release();
        return MEDIA_OK;
    } catch (const std::exception& ex) {
        return Fail(MEDIA_IO_ERROR, ex.what());
    }
}

int media_read(MediaHandle* handle, unsigned char* buffer, size_t buffer_size, size_t* bytes_read) {
    if (handle == nullptr || buffer == nullptr || bytes_read == nullptr)
        return Fail(MEDIA_INVALID_ARGUMENT, "handle, buffer and bytes_read are required");

    *bytes_read = handle->stream.Read(buffer, buffer_size);
    return MEDIA_OK;
}

int64_t media_total_size(const MediaHandle* handle) {
    return handle == nullptr ? -1 : handle->stream.TotalSize();
}

const char* media_selected_source(const MediaHandle* handle) {
    return handle == nullptr ? "" : handle->source.c_str();
}

void media_close(MediaHandle* handle) {
    if (handle == nullptr)
        return;
    delete handle;
    diag::open_handles--;
}

const char* media_last_error(void) {
    return t_last_error.c_str();
}

int64_t media_diag_bytes_loaded_during_open(void) { return diag::bytes_loaded_during_open.load(); }
int64_t media_diag_bytes_served(void) { return diag::bytes_served.load(); }
int64_t media_diag_open_handles(void) { return diag::open_handles.load(); }

void media_diag_reset(void) {
    diag::bytes_loaded_during_open = 0;
    diag::bytes_served = 0;
}

}  // extern "C"
