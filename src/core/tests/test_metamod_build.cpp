// The Metamod build gate in Load() (core/metamod_build.h): a build number below 1463 is
// refused, and anything that carries no build number is let through instead of guessed at.

#include "catch_amalgamated.hpp"

#include "core/metamod_build.h"

using namespace counterstrikesharp::metamod_build;

TEST_CASE("metamod build number is read from the version convar", "[metamod_build]")
{
    CHECK(Parse("2.0.0-dev+1467") == 1467);
    CHECK(Parse("2.0.0-dev+1467V") == 1467);
    CHECK(Parse("2.0.0-dev+1502") == 1502);
    CHECK(Parse("2.0.0-dev+7") == 7);

    CHECK_FALSE(Parse("").has_value());
    CHECK_FALSE(Parse("2.0.0").has_value());
    CHECK_FALSE(Parse("2.0.0-manual").has_value());
    CHECK_FALSE(Parse("2.0.0-dev+").has_value());
    CHECK_FALSE(Parse("2.0.0-dev+abc").has_value());
    CHECK_FALSE(Parse("2.0.0-dev+123456789").has_value());
}

TEST_CASE("only a known build below the minimum is too old", "[metamod_build]")
{
    CHECK(IsTooOld("2.0.0-dev+1462"));
    CHECK(IsTooOld("2.0.0-dev+1400V"));

    CHECK_FALSE(IsTooOld("2.0.0-dev+1463"));
    CHECK_FALSE(IsTooOld("2.0.0-dev+1502"));
    CHECK_FALSE(IsTooOld("2.0.0-manual"));
    CHECK_FALSE(IsTooOld("2.0.0"));
    CHECK_FALSE(IsTooOld(""));
}
