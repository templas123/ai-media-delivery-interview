#ifndef MEDIA_RUNTIME_H
#define MEDIA_RUNTIME_H

#include <stddef.h>
#include <stdint.h>

#ifdef _WIN32
#define MR_API __declspec(dllexport)
#else
#define MR_API __attribute__((visibility("default")))
#endif

#define MEDIA_RUNTIME_ABI_VERSION 1

#ifdef __cplusplus
extern "C" {
#endif

typedef struct MediaHandle MediaHandle;

enum MediaStatus {
    MEDIA_OK = 0,
    MEDIA_NOT_FOUND = 1,
    MEDIA_EDGE_UNAVAILABLE = 2,
    MEDIA_IO_ERROR = 3,
    MEDIA_INVALID_ARGUMENT = 4
};

MR_API int media_abi_version(void);

/* Optional. Without it the runtime uses its built-in default roots. */
MR_API int media_configure(const char* origin_root, const char* edge_root);

/* preferred_edge == NULL means "origin only". Otherwise the edge is tried first. */
MR_API int media_open(const char* media_id, const char* preferred_edge, MediaHandle** handle);

/* Copies up to buffer_size bytes. *bytes_read == 0 with MEDIA_OK means end of media. */
MR_API int media_read(MediaHandle* handle, unsigned char* buffer, size_t buffer_size, size_t* bytes_read);

MR_API int64_t media_total_size(const MediaHandle* handle);
MR_API const char* media_selected_source(const MediaHandle* handle);
MR_API void media_close(MediaHandle* handle);

/* Message of the last failure on the calling thread. */
MR_API const char* media_last_error(void);

/* Counters used by maintainers' diagnostics. */
MR_API int64_t media_diag_bytes_loaded_during_open(void);
MR_API int64_t media_diag_bytes_served(void);
MR_API int64_t media_diag_open_handles(void);
MR_API void media_diag_reset(void);

#ifdef __cplusplus
}
#endif

#endif
