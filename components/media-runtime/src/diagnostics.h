#pragma once

#include <atomic>
#include <cstdint>

namespace diag {
inline std::atomic<int64_t> bytes_loaded_during_open{0};
inline std::atomic<int64_t> bytes_served{0};
inline std::atomic<int64_t> open_handles{0};
}  // namespace diag
