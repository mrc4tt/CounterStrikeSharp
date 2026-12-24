# Host-architecture unit tests. Built only when -DBUILD_CSS_TESTS=ON.
#
# These tests deliberately do NOT link against the main counterstrikesharp
# target -- that would drag in hl2sdk-cs2, spdlog, protobuf, dotnet host, and
# metamod. Each test mirrors the production logic it exercises and is
# self-contained; see the comment at the top of each test_*.cpp for details.
#
# Catch2 is consumed via its amalgamated single-source shipped in the upstream
# Catch2 repo (libraries/Catch2 submodule, pinned to v3.5.4). That keeps the
# compile a single clang++ invocation -- no need to configure Catch2's full
# CMake project, which would conflict with the dyncall pre-3.5 cmake_minimum.

set(CATCH2_AMALG_DIR ${CMAKE_SOURCE_DIR}/libraries/Catch2/extras)

add_executable(css_unit_tests
    test_timer_system_startup.cpp
    test_khook_semantics.cpp
    test_signature_pattern.cpp
    test_gamedata_signature_check.cpp
    test_gamedata_vtable.cpp
    test_gamedata_custom.cpp
    test_gamedata_plugin_update.cpp
    test_gamedata_update_guard.cpp
    test_gamedata_upload.cpp
    test_gamedata_binaries.cpp
    test_metamod_build.cpp
    ${CMAKE_SOURCE_DIR}/src/core/gamedata_signature.cpp
    ${CMAKE_SOURCE_DIR}/src/core/gamedata_update_guard.cpp
    ${CMAKE_SOURCE_DIR}/libraries/tweetnacl/tweetnacl.c
    ${CMAKE_SOURCE_DIR}/libraries/metamod-source/third_party/khook/src/ranges.cpp
    ${CATCH2_AMALG_DIR}/catch_amalgamated.cpp
)

target_include_directories(css_unit_tests PRIVATE
    ${CATCH2_AMALG_DIR}
    ${CMAKE_SOURCE_DIR}/src
    # nlohmann/json.hpp, for the gamedata signature check.
    ${CMAKE_SOURCE_DIR}/libraries
    # khook.hpp only. Not KHOOK_STANDALONE, so every KHOOK_API entry point is an
    # inline forwarder to KHook::__exported__khook -- the test defines that symbol
    # and points it at a mock, so no khook/safetyhook/Zydis build is needed.
    ${CMAKE_SOURCE_DIR}/libraries/metamod-source/third_party/khook/include
    ${CMAKE_SOURCE_DIR}/libraries/metamod-source/third_party/khook/src
)

target_compile_features(css_unit_tests PRIVATE cxx_std_17)

# Run the binary with --reporter=console; CTest will surface failures.
add_test(NAME css_unit_tests COMMAND css_unit_tests)
