cmake_minimum_required(VERSION 3.16)
set(CMAKE_CXX_SCAN_FOR_MODULES OFF)
project(media_runtime CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_VISIBILITY_PRESET hidden)

add_library(media_runtime SHARED
    src/media_runtime.cpp
    src/runtime_stream.cpp)

target_include_directories(media_runtime
    PUBLIC include
    PRIVATE src)

if(WIN32)
    set_target_properties(media_runtime PROPERTIES PREFIX "")
endif()
