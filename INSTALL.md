# Installation

## New server

1. Install [Metamod:Source](https://www.sourcemm.net/) for CS2, build 1463 or newer ([step-by-step guide](https://cs2.poggu.me/metamod/installation/)).
2. Download the newest release from the [releases page](https://github.com/mrc4tt/CounterStrikeSharp/releases). For a first install, take a zip with the .NET runtime:

   | Zip | When |
   | --- | --- |
   | `counterstrikesharp-with-runtime-<linux or windows>-<version>.zip` | First install, and whenever you are unsure |
   | `counterstrikesharp-with-runtime-slim-<linux or windows>-<version>.zip` | Same, smaller, without ASP.NET Core. Not for plugins that run a web server |
   | `counterstrikesharp-<linux or windows>-<version>.zip` | Updating, when the .NET version is unchanged |

   A .NET runtime installed on the machine itself is not used. CounterStrikeSharp only looks in its own `dotnet/` folder.
3. Extract the `addons` folder into `game/csgo/` on the server.
4. Linux only: install `libicu` (Debian and Ubuntu: `apt install libicu-dev`). Without it the server starts, but translations and `css_lang` do not work.
5. Start the server. A good start begins with `CounterStrikeSharp v<version> starting` and, after the plugin table, ends with `Ready: <number> engine hooks installed`.

## Updating

Stop the server, extract the new zip over the old files and start it again. Your settings and plugins stay: the zip only contains `*.example.json` configs.

If the console says `This version needs .NET ...`, delete `addons/counterstrikesharp/dotnet` and extract a `with-runtime` zip.

## Switching from upstream CounterStrikeSharp

1. Stop the server and back up `addons/counterstrikesharp`.
2. Delete these folders in `addons/counterstrikesharp`: `api`, `bin`, `dotnet`.
3. Keep `configs` and `plugins`, `shared` if you have it, and `gamedata/custom` if you have it.
4. Extract a `with-runtime` zip into `game/csgo/` and start the server.

Plugins do not need to be rebuilt. In January 2027 the public API was compared with upstream 1.0.381, and everything in it is here, so a plugin compiled against upstream's `CounterStrikeSharp.API` package runs on this fork as it is.

Older plugins also find many members that Valve moved since they were built. `css_doctor` shows which API version each plugin was built against, and names what it uses that no longer exists.

Upstream's 2.0 previews are a different API. Plugins built for them do not run here.

## Something is wrong

| What you see | What to do |
| --- | --- |
| `meta list` does not show CounterStrikeSharp | Metamod is not loaded or is too old. A CS2 update can overwrite `gameinfo.gi`, which removes Metamod |
| `The .NET runtime is not installed` | Install a `with-runtime` zip |
| `This version needs .NET ...` | Delete the `dotnet` folder and install a `with-runtime` zip |
| `libicu is not installed` | Install `libicu` and restart |
| A plugin says `FAILED` in the table | The report above the table says why |
| Anything else | Run `css_doctor` in the server console and include the output when you ask for help on [Discord](https://discord.gg/zuQN3U2ZEh) |

Run `css` in the server console for the version and a list of commands.
