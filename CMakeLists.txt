cmake_minimum_required(VERSION 3.18)

# You must set ASM, otherwise CMAKE_ASM_COMPILE_OBJECT will not work on MSVC
project(counterstrikesharp C CXX ASM)

include("makefiles/submodules.cmake")
include("makefiles/shared.cmake")

set(CMAKE_POLICY_VERSION_MINIMUM 3.5)
set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")


add_subdirectory(libraries/spdlog)
add_subdirectory(libraries/dyncall)


include("makefiles/protobuf.cmake")

set(SOURCE_FILES
    libraries/hl2sdk-cs2/public/tier0/memoverride.cpp
    src/mm_plugin.cpp
    src/mm_plugin.h
    libraries/hl2sdk-cs2/tier0_perproject/convar.cpp
    libraries/hl2sdk-cs2/tier0_perproject/keyvalues3.cpp
    libraries/hl2sdk-cs2/entity2/entityidentity.cpp
    libraries/hl2sdk-cs2/entity2/entitysystem.cpp
    libraries/hl2sdk-cs2/entity2/entitykeyvalues.cpp
    libraries/dotnet/hostfxr.h
    libraries/dotnet/coreclr_delegates.h
    # SourceHook, vendored from metamod-source @ a168fc2a (last commit before
    # "Introduce KHook" deleted core/sourcehook). Metamod 2.0 / plugin API 18 no
    # longer ships it; we host a private CSourceHookImpl in globals.cpp so SH_*
    # hooks stay available next to KHook.
    libraries/sourcehook/sourcehook.cpp
    libraries/sourcehook/sourcehook_impl_chookidman.cpp
    libraries/sourcehook/sourcehook_impl_chookmaninfo.cpp
    libraries/sourcehook/sourcehook_impl_cvfnptr.cpp
    libraries/sourcehook/sourcehook_impl_cproto.cpp
    src/scripting/dotnet_host.h
    src/scripting/dotnet_host.cpp
    src/core/utils.h
    src/core/globals.h
    src/core/globals.cpp
    src/core/khook_verified.h
    src/core/khook_verified.cpp
    src/core/coreconfig.h
    src/core/coreconfig.cpp
    src/core/gamedata_custom.h
    src/core/gameconfig.h
    src/core/gameconfig.cpp
    src/core/gameconfig_updater.h
    src/core/gameconfig_updater.cpp
    src/core/gamedata_signature.h
    src/core/gamedata_signature.cpp
    src/core/gamedata_update_guard.h
    src/core/gamedata_update_guard.cpp
    src/core/gamedata_update_status.h
    src/core/gamedata_upload.h
    libraries/tweetnacl/tweetnacl.c
    src/core/gamedata_vtable.h
    src/core/vtable_fallback.h
    src/core/vtable_fallback.cpp
    src/core/log.h
    src/core/log.cpp
    src/core/fatal_reporter.h
    src/core/fatal_reporter.cpp
    src/core/css_crash_context.h
    src/core/crash_recorder.h
    src/core/crash_recorder.cpp
    src/scripting/script_engine.h
    src/scripting/script_engine.cpp
    src/core/global_listener.h
    src/scripting/callback_manager.h
    src/scripting/callback_manager.cpp
    src/core/managers/event_manager.h
    src/core/managers/event_manager.cpp
    src/core/timer_system.h
    src/core/timer_system.cpp
    src/core/tick_scheduler.h
    src/core/tick_scheduler.cpp
    src/scripting/autonative.h
    src/scripting/natives/natives_engine.cpp
    src/scripting/natives/natives_callbacks.cpp
    src/core/managers/player_manager.h
    src/core/managers/player_manager.cpp
    src/scripting/natives/natives_vector.cpp
    src/scripting/natives/natives_timers.cpp
    src/utils/virtual.h
    src/scripting/natives/natives_events.cpp
    src/core/memory.cpp
    src/core/memory.h
    src/core/managers/con_command_manager.cpp
    src/core/managers/con_command_manager.h
    src/core/managers/convar_manager.cpp
    src/core/managers/convar_manager.h
    src/scripting/natives/natives_commands.cpp
    src/scripting/natives/natives_convars.cpp
    src/core/memory_module.h
    src/core/memory_module.cpp
    src/core/cs2_sdk/interfaces/cgameresourceserviceserver.h
    src/core/cs2_sdk/interfaces/cs2_interfaces.h
    src/core/cs2_sdk/interfaces/cs2_interfaces.cpp
    src/core/cs2_sdk/interfaces/navphysicsinterface.h
    src/core/cs2_sdk/interfaces/navphysicsinterface.cpp
    src/core/cs2_sdk/schema.h
    src/core/cs2_sdk/schema.cpp
    src/core/hooks.h
    src/core/dynamic_hook.h
    src/core/dynamic_hook.cpp
    src/core/function.cpp
    src/core/function.h
    src/scripting/natives/natives_memory.cpp
    src/scripting/natives/natives_schema.cpp
    src/scripting/natives/natives_fastpath.cpp
    src/scripting/natives/natives_entities.cpp
    src/scripting/natives/natives_voice.cpp
    src/scripting/natives/natives_metamod.cpp
    src/scripting/natives/natives_cvariant.cpp
    src/scripting/natives/natives_cutil.cpp
    src/core/managers/entity_manager.cpp
    src/core/managers/entity_manager.h
    src/core/cstv_stoprecord_fix.cpp
    src/core/cstv_stoprecord_fix.h
    src/core/managers/chat_manager.cpp
    src/core/managers/chat_manager.h
    src/core/managers/server_manager.cpp
    src/core/managers/server_manager.h
    src/scripting/natives/natives_server.cpp
    src/scripting/natives/natives_usermessages.cpp
    libraries/nlohmann/json.hpp
    src/core/managers/voice_manager.cpp
    src/core/managers/voice_manager.h
    src/core/managers/usermessage_manager.cpp
    src/core/managers/usermessage_manager.h
    src/scripting/natives/natives_raytrace.cpp
    src/scripting/natives/natives_dynamichooks.cpp
    src/core/game_system.h
    src/core/game_system.cpp
    src/core/UserMessage.h
    src/core/UserMessage.cpp
    src/core/recipientfilters.h
    src/core/customhudlayout.cpp
    src/core/customhudlayout.h
    src/scripting/natives/natives_customhud.cpp
)

