#include "runtime_stream.h"

#include <algorithm>
#include <cstring>
#include <fstream>

#include "diagnostics.h"
#include "media_runtime.h"

namespace fs = std::filesystem;

int RuntimeMediaStream::Open(const fs::path& file, RuntimeMediaStream& out) {
    std::error_code ec;
    if (!fs::is_regular_file(file, ec))
        return MEDIA_NOT_FOUND;

    const auto size = fs::file_size(file, ec);
    if (ec)
        return MEDIA_IO_ERROR;

    std::ifstream in(file, std::ios::binary);
    if (!in)
        return MEDIA_IO_ERROR;

    out.data_.resize(static_cast<size_t>(size));
    if (size > 0 && !in.read(reinterpret_cast<char*>(out.data_.data()), static_cast<std::streamsize>(size)))
        return MEDIA_IO_ERROR;

    diag::bytes_loaded_during_open += static_cast<int64_t>(size);
    out.position_ = 0;
    return MEDIA_OK;
}

size_t RuntimeMediaStream::Read(unsigned char* buffer, size_t size) {
    const size_t count = std::min(size, data_.size() - position_);
    if (count > 0)
        std::memcpy(buffer, data_.data() + position_, count);
    position_ += count;
    diag::bytes_served += static_cast<int64_t>(count);
    return count;
}
