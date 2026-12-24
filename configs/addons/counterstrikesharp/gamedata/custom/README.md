# gamedata/custom/

**In short:** this folder is where you add your own signatures and offsets. Put a `.json` file
here and CounterStrikeSharp uses it on top of its own gamedata. Nothing here is ever overwritten
by an update.

## Why this folder exists

CS2 has no names for its internal functions, so CounterStrikeSharp finds them by a byte pattern
(a *signature*) or a number (an *offset*). The list of those is `../gamedata.json`.

That file is **replaced automatically** when the gamedata feed has a newer one, which is how a
server keeps working after a CS2 update. So if you edit `gamedata.json` by hand, your change is
gone after the next update.

This folder is the answer: your entries live in their own file, the update never touches it,
and at startup the two are combined.

```
gamedata/gamedata.json        maintained by CounterStrikeSharp, replaced on update
gamedata/custom/*.json        yours, never touched      <- you are here
gamedata/<plugin>.json        a plugin's own gamedata, not affected by this folder
```

## When to use it

| You want to | Do this |
|---|---|
| add a function or offset your plugin needs and CounterStrikeSharp does not have | add the entry in a file here |
| fix a core signature that broke after a CS2 update, before the feed has it | override just that entry here, with `_gameVersion` |
| change a plugin's gamedata (`gamedata/<plugin>.json`) | not here: edit that plugin's file |

## Quick start

1. Copy `example.json.txt` to a new file ending in `.json`, for example `my-signatures.json`.
   (`example.json.txt` itself is not loaded: only `*.json` files are read.)
2. Replace its entries with **only your own**:

   ```json
   {
     "_gameVersion": "1.42.0.2",
     "MyPlugin_SomeFunction": {
       "signatures": { "library": "server", "linux": "48 8B ...", "windows": "40 53 ..." }
     }
   }
   ```

   - The name (`MyPlugin_SomeFunction`) is the key your plugin asks for, e.g.
     `GameData.GetSignature("MyPlugin_SomeFunction")`.
   - `library` is the game module the function is in, almost always `server`.
   - `?` in a signature matches any byte.
   - To switch one entry off without deleting it, put `_` in front of its name (`"_Host_Say"`).
   - `_gameVersion` is optional, see below. Set it to the version your server runs
     (`PatchVersion` in `game/csgo/steam.inf`).

3. Restart the server.
4. Check that it worked:
   - the server log has one line per entry:
     `Gamedata override: MyPlugin_SomeFunction [added; signatures] <- custom/my-signatures.json`
   - `css_gamedata` in the server console lists a signature that was **not** found, with
     `[gamedata/custom/my-signatures.json]` next to it. Nothing listed means all were found.

**Do not copy the whole `gamedata.json` into this folder.** Every key in a file here overrides
the core one, so a full copy freezes all of them: after a CS2 update your old copy keeps winning
over the updated file from the feed. Offsets are the dangerous part, because they cannot be
checked and a stale one is used as it is.

## How files are applied

Every `*.json` file here is layered on top of `gamedata.json` at startup, in file-name order
(later files win), by both the native side and managed plugins.

```json
{
  "_gameVersion": "1.42.0.2",
  "Host_Say": {
    "signatures": { "linux": "55 48 89 E5 41 57 ..." }
  },
  "MyExtraFunction": {
    "signatures": { "library": "server", "linux": "48 8B ...", "windows": "40 53 ..." }
  }
}
```

- **Per field.** Only the fields you write are replaced. Above, `Host_Say` keeps its Windows
  signature and library from `gamedata.json`. This applies to `signatures`, `offsets`,
  `patches` and `vtable`.
- **New keys** that `gamedata.json` does not have are added.
- **`_gameVersion` (optional)** pins the file to one game build (`steam.inf` PatchVersion;
  `"1.42.0.2"` and `"14202"` are the same). On any other build the whole file is skipped and
  `gamedata.json` applies, so an override written for an old build cannot outlive a CS2 update.
  Without it, the file always applies. Recommended for anything that overrides a core key.
- Keys starting with `_` are notes/metadata and are ignored.
- An entry that is not a JSON object is ignored with a warning. A file that is not valid JSON is
  skipped whole, with an error in the server log.

## What is checked, and what is not

- **Found is not the same as correct.** A signature is only tested for matching *something* in
  the game binary. A pattern that is too short or too general can match a different function,
  and it is then used without a warning. Make signatures long enough to match exactly one place.
- An overridden **signature** that does not resolve while the `gamedata.json` one does is not
  applied; the core signature stays and the server log says which file and key.
- A signature for a **new key** that does not resolve is still added, with a warning. It fails
  when something uses it.
- **Offsets and patches are not checked.** They are applied as written.
- Only this server's platform is checked: a `windows` signature is not tested on Linux.
- A core key you override no longer falls back to its vtable slot when its signature fails.

## You maintain what you put here

The gamedata feed only updates `gamedata.json`. Entries in this folder are yours: after a CS2
update they may need to be found again. With `_gameVersion` set, an outdated file is skipped
and logged (`Gamedata: skipping custom/my-signatures.json: pinned to game build ...`) instead of
being used on a build it was not made for; a key that exists only in that file is then missing
until you update it.

## Log lines

| Line | Meaning |
|---|---|
| `Gamedata override: Key [signatures.linux] <- custom/x.json` | applied |
| `Gamedata override: Key [added; signatures] <- custom/x.json` | new key added |
| `Gamedata: skipping custom/x.json: pinned to game build ...` | `_gameVersion` is another build |
| `Gamedata: skipping custom/x.json, it is not valid JSON` | fix the file |
| `Gamedata: custom/x.json: Key linux signature does not resolve, keeping the core gamedata.json one` | your override was not used |
| `Gamedata: custom/x.json: Key linux signature does not resolve` | new key, will fail on use |

## Other files

`_rescued.json` is written by the updater: when it replaces a `gamedata.json` that was edited by
hand, keys the feed does not have are moved here (and the old file is copied to
`../backup/`). Keep it, edit it, or delete it.

Plugin gamedata files (`gamedata/<plugin>.json`) are not affected by this folder.
