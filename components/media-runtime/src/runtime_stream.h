#pragma once

#include <cstddef>
#include <cstdint>
#include <filesystem>
#include <vector>

// One open media item. Hands the content out in caller-sized pieces.
class RuntimeMediaStream {
public:
    // Opens the file and prepares it for reading.
    static int Open(const std::filesystem::path& file, RuntimeMediaStream& out);

    size_t Read(unsigned char* buffer, size_t size);
    int64_t TotalSize() const { return static_cast<int64_t>(data_.size()); }

private:
    std::vector<uint8_t> data_;
    size_t position_ = 0;
};