add_library(${PROJECT_NAME} SHARED ${SOURCE_FILES} ${NATIVES_SOURCES} ${CONVERSIONS_SOURCES} ${CONVERSIONS_HEADERS})

target_include_directories(
    ${PROJECT_NAME}
    PUBLIC
    ${CMAKE_CURRENT_SOURCE_DIR}/src
    ${CMAKE_CURRENT_SOURCE_DIR}/src/core/cs2_sdk
    ${CMAKE_CURRENT_SOURCE_DIR}/libraries
)

if(LINUX)
    include("makefiles/linux.base.cmake")

    set_target_properties(${PROJECT_NAME} PROPERTIES
                          PREFIX ""
                          LIBRARY_OUTPUT_DIRECTORY "${CMAKE_BINARY_DIR}/addons/counterstrikesharp/bin/linuxsteamrt64"
    )

    # Localize every symbol except the two the outside world resolves by name.
    # spdlog is header-only and compiles a global logger-registry singleton into
    # this .so; with default ELF visibility that singleton is exported and the
    # dynamic linker merges it with the CS2 server's own spdlog registry. The
    # engine then re-registers its "RayTrace" logger into our already-populated
    # registry -> spdlog_ex "logger ... already exists" -> std::terminate.
    # The version script keeps our spdlog (and dyncall/protobuf/sdk) private.
    target_link_options(${PROJECT_NAME} PRIVATE
                        "-Wl,--version-script=${CMAKE_CURRENT_SOURCE_DIR}/makefiles/exports.ver")
    # target_link_options alone does not make the version script a dependency of
    # the link step: editing exports.ver would leave the previously linked .so in
    # place and the change would only appear after an unrelated recompile (or a
    # clean build). Declare it so a touched exports.ver relinks.
    set_property(TARGET ${PROJECT_NAME} APPEND PROPERTY LINK_DEPENDS
                 "${CMAKE_CURRENT_SOURCE_DIR}/makefiles/exports.ver")
elseif(WIN32)
    include("makefiles/windows.base.cmake")
    set_target_properties(${PROJECT_NAME} PROPERTIES
                          PREFIX ""
                          LIBRARY_OUTPUT_DIRECTORY "${CMAKE_BINARY_DIR}/addons/counterstrikesharp/bin/win64"
    )
endif()

# Libraries
target_link_libraries(${PROJECT_NAME} ${COUNTER_STRIKE_SHARP_LINK_LIBRARIES} Protobufs)

add_custom_command(
    TARGET ${PROJECT_NAME} PRE_BUILD
    COMMAND ${CMAKE_COMMAND} -E copy_directory
    ${CMAKE_SOURCE_DIR}/configs ${CMAKE_BINARY_DIR}
)

# Host-architecture unit tests. Opt-in: configure with -DBUILD_CSS_TESTS=ON to
# build the css_unit_tests target, then run via `ctest --output-on-failure`.
# CI builds the production target and the tests in separate jobs so a test
# failure can't block release artifact upload, and a release build doesn't pay
# the extra compile cost.
option(BUILD_CSS_TESTS "Build host-arch C++ unit tests" OFF)
if(BUILD_CSS_TESTS)
    enable_testing()
    add_subdirectory(src/core/tests)
endif()
