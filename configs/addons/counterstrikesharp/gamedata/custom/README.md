# gamedata/custom/

Your own signatures and offsets for CounterStrikeSharp's **core** gamedata go here, not into
`../gamedata.json`. The auto-updater replaces `gamedata.json` whenever the feed publishes a new
one; it never touches this folder.

## Quick start

1. Create a file in this folder, for example `my-signatures.json`. Any name ending in `.json`.
2. Put **only your own entries** in it:

   ```json
   {
     "_gameVersion": "1.42.0.2",
     "MyExtraFunction": {
       "signatures": { "library": "server", "linux": "48 8B ...", "windows": "40 53 ..." }
     }
   }
   ```

3. Restart the server.
4. Check the server log for `Gamedata override: MyExtraFunction [added; signatures] <- custom/my-signatures.json`,
   and run `css_gamedata` in the server console: a signature that does not resolve is listed
   there with `[gamedata/custom/my-signatures.json]` next to it.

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
