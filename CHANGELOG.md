## What's Changed in v1.0.414
* Merge pull request #82 from mrc4tt/perf/lazy-module-bytes in [#82](https://github.com/mrc4tt/CounterStrikeSharp/pull/82) ([b4084a6](https://github.com/mrc4tt/CounterStrikeSharp/commit/b4084a6e845ce0e13767dc083dfeb4569d31dc3d))
* perf(native): read module bytes from disk on first fallback scan, not at load ([5ae7d25](https://github.com/mrc4tt/CounterStrikeSharp/commit/5ae7d25a5eb721caa64967e4c0ba025817be985d))
* Merge pull request #81 from mrc4tt/fix/cstv-stoprecord-flush in [#81](https://github.com/mrc4tt/CounterStrikeSharp/pull/81) ([51ab3be](https://github.com/mrc4tt/CounterStrikeSharp/commit/51ab3be747ef4682064888b7a05c341f638f853f))
* fix(cstv): key is CHLTVServerAsync_FlushPendingFrames, signatures from the pipeline ([72e1d01](https://github.com/mrc4tt/CounterStrikeSharp/commit/72e1d01ce2440c5d65f998a67b23820d1b4d2363))
* refactor(cstv): rename the option to CstvStopRecordFixEnabled ([f4cf3da](https://github.com/mrc4tt/CounterStrikeSharp/commit/f4cf3da039939c491764446999b1fa225663b222))
* fix(cstv): windows signature for CHLTVServer_FlushPendingFrames ([76b2019](https://github.com/mrc4tt/CounterStrikeSharp/commit/76b2019cd7430efdd8cfc7984fd2f62f09ba57dc))
* fix(cstv): optional fix for the tv_stoprecord memory spike with tv_delay ([4e7ed26](https://github.com/mrc4tt/CounterStrikeSharp/commit/4e7ed26a3645bc4290a2208c10a259b5e8994afb))
* Merge pull request #80 from mrc4tt/fix/admin-add-player-to-group in [#80](https://github.com/mrc4tt/CounterStrikeSharp/pull/80) ([4465455](https://github.com/mrc4tt/CounterStrikeSharp/commit/44654552982360e351fd6ab4ba6ef82fe471c3a6))
* fix(admin): AddPlayerToGroup stores the group and keeps the group's flags ([869323c](https://github.com/mrc4tt/CounterStrikeSharp/commit/869323c69a936712d821ecfcc7a727bc98c70165))
* chore(deps): bump hl2sdk-cs2 ([0465b6a](https://github.com/mrc4tt/CounterStrikeSharp/commit/0465b6a44c86741b6d7f205c0599c38c38407d80))
* chore(deps): bump hl2sdk-cs2 ([9cf03bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/9cf03bb786f5035edaddedc6949b918226496a9a))
* gamedata: 14202 (auto-generated from CS2_VibeSignatures) ([641bdb0](https://github.com/mrc4tt/CounterStrikeSharp/commit/641bdb0bfae1043554a2a26419bbaf7b8852e922))
* chore(deps): bump Protobufs ([86fa819](https://github.com/mrc4tt/CounterStrikeSharp/commit/86fa8197e60678db3c7c6cab23086fa7067e0044))
* chore(deps): bump Protobufs ([14914b3](https://github.com/mrc4tt/CounterStrikeSharp/commit/14914b3107d8c647ac048a6aab62babdf5a57f6d))
* Merge pull request #79 from mrc4tt/fix/nextframe-log-maxplayers-cache in [#79](https://github.com/mrc4tt/CounterStrikeSharp/pull/79) ([6f30a21](https://github.com/mrc4tt/CounterStrikeSharp/commit/6f30a21755d92683a54d33682d31c2aede02bf09))
* fix(server): log NextFrame/NextWorldUpdate exceptions when they happen, stop caching MaxPlayers forever ([0264921](https://github.com/mrc4tt/CounterStrikeSharp/commit/02649216851bffe399b6761d70f1685d3c692e4c))
* Merge pull request #78 from mrc4tt/feat/gamedata-binary-match in [#78](https://github.com/mrc4tt/CounterStrikeSharp/pull/78) ([355b251](https://github.com/mrc4tt/CounterStrikeSharp/commit/355b25105fa811e7723a3b9b308d46ab41c9bd6f))
* fix(gamedata): build on Windows, warn once about changed binaries ([7de5a4b](https://github.com/mrc4tt/CounterStrikeSharp/commit/7de5a4b53686d67246a5d3074f6c8c93d81c2410))
* fix(gamedata): a vouched marker holds only while the compared binaries stand ([7b2f0b8](https://github.com/mrc4tt/CounterStrikeSharp/commit/7b2f0b885f4dd87635902e4dbe69ce92f771ad1b))
* feat(gamedata): check the feed's files are for this server's binaries ([677bac8](https://github.com/mrc4tt/CounterStrikeSharp/commit/677bac82169526a3e8cc6c84554550754c291a3f))
* Merge pull request #77 from mrc4tt/fix/dump-schema-null-print-console-bot in [#77](https://github.com/mrc4tt/CounterStrikeSharp/pull/77) ([450e728](https://github.com/mrc4tt/CounterStrikeSharp/commit/450e72849c7c783f57b35a64e75720cf01d5e560))
* test: PrintToConsole on a bot and on out-of-range slots ([d2d507a](https://github.com/mrc4tt/CounterStrikeSharp/commit/d2d507a44bfe91b54174f048d96cc066d7164fc7))
* fix: css_dump_schema null type info, PrintToConsole on bots ([3899173](https://github.com/mrc4tt/CounterStrikeSharp/commit/38991734554c74d1563cbe7fb89bb1033ba43c05))
* chore(deps): bump Protobufs ([362f8e8](https://github.com/mrc4tt/CounterStrikeSharp/commit/362f8e8efa4d47b607009450d3c650719a6292a8))
* chore(deps): bump Protobufs ([56b6f17](https://github.com/mrc4tt/CounterStrikeSharp/commit/56b6f171422baa07d574432011f70c3583641a61))
* chore(deps): bump Protobufs ([15267ac](https://github.com/mrc4tt/CounterStrikeSharp/commit/15267acd29ce52a9e8e89560b6f088b185c71250))
* chore(deps): bump Protobufs ([0fe3438](https://github.com/mrc4tt/CounterStrikeSharp/commit/0fe34380acafd9bac4274d2fa1c083e0cb37ade2))
* chore(deps): bump Protobufs ([f268b2b](https://github.com/mrc4tt/CounterStrikeSharp/commit/f268b2b0ef887ebda6b1871ac7f96759da2b9ca1))
* chore(deps): bump Protobufs ([811c17f](https://github.com/mrc4tt/CounterStrikeSharp/commit/811c17fe02c4cddda1cbd259950286b83eb5e495))
* chore(deps): bump Protobufs ([06c2402](https://github.com/mrc4tt/CounterStrikeSharp/commit/06c2402fd7bad37234d016ff1b3ca49392f3de8b))
* chore(deps): bump Protobufs ([2ffffc3](https://github.com/mrc4tt/CounterStrikeSharp/commit/2ffffc3dde65a528b68ed877e628d7ae933c2bf6))
* chore(deps): bump Protobufs ([dabcae1](https://github.com/mrc4tt/CounterStrikeSharp/commit/dabcae17d860afc0d2f14318d8bed0389a7c8170))
* chore(deps): bump Protobufs ([675b38a](https://github.com/mrc4tt/CounterStrikeSharp/commit/675b38af07c38e3ae42178efe17fa61b87b19997))
* chore(deps): bump Protobufs ([d1536c6](https://github.com/mrc4tt/CounterStrikeSharp/commit/d1536c61b9e376124bfce16d0ed7194faee15c87))
* chore(deps): bump Protobufs ([b1b1b97](https://github.com/mrc4tt/CounterStrikeSharp/commit/b1b1b9738766803c51a603f7d68b1b7bd53a045b))
* chore(deps): bump Protobufs ([76fb261](https://github.com/mrc4tt/CounterStrikeSharp/commit/76fb26180b11d635a5c0007bd7a62f0550ead4f6))
* Merge pull request #76 from mrc4tt/fix/remove-player-item-receiver in [#76](https://github.com/mrc4tt/CounterStrikeSharp/pull/76) ([411f70b](https://github.com/mrc4tt/CounterStrikeSharp/commit/411f70b69529e993ccc93507e7fd86d73b411fe5))
* feat(api): typed CPlayer_WeaponServices_RemovePlayerItem binding ([73ae352](https://github.com/mrc4tt/CounterStrikeSharp/commit/73ae3525ed609773148e84f7db309a0c43d2744d))
* fix(api): pass weapon services to RemovePlayerItem ([03cf031](https://github.com/mrc4tt/CounterStrikeSharp/commit/03cf0314025de6e47760e24de30ef6ff459d11ce))
* Merge pull request #75 from mrc4tt/fix/quiet-shutdown-unload-log in [#75](https://github.com/mrc4tt/CounterStrikeSharp/pull/75) ([9e60737](https://github.com/mrc4tt/CounterStrikeSharp/commit/9e60737668f16a51ea24c53f9e8ba23befc4f144))
* fix(log): keep plugin unload lines out of the log on shutdown ([f70145e](https://github.com/mrc4tt/CounterStrikeSharp/commit/f70145eb1303e81a6ee9ea364430ee55b8fbd863))
* chore(deps): bump metamod-source ([dfd7d7b](https://github.com/mrc4tt/CounterStrikeSharp/commit/dfd7d7b05ae0e25e8c722076cb13973da3984bb2))
* Merge pull request #74 from mrc4tt/docs/smoke-test-release-gate in [#74](https://github.com/mrc4tt/CounterStrikeSharp/pull/74) ([23473f3](https://github.com/mrc4tt/CounterStrikeSharp/commit/23473f3347493f4f036d568d879eb2a3daac9acb))
* docs(smoke): a release runs the smoke test first ([0c8f9a2](https://github.com/mrc4tt/CounterStrikeSharp/commit/0c8f9a2839beda0617fdb02bb357069f47b66bc9))
* Merge pull request #73 from mrc4tt/fix/gamedata-backup-prune in [#73](https://github.com/mrc4tt/CounterStrikeSharp/pull/73) ([e56585e](https://github.com/mrc4tt/CounterStrikeSharp/commit/e56585e871ff86430189c1943d7fe76590f7e6a2))
* feat(gamedata): set moved plugin offsets per key, keep no backups once confirmed ([9202929](https://github.com/mrc4tt/CounterStrikeSharp/commit/9202929bfe0d1014dfe1da862b64305532a7fb39))
* fix(gamedata): prune update backups once nothing can be rolled back ([6dd9018](https://github.com/mrc4tt/CounterStrikeSharp/commit/6dd9018be570519d427e0a15e1bd57958c2e8b3e))
* chore(deps): bump Protobufs ([098979d](https://github.com/mrc4tt/CounterStrikeSharp/commit/098979d609d7d46b4f95be4fd4ec644bea5cbf58))
* chore(deps): bump Protobufs ([87ab8b1](https://github.com/mrc4tt/CounterStrikeSharp/commit/87ab8b1197fc7392b1e600e5a72900fb34e7b599))

## What's Changed in v1.0.413
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 533a4c78 ([e831c48](https://github.com/mrc4tt/CounterStrikeSharp/commit/e831c489092805c8bce5cf01593c02e862988fc7))
* gamedata: 14201 (auto-generated from CS2_VibeSignatures) ([739731d](https://github.com/mrc4tt/CounterStrikeSharp/commit/739731d5257fed90ef414de16d87f0f25d90343a))
* fix(gamedata): find a key under either class separator (:: or _) ([66b4c84](https://github.com/mrc4tt/CounterStrikeSharp/commit/66b4c84f7ca3ff1b0dc8d13aec4e8c4e40a49110))
* chore(deps): bump Protobufs ([196e8bd](https://github.com/mrc4tt/CounterStrikeSharp/commit/196e8bda37ddd7dc76eb191b04f221dd95af4b40))
* Merge pull request #71 from mrc4tt/fix/raytrace-test-aabb-ducked-bot in [#71](https://github.com/mrc4tt/CounterStrikeSharp/pull/71) ([e922037](https://github.com/mrc4tt/CounterStrikeSharp/commit/e922037525096ec4a8868da2bddfb7d2ffb341e0))
* fix(tests): SteadyAllocation_DoesNotAccumulate no longer depends on the gen0 budget ([eba10f3](https://github.com/mrc4tt/CounterStrikeSharp/commit/eba10f3b9c74e745dcd87207a1bf8466b8f7986c))
* fix(tests): Trace_AABB compares against the pawn's hull, not a fixed 72 ([8bb3a74](https://github.com/mrc4tt/CounterStrikeSharp/commit/8bb3a74b411987511f60d885da3135b73d4249a6))
* gamedata: 14200 (auto-generated from CS2_VibeSignatures) ([8fa136b](https://github.com/mrc4tt/CounterStrikeSharp/commit/8fa136b2275a50b43d64c07a77f08a4a9593a58f))
* Merge pull request #70 from mrc4tt/fix/raytrace-test-trace-down in [#70](https://github.com/mrc4tt/CounterStrikeSharp/pull/70) ([0ad8816](https://github.com/mrc4tt/CounterStrikeSharp/commit/0ad88162d0e886878167b2bd046d4427017aab80))
* fix(tests): trace down in Trace_TraceShape instead of level from the bot's feet ([7b991f4](https://github.com/mrc4tt/CounterStrikeSharp/commit/7b991f439121b1f2da0290bb0e8bd12658d33710))
* Merge pull request #64 from mrc4tt/feat/player-language-geoip in [#64](https://github.com/mrc4tt/CounterStrikeSharp/pull/64) ([af980a3](https://github.com/mrc4tt/CounterStrikeSharp/commit/af980a36929f03e4b72b1c9e4e9a0089eafb0c24))
* fix(translations): limit the remembered GeoIP language guesses ([63e167c](https://github.com/mrc4tt/CounterStrikeSharp/commit/63e167c874f575c6019e0200c0477c146dd396d9))
* refactor(translations): move the GeoIP settings to configs/geoip.json ([4dbd975](https://github.com/mrc4tt/CounterStrikeSharp/commit/4dbd9757f544c8d8a0548d8b5b66cab1eb8b71a5))
* feat(translations): guess a player's language from their country (GeoIP) ([38b1ff3](https://github.com/mrc4tt/CounterStrikeSharp/commit/38b1ff3efed1220e74126d29ac02c8f5afa71aec))
* test(memory): steady Vector allocation does not accumulate native buffers ([b92fca9](https://github.com/mrc4tt/CounterStrikeSharp/commit/b92fca93dae17a725ec5cd5a7d5d5941eac72d49))
* Merge pull request #62 from mrc4tt/feat/plugin-native-library-fallback in [#62](https://github.com/mrc4tt/CounterStrikeSharp/pull/62) ([66a3ad1](https://github.com/mrc4tt/CounterStrikeSharp/commit/66a3ad1a9a1294d208196ec545c314c4a7432297))
* Merge branch 'feat/memstats' into feat/plugin-native-library-fallback ([19ebbfe](https://github.com/mrc4tt/CounterStrikeSharp/commit/19ebbfed3950d40f15819a12dece2426f4623491))
* fix(plugins): one shadow copy per native library version, not per load context ([bfe203d](https://github.com/mrc4tt/CounterStrikeSharp/commit/bfe203d99f0b8bf5f4881878fda5d5ac23fda5ad))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 d65eadbe ([b267649](https://github.com/mrc4tt/CounterStrikeSharp/commit/b267649cf87661b0937fa5d46a76c970032c24ac))
* feat(plugins): find a plugin's native libraries under runtimes/<rid>/native ([d55e038](https://github.com/mrc4tt/CounterStrikeSharp/commit/d55e038a7d0c5fc9035ca8082faf2e80800a0b0f))
* Merge pull request #68 from mrc4tt/feat/memstats in [#68](https://github.com/mrc4tt/CounterStrikeSharp/pull/68) ([a89b107](https://github.com/mrc4tt/CounterStrikeSharp/commit/a89b107bd0eac73418ea4330120b2537ecbdb202))
* Merge remote-tracking branch 'origin/main' into feat/memstats ([8aa496b](https://github.com/mrc4tt/CounterStrikeSharp/commit/8aa496bb0a1b278a9b1e1dfa983c8b0264caec34))
* Merge pull request #67 from mrc4tt/fix/unload-sweeps-by-load-context in [#67](https://github.com/mrc4tt/CounterStrikeSharp/pull/67) ([5236886](https://github.com/mrc4tt/CounterStrikeSharp/commit/5236886c381a3b78f8f9fb5dd80525e4985b89a8))
* Merge pull request #66 from mrc4tt/fix/result-string-emitsound-flags-nullable-return in [#66](https://github.com/mrc4tt/CounterStrikeSharp/pull/66) ([cf2671e](https://github.com/mrc4tt/CounterStrikeSharp/commit/cf2671e33545a2d203aab51fc8db5b4ae55a4085))
* fix: string callback result slot, EmitSound flags, nullable return types ([888a8f2](https://github.com/mrc4tt/CounterStrikeSharp/commit/888a8f27b5d3aefb703b80350827693a3ef0ff5d))
* Merge pull request #65 from mrc4tt/fix/vtable-entity-hash-char-array in [#65](https://github.com/mrc4tt/CounterStrikeSharp/pull/65) ([a7dac26](https://github.com/mrc4tt/CounterStrikeSharp/commit/a7dac26030c6bec42b8eda0f4c423418aeb3bbb1))
* fix: VTable argument order, entity hash code, char array terminator overflow ([f44f500](https://github.com/mrc4tt/CounterStrikeSharp/commit/f44f5007ae976a96a21f154cc8bd9ff546f39a3f))
* Merge pull request #63 from mrc4tt/fix/runthink-slot-bound in [#63](https://github.com/mrc4tt/CounterStrikeSharp/pull/63) ([41d32df](https://github.com/mrc4tt/CounterStrikeSharp/commit/41d32df771707af08bd78aa2b7849bbc82fd585f))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 d65eadbe ([8d609dc](https://github.com/mrc4tt/CounterStrikeSharp/commit/8d609dc2abdcfa1ff513283f0c0876073121842a))
* fix: bound RunThink to player slots ([ee1a035](https://github.com/mrc4tt/CounterStrikeSharp/commit/ee1a035566d566a074065e38508507496ddb6bfc))
* chore(deps): bump Protobufs ([e3c79f5](https://github.com/mrc4tt/CounterStrikeSharp/commit/e3c79f575997b14f6c9bdfaae875e777a9f3aad6))
* gamedata: 14199 (auto-generated from CS2_VibeSignatures) ([b6991a5](https://github.com/mrc4tt/CounterStrikeSharp/commit/b6991a5a75e774e48eb534f1ca2ea00c73b21ca0))
* chore(deps): bump Protobufs ([6eb1f54](https://github.com/mrc4tt/CounterStrikeSharp/commit/6eb1f5448202c871e3adfb68157618f32b6c61cc))
* fix(api): leftover-reference sweep and css_memstats counts follow load-context ownership ([ed19ca0](https://github.com/mrc4tt/CounterStrikeSharp/commit/ed19ca0faea49c5cf20281ec5cab71eef8ef1540))
* Merge remote-tracking branch 'origin/fix/unload-sweeps-by-load-context' into feat/memstats ([f54c2f2](https://github.com/mrc4tt/CounterStrikeSharp/commit/f54c2f2bda5b78d8e576f751ae168a806dd44595))
* fix(plugins): unload cleanup matches the plugin's load context and survives a throw ([a567769](https://github.com/mrc4tt/CounterStrikeSharp/commit/a567769c93a9feba17cae0dc8be2a7f31fc3719e))
* feat(diagnostics): pending native buffers in css_memstats; test self-kill and re-arm one-shots ([827df06](https://github.com/mrc4tt/CounterStrikeSharp/commit/827df06991e8b5aa7432a2f4c7a83bd5656dfa0a))
* fix(api): remove a plugin's leftover function references on unload ([47ee6d0](https://github.com/mrc4tt/CounterStrikeSharp/commit/47ee6d05a69a8014e02d09307e33c64431aac0e6))
* feat(diagnostics): css_memstats server command ([c7506c0](https://github.com/mrc4tt/CounterStrikeSharp/commit/c7506c02a9dbed4cc2b60a3ef33c91af051ae297))
* chore(deps): bump Protobufs ([bd67dc3](https://github.com/mrc4tt/CounterStrikeSharp/commit/bd67dc3ce97078a82c1be7bfe6ac21f3bff2b2b4))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 d65eadbe ([87c9f71](https://github.com/mrc4tt/CounterStrikeSharp/commit/87c9f71a127e4b9095266463592ab485917cbe76))
* chore(deps): bump Protobufs ([75f18c3](https://github.com/mrc4tt/CounterStrikeSharp/commit/75f18c3fc6b5dc2efabd8d02d344b7c0456a0468))
* gamedata: 14198 (auto-generated from CS2_VibeSignatures) ([aae563f](https://github.com/mrc4tt/CounterStrikeSharp/commit/aae563f465ea1b3d3bf28d61c912c2ee9e7730d4))
* chore(deps): bump Protobufs ([d4c7a6e](https://github.com/mrc4tt/CounterStrikeSharp/commit/d4c7a6eb7c8b83cb2f36effe2dc1047efd8d0aaa))
* build: map source paths in PDBs to a fixed alias ([d90e518](https://github.com/mrc4tt/CounterStrikeSharp/commit/d90e5189b0dbacf4a38d8fc1a604d0500a54c52b))
* fix(convars): convert between bool and integer in GetPrimitiveValue ([f9ba158](https://github.com/mrc4tt/CounterStrikeSharp/commit/f9ba158971057d3e6e63fb76535ccd5d49414b2e))
* Merge pull request #61 from mrc4tt/fix/queue-task-for-frame-context in [#61](https://github.com/mrc4tt/CounterStrikeSharp/pull/61) ([ddc1f49](https://github.com/mrc4tt/CounterStrikeSharp/commit/ddc1f4945b21e7eefa5f90662e318d499d3dbb18))
* fix(native): pass a zeroed fxNativeContext to QueueTaskForFrame callbacks ([ee48735](https://github.com/mrc4tt/CounterStrikeSharp/commit/ee487355053e4d01f44167f087f81fdedd9eee3e))
* feat(gamedata): crash-loop guard lets updates through and names suspects in [#60](https://github.com/mrc4tt/CounterStrikeSharp/pull/60) ([b8d2812](https://github.com/mrc4tt/CounterStrikeSharp/commit/b8d2812b0c7d2643b8d6fdd742c38664f55afc7e))
* fix(gamedata): say 'in 1h', not 'in 1h 0m' ([cadc212](https://github.com/mrc4tt/CounterStrikeSharp/commit/cadc212bb58edc4557825d55258777cdb16913ed))
* fix(gamedata): build the guard changes on Windows (min/max macros) ([765e870](https://github.com/mrc4tt/CounterStrikeSharp/commit/765e870223094d60d9c0fa0125180ffba1f09552))
* feat(gamedata): crash-loop guard lets updates through and names suspects ([8886862](https://github.com/mrc4tt/CounterStrikeSharp/commit/8886862c0cffd4db634fc0738d1c1dc218d50fba))
* chore(deps): bump hl2sdk-cs2 ([955ba9b](https://github.com/mrc4tt/CounterStrikeSharp/commit/955ba9b8348349eba621d5f1f857915e188df335))
* chore(deps): bump Protobufs ([6f83a11](https://github.com/mrc4tt/CounterStrikeSharp/commit/6f83a11c5611340b9f31864bab06d2e8162af755))
* chore(deps): bump hl2sdk-cs2 ([b29e077](https://github.com/mrc4tt/CounterStrikeSharp/commit/b29e0776bca0f17045b84315a8c06220ec090c91))
* fix: build against hl2sdk's merge of upstream's 14197 net message handles ([3f50c84](https://github.com/mrc4tt/CounterStrikeSharp/commit/3f50c846b0c8785077f18acce2d23aa28d7fb7ff))
* Update README.md ([13a8052](https://github.com/mrc4tt/CounterStrikeSharp/commit/13a8052f16a5bcd34379a9a78cfe794f64914897))
* chore(deps): bump Protobufs ([fe4adfc](https://github.com/mrc4tt/CounterStrikeSharp/commit/fe4adfc3d93f11efb917870543e021f89a61e6a3))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 616875c1 ([31e0c13](https://github.com/mrc4tt/CounterStrikeSharp/commit/31e0c135c1582f1c1cd694a4d78c8abc7f2f2c6d))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 15276e2c ([4d0bc88](https://github.com/mrc4tt/CounterStrikeSharp/commit/4d0bc880fc418e67320a488d7de8c80aab571601))

## What's Changed in v1.0.412
* style: clang-format UserMessage.cpp (wrapped condition operator placement) ([487601c](https://github.com/mrc4tt/CounterStrikeSharp/commit/487601cebb3a05b8694279d0143bf82df2520113))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 765d3449 ([8e96a2b](https://github.com/mrc4tt/CounterStrikeSharp/commit/8e96a2b044b680545af3ea6395626e82422967fa))
* gamedata: 14197 (auto-generated from CS2_VibeSignatures) ([d4b586f](https://github.com/mrc4tt/CounterStrikeSharp/commit/d4b586f440d3f77616910467801e78e3ad0ba929))
* fix: user messages crash on CS2 14197 (net message handles) ([c9b8767](https://github.com/mrc4tt/CounterStrikeSharp/commit/c9b8767a3d281ba2a3a8fff32431e5e546602096))
* chore: update schema definitions to 1.41.9.7 in [#58](https://github.com/mrc4tt/CounterStrikeSharp/pull/58) ([8de52ee](https://github.com/mrc4tt/CounterStrikeSharp/commit/8de52ee5db6b5428c65d156088856f0cc9806b3e))
* chore(deps): bump hl2sdk-cs2 ([f98d638](https://github.com/mrc4tt/CounterStrikeSharp/commit/f98d63834269c94e64d0ad87a715492d71fa852e))
* feat(api): show the owned native buffer count in css on the server console ([6566351](https://github.com/mrc4tt/CounterStrikeSharp/commit/65663516e99d1f742a71c0c858b4fbe0148151e2))
* test(native): plugin dispose unhooks every registration of one handler ([946e09e](https://github.com/mrc4tt/CounterStrikeSharp/commit/946e09e7dc105776f0057106d4cd51ed9400b93f))
* test(native): make world-update and float convar tests order- and SDK-independent ([7d918b0](https://github.com/mrc4tt/CounterStrikeSharp/commit/7d918b0e95b3ed05f04d5e8e16db393ff5fecf0c))
* gamedata: 14196 (auto-generated from CS2_VibeSignatures) ([33b15d9](https://github.com/mrc4tt/CounterStrikeSharp/commit/33b15d9dfcaee6fde502b164183e2a17dc5cd160))
* chore(deps): bump Protobufs ([f018ce3](https://github.com/mrc4tt/CounterStrikeSharp/commit/f018ce323eec2c181d1ca611a1c64b93146c65ea))
* chore(deps): bump Protobufs ([9b03066](https://github.com/mrc4tt/CounterStrikeSharp/commit/9b03066ee7d4f49f964f36a1921841fef0dffb4c))
* Merge pull request #57 from mrc4tt/fix/report-retry in [#57](https://github.com/mrc4tt/CounterStrikeSharp/pull/57) ([c4df83b](https://github.com/mrc4tt/CounterStrikeSharp/commit/c4df83b7f540557a8cb8e758d8b3fe12c6385a93))
* fix(gamedata): retry the gamedata report on a transport error ([4681614](https://github.com/mrc4tt/CounterStrikeSharp/commit/4681614ccc37e308b54aabe963ddd068de4a0538))
* chore(deps): bump Protobufs ([7c8fc2f](https://github.com/mrc4tt/CounterStrikeSharp/commit/7c8fc2f35fc2f22dc5d570d9793d81b795453d0e))
* fix(native): give each string schema write its own allocation again ([01c3e5e](https://github.com/mrc4tt/CounterStrikeSharp/commit/01c3e5eca508a77a7a4d274b0f94b010c6fcdc0b))
* Merge pull request #56 from mrc4tt/perf/v1-hotpaths in [#56](https://github.com/mrc4tt/CounterStrikeSharp/pull/56) ([9748d9a](https://github.com/mrc4tt/CounterStrikeSharp/commit/9748d9a2140a9e45f0bf08833f2603b5a426f856))
* test(native): spawngrow takes a designer name, prints microseconds ([aaf3940](https://github.com/mrc4tt/CounterStrikeSharp/commit/aaf39400d76948b7e3e75dc762d420e38a966b70))
* test(native): css_perfloop spawngrow, per-round spawn cost and slot reuse ([ac8067b](https://github.com/mrc4tt/CounterStrikeSharp/commit/ac8067b6bee3aed55911204411157175ee38ebd5))
* test(native): css_perfloop spawnab swap ([594c2a2](https://github.com/mrc4tt/CounterStrikeSharp/commit/594c2a29d44200b3c95c7f3c4d48408974114873))
* test(native): css_perfloop spawnab, interleaved DispatchSpawn framework vs raw ([79ffaf2](https://github.com/mrc4tt/CounterStrikeSharp/commit/79ffaf2be051975194267b59f7432d1a2ffcd0cb))
* perf(schema): keep the state-change offset list on the stack ([6f27d94](https://github.com/mrc4tt/CounterStrikeSharp/commit/6f27d94aef3a801ce415d2a74b1776d449ce9ee9))
* test(native): add css_perfloop to repeat the profiler's entity scenarios for perf record ([852c498](https://github.com/mrc4tt/CounterStrikeSharp/commit/852c498ec11734b3e1751e614b19e83f57449d5d))
* perf(entities): fast native for entity handles, direct CreateEntityByName ([1b0728c](https://github.com/mrc4tt/CounterStrikeSharp/commit/1b0728cfe93269595fe974b2ce391fdce7e406c5))
* perf(warmup): warm Teleport and the game rules lookup at load ([a65a995](https://github.com/mrc4tt/CounterStrikeSharp/commit/a65a995b53de859c96133898786070edf0ec9416))
* perf(entities): faster designer-name walk and cached offsets for pointer properties ([624cab8](https://github.com/mrc4tt/CounterStrikeSharp/commit/624cab8cc36d387d6f7d92500bf6afd5414a4b77))
* perf: include the state-change notify path in the runtime warmup ([8074d9f](https://github.com/mrc4tt/CounterStrikeSharp/commit/8074d9fa8b04abdafaed92dda6b56cad22cfb963))
* perf: run the API hot paths at load so plugins' first use runs optimized code ([5e47ec4](https://github.com/mrc4tt/CounterStrikeSharp/commit/5e47ec42eefe91445c82d818aaf07839b01f0220))
* test(native): css_jit cuts the window at stop and prints after late events arrive ([f6f8dbe](https://github.com/mrc4tt/CounterStrikeSharp/commit/f6f8dbe7daf6c25446dfcaae9bd4dbd22de47738))
* perf(entities): resolve the entity once in Teleport; test(native): add css_jit JIT probe ([1e83ae9](https://github.com/mrc4tt/CounterStrikeSharp/commit/1e83ae9ed785efdf2d7236b52f90b063f6bac603))
* perf(schema): cache offsets for inline strings, fixed arrays and Color in generated properties; resolve the entity once in SetStateChanged ([44a0ac0](https://github.com/mrc4tt/CounterStrikeSharp/commit/44a0ac0b528a6c74f5f965f86fe35c5667282e16))
* Merge pull request #55 from mrc4tt/perf/profiler-gaps in [#55](https://github.com/mrc4tt/CounterStrikeSharp/pull/55) ([b330c55](https://github.com/mrc4tt/CounterStrikeSharp/commit/b330c55b92edb7c1b614c26de36d5b45b7b646f8))
* perf(natives): look up the SetConVar net message once in ReplicateConVar ([214ac1c](https://github.com/mrc4tt/CounterStrikeSharp/commit/214ac1cc0645e568abdeb60372dcf3727ec1f9ce))
* perf(plugins): JIT-compile plugin methods after load, outside gameplay ([795054e](https://github.com/mrc4tt/CounterStrikeSharp/commit/795054ead210adff530a868f8cb6d2474b356660))
* perf(api): cache recipient and connected-player masks for AddAllPlayers ([c801cf7](https://github.com/mrc4tt/CounterStrikeSharp/commit/c801cf78ef5839cb3d205626d26f7bc902e56852))
* perf(api): size GetPlayers' list to the connected player count ([ec7bebf](https://github.com/mrc4tt/CounterStrikeSharp/commit/ec7bebfd897bf4e223b3b29b109c80117ab5df9d))
* perf(api): allocation-free callback dispatch for listeners and events ([2c7e0fe](https://github.com/mrc4tt/CounterStrikeSharp/commit/2c7e0fe2ed7541d12fb0123a75eb70c580203e30))
* perf(api): fewer allocations per entity wrapper and AbsOrigin read ([3e34724](https://github.com/mrc4tt/CounterStrikeSharp/commit/3e34724de89ee7832c26d9d726e31f603c26ed4a))
* perf(api): skip the GC transition on the trivial fast-native entries ([f712f2a](https://github.com/mrc4tt/CounterStrikeSharp/commit/f712f2a8bd497d87dce9f179cd76505df4877862))
* perf(native): cache signature scans per module, faster ambiguity count ([700664d](https://github.com/mrc4tt/CounterStrikeSharp/commit/700664d4f62155d915c93367693ecb716b3f960d))
* perf: direct function-pointer table for the hottest natives ([0a211b3](https://github.com/mrc4tt/CounterStrikeSharp/commit/0a211b32dbe10a746b21d3c12a64504fed3b29ab))
* test(native): signature resolve cost benchmark ([0efd30e](https://github.com/mrc4tt/CounterStrikeSharp/commit/0efd30eae9f06b6d7cb4f34e0f15f16855ca2d5c))
* test(native): entity spawn benchmark with cold round and raw-pointer baseline ([bb67fe4](https://github.com/mrc4tt/CounterStrikeSharp/commit/bb67fe4f37216191f732f7453753748594815481))
* Merge pull request #54 from mrc4tt/feat/gamedata-library in [#54](https://github.com/mrc4tt/CounterStrikeSharp/pull/54) ([423e65d](https://github.com/mrc4tt/CounterStrikeSharp/commit/423e65d5f5c1e33888feee43d81f849567077026))
* feat(gamedata): honour a signature's "library" in managed memory functions ([ca4b477](https://github.com/mrc4tt/CounterStrikeSharp/commit/ca4b4772cf811a901d43f5978cb72b18aa31b511))
* Merge pull request #53 from mrc4tt/fix/cs2fixes-player-chat in [#53](https://github.com/mrc4tt/CounterStrikeSharp/pull/53) ([522a4f7](https://github.com/mrc4tt/CounterStrikeSharp/commit/522a4f7c71fe1b72b0edc7503ac41bbbe3d07114))
* fix(chat): don't fire player_chat when CS2Fixes is loaded ([02e1ded](https://github.com/mrc4tt/CounterStrikeSharp/commit/02e1ded78ee48a4041cf066aec6b24a2c838f073))
* Merge pull request #52 from mrc4tt/fix/timer-deferred-kill in [#52](https://github.com/mrc4tt/CounterStrikeSharp/pull/52) ([91484a6](https://github.com/mrc4tt/CounterStrikeSharp/commit/91484a69d094d4232ee594cc127b960723156e7f))
* fix(timers): defer timer deletion to an end-of-frame sweep ([fec193d](https://github.com/mrc4tt/CounterStrikeSharp/commit/fec193d1502f70f0c5ce8aeeab1a4b80cd76b40a))
* Merge pull request #51 from mrc4tt/fix/leak-review in [#51](https://github.com/mrc4tt/CounterStrikeSharp/pull/51) ([07e7708](https://github.com/mrc4tt/CounterStrikeSharp/commit/07e7708aae9d78745b0bafcfcadb691c6dcc4cac))
* fix: take the invalidated slot from the player's array position ([d53fd92](https://github.com/mrc4tt/CounterStrikeSharp/commit/d53fd922c0355be62202594d1b1bc9622efe5945))
* fix: skip the listen-override reset for a player that was never initialized ([5f4dc5a](https://github.com/mrc4tt/CounterStrikeSharp/commit/5f4dc5aa0459241ed5437d4e181e4f039a821aef))
* perf: walk the entity list on raw pointers in Utilities.GetAllEntities ([b50d70a](https://github.com/mrc4tt/CounterStrikeSharp/commit/b50d70a87086b1d89560435f7b7ea051df09b5ac))
* fix: leaks and stale state found in the leak review ([6ed5f08](https://github.com/mrc4tt/CounterStrikeSharp/commit/6ed5f08cc8eaee277d73aeecb9de4c3d65d318e0))
* Merge pull request #50 from mrc4tt/feat/gamedata-patched-offsets-upload in [#50](https://github.com/mrc4tt/CounterStrikeSharp/pull/50) ([a48bbe5](https://github.com/mrc4tt/CounterStrikeSharp/commit/a48bbe53d3f558c7dd7ef487a592992f1057692d))
* fix(gamedata): word the upload log line for a replaced file ([c2e0231](https://github.com/mrc4tt/CounterStrikeSharp/commit/c2e0231be9a8e77577cad84815c051ac8a3e830f))
* feat(gamedata): patched status, offsets for unmodified plugin files, opt-in upload of unknown files ([88a7cdd](https://github.com/mrc4tt/CounterStrikeSharp/commit/88a7cdd7d35d130b0920e2f3342ca3cca45918ce))
* chore(deps): bump hl2sdk-cs2 ([b84bba1](https://github.com/mrc4tt/CounterStrikeSharp/commit/b84bba13d70bb92995c7ddb4cccf78d3f6c8e9b6))
* chore(deps): bump hl2sdk-cs2 ([3b5f09f](https://github.com/mrc4tt/CounterStrikeSharp/commit/3b5f09f9b4483896b14c6ecf2676bc5ea7b6c6ee))
* chore(deps): bump Protobufs ([afa2711](https://github.com/mrc4tt/CounterStrikeSharp/commit/afa27118320472005ff06b6f45086acf2b82baab))
* chore(deps): bump metamod-source ([e7b8701](https://github.com/mrc4tt/CounterStrikeSharp/commit/e7b8701fe959fb6d81590c426053d19c2436409b))
* test(native): add css_leak_frames frame-time probe ([7ca8f35](https://github.com/mrc4tt/CounterStrikeSharp/commit/7ca8f35e449308e0ed1b5d796a0cd801a19ad781))
* Merge pull request #49 from mrc4tt/feat/plugin-gamedata-autoupdate in [#49](https://github.com/mrc4tt/CounterStrikeSharp/pull/49) ([84f071e](https://github.com/mrc4tt/CounterStrikeSharp/commit/84f071e1111a50af9ed7041495e3465fd5559ac9))
* feat(gamedata): fall back to the feed's builds/<build>/ when latest/ is another build ([de6d942](https://github.com/mrc4tt/CounterStrikeSharp/commit/de6d942a5f2d9bad08e03e75a722a75055b2bcf5))
* feat(gamedata): accept a reserve signing key for the feed manifest ([9c62415](https://github.com/mrc4tt/CounterStrikeSharp/commit/9c62415e13987a7587c403942dbfcf3f03fee9eb))
* feat(gamedata): verify the feed's signed manifest, roll back updates the server dies with ([a816da9](https://github.com/mrc4tt/CounterStrikeSharp/commit/a816da95afc6230f011d679bd4d9377c42a70552))
* fix(gamedata): point core.json files still naming gamedata.cssharp.dev at the fork's feed ([c330cba](https://github.com/mrc4tt/CounterStrikeSharp/commit/c330cba465071501f65cbab84be44e15d2e77490))
* fix(native): build on Windows again, std::min vs the windows.h min macro ([03e5209](https://github.com/mrc4tt/CounterStrikeSharp/commit/03e5209676ec653ba4c12d71b42b6986b4e63078))
* fix(gamedata): only gamedata/ counts, not plugins/*/gamedata/ copies ([51406ae](https://github.com/mrc4tt/CounterStrikeSharp/commit/51406ae47bef8121641f46b39a93c32a33cb3dff))
* feat(gamedata): opt-in report of plugin gamedata files to VibeSignatures ([703b464](https://github.com/mrc4tt/CounterStrikeSharp/commit/703b464c7fb9310862b06e6877d4c1ff2ecdc970))
* fix(gamedata): tell 'no shared keys' apart from a tie when matching plugin files by name ([9188b78](https://github.com/mrc4tt/CounterStrikeSharp/commit/9188b788bfb2091d0c71debf00284e89d3dc1e92))
* feat(gamedata): auto-fix broken signatures in plugin gamedata files ([2bc8cb9](https://github.com/mrc4tt/CounterStrikeSharp/commit/2bc8cb9c87c2df406febf034bed494f2662d0943))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 67134332 ([0195312](https://github.com/mrc4tt/CounterStrikeSharp/commit/019531204c5d3634e3f5f1e1c127d89167bb9a5f))
* Merge pull request #48 from mrc4tt/fix/upstream-issue-sweep-rebased in [#48](https://github.com/mrc4tt/CounterStrikeSharp/pull/48) ([eebe1cd](https://github.com/mrc4tt/CounterStrikeSharp/commit/eebe1cdd51a5a0aeed2575e3501ce900ef33d667))
* style: clang-format dotnet_host.cpp ([d2f642e](https://github.com/mrc4tt/CounterStrikeSharp/commit/d2f642e7bc2aaa65431194944afe189b489e6cbf))
* chore(api): mark raw ClientPrint / ClientPrintAll bindings obsolete ([be35a2d](https://github.com/mrc4tt/CounterStrikeSharp/commit/be35a2d713eb2cc998449fbcc16ef9e98f408340))
* fix(native): survive a null entity system in StartupServer ([cfd15b0](https://github.com/mrc4tt/CounterStrikeSharp/commit/cfd15b00992681e65e323217138abe41fcd528b8))
* fix(api): GetHitGroup reads the damage info's own hitgroup ([eed2502](https://github.com/mrc4tt/CounterStrikeSharp/commit/eed250268f2294ef74b09ed13f5a17d636f4640c))
* fix(native): say why Bootstrap::Run could not be resolved ([41d784c](https://github.com/mrc4tt/CounterStrikeSharp/commit/41d784ce6236cab0bd84ebdac0232c5c502ba0c1))
* fix(core): css_plugins reload accepts the plugin folder or DLL path ([6f5b37c](https://github.com/mrc4tt/CounterStrikeSharp/commit/6f5b37c08395c020ca83de351775c1b2d266705d))
* fix: GetMapList finds CS2's maplist, drop two per-call strdup leaks ([5cb8c5e](https://github.com/mrc4tt/CounterStrikeSharp/commit/5cb8c5ede027afda7e5e206f6c86f0ba77189b70))
* fix(native): one missing entity signature no longer disables the rest ([a383552](https://github.com/mrc4tt/CounterStrikeSharp/commit/a3835524b87b41dc11816ae60d3082b88350571f))
* fix(admin): honour @domain/root in RequiresPermissionsOr ([3dce53a](https://github.com/mrc4tt/CounterStrikeSharp/commit/3dce53ad1b370ac6e5b2590571b7b967510a711f))
* fix(api): entity output connection and description offsets ([4b878da](https://github.com/mrc4tt/CounterStrikeSharp/commit/4b878da2340905b30987f8faeaf46a68a7114ffd))
* fix(native): restore say-from-bind chat trigger parsing ([9bf272d](https://github.com/mrc4tt/CounterStrikeSharp/commit/9bf272d0e57eb7dbc0979a9636861ad5277ce59e))
* fix(api): GetGameRules returns null before the entity system exists ([e81394f](https://github.com/mrc4tt/CounterStrikeSharp/commit/e81394f4f296625596392cc569059f273c861849))
* chore(eng): drop the RCON schema dump scripts ([3017161](https://github.com/mrc4tt/CounterStrikeSharp/commit/3017161672fdccc51037f4181988e2e63f069b78))
* ci: remove the RCON schema sync workflow ([65d8d79](https://github.com/mrc4tt/CounterStrikeSharp/commit/65d8d79e2549e0adb3af2b4bda5fd71cc04dd309))
* gamedata: 14196 (auto-generated from CS2_VibeSignatures) ([5816115](https://github.com/mrc4tt/CounterStrikeSharp/commit/58161156ae67f92c5f4e4ee5ddfa8548a3963397))
* gamedata: 14196 (auto-generated from CS2_VibeSignatures) ([a5e76a6](https://github.com/mrc4tt/CounterStrikeSharp/commit/a5e76a6a24db33b294c7a24775efb1c5568c7c07))
* chore(deps): bump Protobufs ([8ec5408](https://github.com/mrc4tt/CounterStrikeSharp/commit/8ec5408ba6e7fd41a1cbc92899c772170bccce6a))
* test(native): wait for the async DynamicHook install in VirtualFunctionTests ([b5435c3](https://github.com/mrc4tt/CounterStrikeSharp/commit/b5435c39aa344dc8786aa4b3108090bfac7f7d73))
* test(api): prove the invoker cache roots an unloaded plugin context ([b1edaed](https://github.com/mrc4tt/CounterStrikeSharp/commit/b1edaed862821ce2f80df7ea1fcd69e5ce6b8fc0))
* chore(deps): bump metamod-source ([2994598](https://github.com/mrc4tt/CounterStrikeSharp/commit/2994598bc9f508364149590f1c87212703201d8b))
* fix(native): intern strings written to string_t/char* schema fields ([6bc8ef4](https://github.com/mrc4tt/CounterStrikeSharp/commit/6bc8ef4a3b4f14d7d72feacba222e4b8c09243d4))
* fix(native): stop per-reload leaks of configs, TakeDamage hook and commands ([ad1cd27](https://github.com/mrc4tt/CounterStrikeSharp/commit/ad1cd27379d55cbdd48d511d0a80f91e59dd4bbf))
* fix(api): drop CenterHtml menus of players who left ([3b5645e](https://github.com/mrc4tt/CounterStrikeSharp/commit/3b5645ec9428ea8a8a6b100c482333d6670498d6))
* fix(api): free string results returned from callbacks ([b7d17a1](https://github.com/mrc4tt/CounterStrikeSharp/commit/b7d17a153561b0725475d74d65e9cdacaaab8768))
* fix(api): track every listener and entity output registration ([f12bf5d](https://github.com/mrc4tt/CounterStrikeSharp/commit/f12bf5df9f0becc5a8872f95485a5e9213ba01e8))
* fix(api): kill timers created with new Timer() when their plugin unloads ([2e509a4](https://github.com/mrc4tt/CounterStrikeSharp/commit/2e509a4412c5dbb9a1eea20027d6ebcb010db332))
* fix(api): unhook memory functions with the reference they were hooked with ([a404cea](https://github.com/mrc4tt/CounterStrikeSharp/commit/a404cea68ea5c408a56a00a23dba73b0c0e4044c))
* test(native): add css_leak_stats / css_leak_usermsg leak probe commands ([0d26bd9](https://github.com/mrc4tt/CounterStrikeSharp/commit/0d26bd90ae86947486ae9442639e1636e2461911))
* test(native): replaced and closed CenterHtml menus drop their OnTick listener ([9b070eb](https://github.com/mrc4tt/CounterStrikeSharp/commit/9b070eb5c86015b8a3e12f53bdedc038530794f1))
* fix(api): stop invoker cache and menus from rooting unloaded plugins ([8fe2d8e](https://github.com/mrc4tt/CounterStrikeSharp/commit/8fe2d8e586f47154aee2789e5b73b1f6c223e267))
* fix(api): unhook post-mode entity outputs on plugin unload ([fffebb6](https://github.com/mrc4tt/CounterStrikeSharp/commit/fffebb63ad68b00ec3ff9a9c9b636360cbdbc7d7))
* fix(native): free leaked user messages, strings and output hooks ([5583484](https://github.com/mrc4tt/CounterStrikeSharp/commit/5583484f02c5e15fce320acbfc60c3a2c3a01262))
* fix(api): GetGameRules returned a stale proxy after map change ([c295bd3](https://github.com/mrc4tt/CounterStrikeSharp/commit/c295bd3da837cd194e82ecc8af4c9dc5a304e326))
* chore(deps): bump metamod-source ([88a8666](https://github.com/mrc4tt/CounterStrikeSharp/commit/88a866604913671911c25417e8ce1c67e00bc513))
* chore(deps): bump Protobufs ([72b6405](https://github.com/mrc4tt/CounterStrikeSharp/commit/72b64050aa8f875862325a013bec6123db58a12e))
* chore(deps): bump Protobufs ([f5c04c8](https://github.com/mrc4tt/CounterStrikeSharp/commit/f5c04c89c945718579b3b332982669e6cfd12f33))
* chore(deps): bump Protobufs ([b47c228](https://github.com/mrc4tt/CounterStrikeSharp/commit/b47c228b0da78e3b3ff63bfa570e8bcdfc9ff66f))
* chore(deps): bump hl2sdk-cs2 ([38dfd33](https://github.com/mrc4tt/CounterStrikeSharp/commit/38dfd3359280df0c7e4b3b4cba52503c0da35f93))
* chore(deps): bump hl2sdk-cs2 ([4fe50d0](https://github.com/mrc4tt/CounterStrikeSharp/commit/4fe50d01e0a8ef98fa20bd001ece1a6f1755a0e7))
* chore(deps): bump hl2sdk-cs2 ([ca9aa9b](https://github.com/mrc4tt/CounterStrikeSharp/commit/ca9aa9b5ce83bece1f80f9f703ed3f042d2e6937))
* chore(deps): bump Protobufs ([d21ff4f](https://github.com/mrc4tt/CounterStrikeSharp/commit/d21ff4f5e117a639c526c0bccee503eee0584729))
* gamedata: 14195 (auto-generated from CS2_VibeSignatures) ([eb7e928](https://github.com/mrc4tt/CounterStrikeSharp/commit/eb7e928fa5bab5dff07da5aaa7b9b18e182885b7))
* chore: update schema definitions to 1.41.9.5 in [#46](https://github.com/mrc4tt/CounterStrikeSharp/pull/46) ([7f73295](https://github.com/mrc4tt/CounterStrikeSharp/commit/7f73295e5d8c3bf8358d0e43e3f7d1d900607360))
* chore(deps): bump hl2sdk-cs2 ([391cb10](https://github.com/mrc4tt/CounterStrikeSharp/commit/391cb10d7badf23ad3994e80750344daef06e080))
* chore(deps): bump metamod-source to ac7e510 ([e6d7ef2](https://github.com/mrc4tt/CounterStrikeSharp/commit/e6d7ef20b8bc80f2caf7770013da7c6da8e4f2c8))
* fix(commands): make RemoveCommand a no-op for an unknown command ([428f418](https://github.com/mrc4tt/CounterStrikeSharp/commit/428f418b1237076a94caa6f3bc7017430f643f64))
* fix(core): unload plugins in reverse load order on meta unload ([436e7cb](https://github.com/mrc4tt/CounterStrikeSharp/commit/436e7cbc08896a0fa714aa54bef105885eafdfd6))
* feat(native): support meta unload / meta load in one process ([b05e7f8](https://github.com/mrc4tt/CounterStrikeSharp/commit/b05e7f888f6e4afebbf6746d7d3f183622270ae2))
* feat(api): CHandle<T> Value setter and implicit conversion to T? ([ea98dc0](https://github.com/mrc4tt/CounterStrikeSharp/commit/ea98dc0f11a84937243f727b2b0781d3dddedf67))
* fix(native): unregister static console commands on unload ([a39e4fa](https://github.com/mrc4tt/CounterStrikeSharp/commit/a39e4facbeea718d82bb1f39e5c073b073a6960e))
* fix(chat): guard silent trigger trim against empty message ([836e0c1](https://github.com/mrc4tt/CounterStrikeSharp/commit/836e0c1c1ab32ab6a94fec60955c925ecf42a1a7))
* feat(api): add big-head helpers ([ade1e15](https://github.com/mrc4tt/CounterStrikeSharp/commit/ade1e151c83c959f29a343a726b89b7ef6316ab5))
* fix(build): make ApiCompat suppressions configuration-independent ([f9a953a](https://github.com/mrc4tt/CounterStrikeSharp/commit/f9a953a1522684df44af079c2872a2eb9095704b))
* chore(deps): bump hl2sdk-cs2 ([534ffb3](https://github.com/mrc4tt/CounterStrikeSharp/commit/534ffb3b9527e574e0dbb50ca2cbf0723175508e))
* gamedata: 14194 (auto-generated from CS2_VibeSignatures) ([56bf075](https://github.com/mrc4tt/CounterStrikeSharp/commit/56bf075444cd145e03e780ba1dcf8e1b48d03645))
* chore(deps): bump Protobufs ([c1aaed4](https://github.com/mrc4tt/CounterStrikeSharp/commit/c1aaed4458c3048ac69efc8137c99fdf1ec6704e))
* perf(api): use cached GetGameRules for @aim targeting ([1f8d418](https://github.com/mrc4tt/CounterStrikeSharp/commit/1f8d418d6da99d10212a30d2522706b501f78e7a))
* perf(api): cache gamedata offsets read per call ([828e111](https://github.com/mrc4tt/CounterStrikeSharp/commit/828e11100d3aae75da459d0aa8025028bb3386a7))
* perf(api): typed virtual function invoke and cached GetGameRules ([a7e1b2a](https://github.com/mrc4tt/CounterStrikeSharp/commit/a7e1b2a0be7f931b67c6f9bcfc1eccffcb8828dc))
* fix(api): key offset/symbol/vtable function cache by types ([a969c7f](https://github.com/mrc4tt/CounterStrikeSharp/commit/a969c7fb6ee722cd3b4d1972499e8a952db8a875))
* chore(deps): bump hl2sdk-cs2 ([7d242fa](https://github.com/mrc4tt/CounterStrikeSharp/commit/7d242fa5a83c1848a492e6a06ec5f51ff0993f1a))
* chore(deps): bump Protobufs ([154d1f4](https://github.com/mrc4tt/CounterStrikeSharp/commit/154d1f4ae0b8267fd770498a14fdf09f444d89eb))
* chore(deps): bump Protobufs ([e860c09](https://github.com/mrc4tt/CounterStrikeSharp/commit/e860c09c7653c138738e7ba0131e1744221d7d65))
* chore: update schema definitions to 1.41.9.3 in [#45](https://github.com/mrc4tt/CounterStrikeSharp/pull/45) ([0caa82a](https://github.com/mrc4tt/CounterStrikeSharp/commit/0caa82a3a6602534bbfd06d142677e727b4e782f))
* gamedata: 14193 (auto-generated from CS2_VibeSignatures) ([a0cba98](https://github.com/mrc4tt/CounterStrikeSharp/commit/a0cba98c89bacd6eedbebf3a47df2c4013e50933))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 285a23a2 ([85c390b](https://github.com/mrc4tt/CounterStrikeSharp/commit/85c390b162c29057699d0914d0f5c14a99ed98f9))
* fix(gamedata): CCSPointScript_OnCustomHudClicked windows signature for 14193 ([a62d3bd](https://github.com/mrc4tt/CounterStrikeSharp/commit/a62d3bd2ad74ac3769a086b51cc5e83bd8c41e27))
* feat(gamedata): layer gamedata/custom/ overrides over core gamedata.json in [#37](https://github.com/mrc4tt/CounterStrikeSharp/pull/37) ([d4695fa](https://github.com/mrc4tt/CounterStrikeSharp/commit/d4695fa2e6ad9536ea42f5994f7315fbad857d6c))
* chore(deps): bump metamod-source in [#44](https://github.com/mrc4tt/CounterStrikeSharp/pull/44) ([cce64e1](https://github.com/mrc4tt/CounterStrikeSharp/commit/cce64e126cce41134e00666d07e6e709d18a3de2))
* chore(deps): bump hl2sdk-cs2 and Protobufs incl fixes in [#43](https://github.com/mrc4tt/CounterStrikeSharp/pull/43) ([caa92ba](https://github.com/mrc4tt/CounterStrikeSharp/commit/caa92ba61599527c2790f38f3a7e4f10aee2a6ad))
* feat: added extra lang support ([9e3d22c](https://github.com/mrc4tt/CounterStrikeSharp/commit/9e3d22cfebc0be8c59a4ad3c7e67693d3ba43549))
* fix(translations): persist css_lang choices across server restarts ([1a71fd6](https://github.com/mrc4tt/CounterStrikeSharp/commit/1a71fd6f6a2d005ec1ddab90ce981ac414e5736c))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 9d4484ec ([5e35ba4](https://github.com/mrc4tt/CounterStrikeSharp/commit/5e35ba4f7853cf2e38813eb6fcd44caa4cc6fb14))
* ci(smoke): retire the S2 smoke-test workflow in [#39](https://github.com/mrc4tt/CounterStrikeSharp/pull/39) ([961f810](https://github.com/mrc4tt/CounterStrikeSharp/commit/961f8104b3d4257451f419bc477bef5e280b12fb))
* test(native): reset HookReentry counters before the test's own call in [#38](https://github.com/mrc4tt/CounterStrikeSharp/pull/38) ([d374465](https://github.com/mrc4tt/CounterStrikeSharp/commit/d37446548611371a47876711d7888a9e68e3ccf8))
* build(release): run act in the host's act-runner image when there is one ([0420a17](https://github.com/mrc4tt/CounterStrikeSharp/commit/0420a175faa34a8d54472dd9bfa8534e549b58a8))
* chore: update schema definitions to 1.41.9.2 in [#36](https://github.com/mrc4tt/CounterStrikeSharp/pull/36) ([4e640c1](https://github.com/mrc4tt/CounterStrikeSharp/commit/4e640c1c1db37e4cd6e0617b6421401b48ba7147))
* ci(schema): drop the daily cron, re syncs the schema headlessly ([1ae4b1f](https://github.com/mrc4tt/CounterStrikeSharp/commit/1ae4b1f1b536061f0207650fad11ee5e470b40b5))
* build(release): add --build-only and reuse the host's xwin splat ([7559f86](https://github.com/mrc4tt/CounterStrikeSharp/commit/7559f86242af61528d2baecbde43eae900fd5ec9))
* docs: add Discord support server to README ([860570d](https://github.com/mrc4tt/CounterStrikeSharp/commit/860570d9aaf005ec55a5ebd0c6547899f45ab2be))
* build(docker): trust the bind-mounted checkout in the build image ([d5afe68](https://github.com/mrc4tt/CounterStrikeSharp/commit/d5afe6868059f8329d97f7d2c69f2e44345c395a))
* build: refuse to configure with stale submodule checkouts ([3463e8a](https://github.com/mrc4tt/CounterStrikeSharp/commit/3463e8a5757ccb75eaf62df9c81f71b483db69d6))
* fix(build): define _CRT_NOEXCEPT for the xwin cross-build ([8cb5d88](https://github.com/mrc4tt/CounterStrikeSharp/commit/8cb5d883e0b148fa700460aa5fbf8d67bf27556b))
* feat(native): port to the s2sdk hl2sdk layout ([2dd2dd3](https://github.com/mrc4tt/CounterStrikeSharp/commit/2dd2dd333f3eceec8f639369833331ddf094852e))
* fix(deps): back to the pre-s2sdk hl2sdk until the s2sdk port ([e90b669](https://github.com/mrc4tt/CounterStrikeSharp/commit/e90b669fee55a41e2d46112d1b2fce8545431930))
* chore(hl2sdk): bump libraries/hl2sdk-cs2 to mrc4tt/hl2sdk cs2 6f65443b ([7bd67bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/7bd67bb7d682d657fc1b8af0e0a9145108a3182b))

## What's Changed in v1.0.411
* build(api): re-enable ApiCompat against the v1.0.410 fork release ([5fba902](https://github.com/mrc4tt/CounterStrikeSharp/commit/5fba9026cf8c701fee7272895b55bfcf55ded761))
* fix(core): refuse an implausible SteamID instead of crashing on auth ([5ff9acd](https://github.com/mrc4tt/CounterStrikeSharp/commit/5ff9acd5b2cbe476dda74e26969d8292382af63c))
* chore(deps): drop vendored httplib ([c6b2003](https://github.com/mrc4tt/CounterStrikeSharp/commit/c6b20036282094ba03577ef6a4a3d22c5bc4c2ba))
* feat(gamedata): https auto-update on Windows via WinHTTP ([f43096b](https://github.com/mrc4tt/CounterStrikeSharp/commit/f43096b302acc28b4b22be9d5f58638f6d494354))
* ci(release): pass SEMVER/GITHUB_SHA_SHORT to the Windows build ([89af250](https://github.com/mrc4tt/CounterStrikeSharp/commit/89af2503c5dad4a0efbd56d2710dfce729ea449f))

## What's Changed in v1.0.410
* fix(core): drop RTTI type descriptor debug print on Windows ([24c811e](https://github.com/mrc4tt/CounterStrikeSharp/commit/24c811e4d4cf3f083fd7f8aa90bcc640e1bbfe5e))
* fix(deps): KHook vtable index on clang-cl Windows builds ([acedb2b](https://github.com/mrc4tt/CounterStrikeSharp/commit/acedb2bd8bf763db957e39c560953b7ce5a8af5f))

## What's Changed in v1.0.409
* build(deps): use mrc4tt/metamod-source cs2-pre-s2sdk ([9b87337](https://github.com/mrc4tt/CounterStrikeSharp/commit/9b87337b48ff0919b56bd64f05eed523c67ab78a))
* gamedata: 14192 (auto-generated from CS2_VibeSignatures) ([0892ffb](https://github.com/mrc4tt/CounterStrikeSharp/commit/0892ffbd0fe083931387783a18cf824c1819a6a1))
* fix(sdk): IVEngineServer2 vtable shift for CS2 1.41.9.2 ([d594420](https://github.com/mrc4tt/CounterStrikeSharp/commit/d594420005383ab40177da89ac6fe2c0cb1ba1cc))
* ci(release): cross-build Windows under act, drop MSVC workflow ([ed5d0cf](https://github.com/mrc4tt/CounterStrikeSharp/commit/ed5d0cf1fe29fd418c56cc545362ecc3773104b5))
* fix(gamedata): parenthesize std::min against windows.h min macro ([ccf01b7](https://github.com/mrc4tt/CounterStrikeSharp/commit/ccf01b7b7b6dd7d69ddbfb73e0bbbae604b9b459))

## What's Changed in v1.0.408
* fix(plugins): load plugins and shared libraries into memory again ([8d1c471](https://github.com/mrc4tt/CounterStrikeSharp/commit/8d1c47180010b2fc9f5d5aedc16000afc5d5fb57))
* fix(plugins): survive unreadable plugin metadata, reload from disk ([8f9244b](https://github.com/mrc4tt/CounterStrikeSharp/commit/8f9244b7e876360db53ee895ded0f7aefee27a38))
* feat(plugins): compact load-failure log with fact-based dependency advice in [#34](https://github.com/mrc4tt/CounterStrikeSharp/pull/34) ([af1096e](https://github.com/mrc4tt/CounterStrikeSharp/commit/af1096e9c904330d6678b7bf1de4e4ec9f7008d2))
* test: cover gamedata merge, plugin order, admin merge, diagnostics, inotify ([d9112bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/d9112bb88554bb85f4bce72794ce3c3bb5110780))
* perf(core): fewer allocations per callback, scoped DI scan, reset diagnostics ([1c31b07](https://github.com/mrc4tt/CounterStrikeSharp/commit/1c31b07a5b695ade1e27d725436e8e9ead4bde6a))
* fix(native): throw on unknown natives, lock schema cache, free *_NEW values ([23b0a20](https://github.com/mrc4tt/CounterStrikeSharp/commit/23b0a2012c3c48f6f23ccf774de31f491ad74f8c))
* fix(gamedata): isolate bad files, fixed merge order, one update budget ([2535667](https://github.com/mrc4tt/CounterStrikeSharp/commit/25356676b63a36e62b4443927636dd42b71d67d1))
* fix(schema): throw when FollowCS2ServerGuidelines blocks a write by name ([ef353e7](https://github.com/mrc4tt/CounterStrikeSharp/commit/ef353e7a20854070ea2eede979178966efc9b6a5))
* feat: css_plugins info, deterministic load order, admin merge, crash owner ([9010f75](https://github.com/mrc4tt/CounterStrikeSharp/commit/9010f758404a30a2747f7d0e769cf17abad22fd0))
* fix(timers,events): stop stale handles and shared references hitting live callbacks ([63812fd](https://github.com/mrc4tt/CounterStrikeSharp/commit/63812fd003d88f33e1c0eda2e28c832ed3924e11))
* fix(plugins): contain init failures, guard css_plugins load/reload ([2f4add9](https://github.com/mrc4tt/CounterStrikeSharp/commit/2f4add99498860fa6d03cfdd4c537ec93a4cafa8))
* fix(admin): keep current admins when a reload file does not parse ([c75ac12](https://github.com/mrc4tt/CounterStrikeSharp/commit/c75ac12ec58d9042556dc9f52c41ef0cd63dddf6))
* fix(native): refuse schema access to missing fields, harden core.json load ([c11e0ba](https://github.com/mrc4tt/CounterStrikeSharp/commit/c11e0ba4e07c8d57a8f161afc7363e6176fa54f8))
* feat(plugins): keep plugin file watchers off inotify, explain the limit ([92fc288](https://github.com/mrc4tt/CounterStrikeSharp/commit/92fc288ab5b309f1a9ed123979b93987e338f3ca))
* fix(plugins): stop inotify exhaustion from failing plugin loads ([1c9d5bf](https://github.com/mrc4tt/CounterStrikeSharp/commit/1c9d5bf2d8ae6e933b984c5e3caf1706cdb4932e))
* feat(logging): unify native log format, one-line gamedata and startup summary ([9d66165](https://github.com/mrc4tt/CounterStrikeSharp/commit/9d66165ff22010e1ef6880209620aeed73657eb9))
* feat(logging): one combined log file, hook visibility, 7-day retention ([a9c50bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/a9c50bb18eee8d781baae9ecd403bbf5298a5e81))
* Merge branch 'main' of github.com:mrc4tt/CounterStrikeSharp ([db5d9ea](https://github.com/mrc4tt/CounterStrikeSharp/commit/db5d9ea43461c4938bf14adb9b4c33004086d06e))
* ci(sync-schema): open the schema PR as a GitHub App so its checks run unapproved ([365b80a](https://github.com/mrc4tt/CounterStrikeSharp/commit/365b80a546b3c741b548bc9c44864105117eee44))
* ci: run Managed tests on schema PRs without approval, schedule crons in Copenhagen time ([55f1179](https://github.com/mrc4tt/CounterStrikeSharp/commit/55f1179eaf645668626a06d5797ba20e1def453b))
* Merge pull request #33 from mrc4tt/chore/automated/schema-update in [#33](https://github.com/mrc4tt/CounterStrikeSharp/pull/33) ([8908738](https://github.com/mrc4tt/CounterStrikeSharp/commit/8908738ce9b94e3c305cf4a6a4b05b55ae05b2ed))
* chore: update schema definitions to 1.41.9.1 ([5752637](https://github.com/mrc4tt/CounterStrikeSharp/commit/5752637d22d759a798f1afd9a8a291fc2d92f86a))
* Merge branch 'main' of github.com:mrc4tt/CounterStrikeSharp ([a5d6cee](https://github.com/mrc4tt/CounterStrikeSharp/commit/a5d6cee1850d93fa206c5b9c63dde25d32e9e42a))
* fix(schema): do not freeze "not networked" for a class resolved before map load ([99a0634](https://github.com/mrc4tt/CounterStrikeSharp/commit/99a063407275f07d5317ae477dea18932af38113))
* gamedata: 14190 (auto-generated from CS2_VibeSignatures) ([396a6e8](https://github.com/mrc4tt/CounterStrikeSharp/commit/396a6e8ec8b01719dddc7535224f88cd6ad94db6))
* fix(api): pass RemoveWeapons' armor flag instead of leaving it to a stale register ([ac6f1d0](https://github.com/mrc4tt/CounterStrikeSharp/commit/ac6f1d04281a8631a138eec59cb0e6c16e7fa0ef))
* perf(events): skip the finalizer for events that were fired or freed ([7ee9c50](https://github.com/mrc4tt/CounterStrikeSharp/commit/7ee9c50ef6594792d01167081a273707a0750c08))
* perf(convars): reuse StringValue while the ConVar's value is unchanged ([34521ce](https://github.com/mrc4tt/CounterStrikeSharp/commit/34521ce32a24bcf568bbe4650abdac21bf9b3172))
* test(native): build NativeTestsPlugin without warnings ([05cdfb3](https://github.com/mrc4tt/CounterStrikeSharp/commit/05cdfb3fa4247fa55987db1c3201adbf2dfb64b9))
* test(native): benchmarks for the source2toolkit/swiftly profiler scenarios ([45b433d](https://github.com/mrc4tt/CounterStrikeSharp/commit/45b433dc4becb2c942f6e5b8bcffe93397353298))
* perf(convars): read a ConVar's type once in GetPrimitiveValue ([2472e2b](https://github.com/mrc4tt/CounterStrikeSharp/commit/2472e2b6689e73ada61482d51c5ba8b2f7646ee1))
* perf(memory): resolve native function signatures at startup ([b04305b](https://github.com/mrc4tt/CounterStrikeSharp/commit/b04305bd897de830714c145ba3ee16b7640a252f))
* perf(entities): scan designer names without allocating ([2b8659b](https://github.com/mrc4tt/CounterStrikeSharp/commit/2b8659b8bfe25e36ddf55e99d2927658a9950a33))
* perf(schema): read and write string and Color fields without native round trips ([151f11c](https://github.com/mrc4tt/CounterStrikeSharp/commit/151f11ca57a4c51f583a3c2da27991ee299881c1))
* perf(schema): cache whether a schema field is networked ([a049dc5](https://github.com/mrc4tt/CounterStrikeSharp/commit/a049dc5ea8781e66824ed124fd4692e7448b73cd))
* perf(players): faster GetPlayers and duplicate-free AddAllPlayers ([c31bcc4](https://github.com/mrc4tt/CounterStrikeSharp/commit/c31bcc443067cb263376bbaa048b656184df56c4))
* perf(memory): cache the delegates VirtualFunction.Create/CreateVoid return ([554876b](https://github.com/mrc4tt/CounterStrikeSharp/commit/554876b0a7f100bbe5a034a631ad0fd164408ee4))
* perf(entities): call CBaseEntity.Teleport through the vtable directly ([49caaf0](https://github.com/mrc4tt/CounterStrikeSharp/commit/49caaf011fd8fb5ea60622094991a26896d47cb6))
* perf(interop): cheaper managed -> native calls ([c724d4b](https://github.com/mrc4tt/CounterStrikeSharp/commit/c724d4b4ecbe6021271035eaded8c68a1dd49284))
* perf(entities): resolve entity handles without allocating ([4efe3de](https://github.com/mrc4tt/CounterStrikeSharp/commit/4efe3de9de264d3b87c6161dc5d8a0820b90fd88))
* fix(api): remove every command listener a plugin registered on unload ([e0a7ab0](https://github.com/mrc4tt/CounterStrikeSharp/commit/e0a7ab01048bdac39eb5358d48073429e4fb0a29))
* ci(release): smaller release zips and a slim-runtime variant ([14f1f4f](https://github.com/mrc4tt/CounterStrikeSharp/commit/14f1f4fdd32c57e65f5b495a03e05c369f746c5e))
* fix(gamedata): write gamedataBuildVerified to gamedata-status.json ([1ccdaa7](https://github.com/mrc4tt/CounterStrikeSharp/commit/1ccdaa7217a271c2e1b5cd2d01eca71bbd1bc3f8))
* feat(gamedata): cross-check signatures against their vtable slot ([3937f26](https://github.com/mrc4tt/CounterStrikeSharp/commit/3937f26c7860b18fffd0e2304b4a52d8b1230124))
* Merge pull request #32 from mrc4tt/fix/gamedata-status-disabled in [#32](https://github.com/mrc4tt/CounterStrikeSharp/pull/32) ([215a780](https://github.com/mrc4tt/CounterStrikeSharp/commit/215a780a383e86cc02b7f4a1ff0801921630bd4e))
* fix: check the gamedata of switched-off plugins in gamedata-status.json too ([ecf59c8](https://github.com/mrc4tt/CounterStrikeSharp/commit/ecf59c8c00ea225709d5e83c0a76d278530564e7))
* Merge pull request #31 from mrc4tt/feat/gamedata-status in [#31](https://github.com/mrc4tt/CounterStrikeSharp/pull/31) ([6106b7e](https://github.com/mrc4tt/CounterStrikeSharp/commit/6106b7ec1d4cf8f6108d64df3801a437e40e6626))
* format fix ([c9d21bc](https://github.com/mrc4tt/CounterStrikeSharp/commit/c9d21bc9b7f4536981a3d2aceb8a3ceb393340f7))
* feat: write logs/gamedata-status.json at every load ([980bff8](https://github.com/mrc4tt/CounterStrikeSharp/commit/980bff8b44cb4d558ec7be1d3a2f732cb037744b))
* Merge pull request #30 from mrc4tt/feat/crash-recorder in [#30](https://github.com/mrc4tt/CounterStrikeSharp/pull/30) ([20ada60](https://github.com/mrc4tt/CounterStrikeSharp/commit/20ada6083b80ef1a98320841cf8aedf38ff70b3e))
* Formatting ([a3aa625](https://github.com/mrc4tt/CounterStrikeSharp/commit/a3aa6256d48a25a743e6a64a55142032d03a9fde))
* feat: crash flight recorder for crash handlers (AcceleratorCS2) ([bdc6d2a](https://github.com/mrc4tt/CounterStrikeSharp/commit/bdc6d2aa506041961043cf8d03d30fe88469273c))
* Merge pull request #29 from mrc4tt/chore/automated/schema-update in [#29](https://github.com/mrc4tt/CounterStrikeSharp/pull/29) ([8c6fe93](https://github.com/mrc4tt/CounterStrikeSharp/commit/8c6fe93c96b8e4a811490361062e9461b20b2a89))
* chore: update schema definitions to 1.41.9.0 ([b71e784](https://github.com/mrc4tt/CounterStrikeSharp/commit/b71e7847247c3791581342bb8ffe1498bd28156d))
* gamedata: 14190 (auto-generated from CS2_VibeSignatures) ([3bcb60b](https://github.com/mrc4tt/CounterStrikeSharp/commit/3bcb60b4d859b718904758815483cb4a92a30e65))
* deps: move hl2sdk-cs2 to alliedmodders s2sdk ([568242d](https://github.com/mrc4tt/CounterStrikeSharp/commit/568242d0e3d2b09e88dfd3d8092c5ff726fe5c45))

## What's Changed in v1.0.407
* fix: defer FreeEvent of superseded events to post hook ([66f9925](https://github.com/mrc4tt/CounterStrikeSharp/commit/66f9925ef9da0b26a57dff1418828f9f0b0fd52a))
* Merge pull request #27 from mrc4tt/ci/smoke-drop-pr-trigger in [#27](https://github.com/mrc4tt/CounterStrikeSharp/pull/27) ([3519646](https://github.com/mrc4tt/CounterStrikeSharp/commit/3519646c8b8d2d9e3971d3e00c6a981c29e0d327))
* ci(smoke): drop the pull_request trigger ([42c87f5](https://github.com/mrc4tt/CounterStrikeSharp/commit/42c87f55dc272aa0b1ee627c2cb1946eff757877))
* Merge pull request #26 from mrc4tt/fix/hook-reentry-depth in [#26](https://github.com/mrc4tt/CounterStrikeSharp/pull/26) ([e0f92fd](https://github.com/mrc4tt/CounterStrikeSharp/commit/e0f92fdd2028f7fb23a216012659bc3c0778a6ef))
* test(native): wait until a re-entry test hook is live ([cdd6405](https://github.com/mrc4tt/CounterStrikeSharp/commit/cdd6405ec22ff8fcce90195730333fa4d498c5d0))
* fix(DynamicHook): bound hook re-entry instead of recursing to a stack overflow ([635e5a6](https://github.com/mrc4tt/CounterStrikeSharp/commit/635e5a68c4eadf5e7a6b54ccbc9b86061becaaeb))
* Merge pull request #25 from mrc4tt/fix/memoryfunction-cache in [#25](https://github.com/mrc4tt/CounterStrikeSharp/pull/25) ([27e8b8b](https://github.com/mrc4tt/CounterStrikeSharp/commit/27e8b8b2493845c98d11814bf9727f69114231a2))
* test(native): don't assume the bot holds only the given weapon ([a9624fa](https://github.com/mrc4tt/CounterStrikeSharp/commit/a9624fa2e0acb636e4fc6e5fb0199eaba4e51ecc))
* fix(api): key native function cache by types, cache failures, plug Hook leak ([37fc2bf](https://github.com/mrc4tt/CounterStrikeSharp/commit/37fc2bf22d3617cc492237eaa5ad4e781699a651))
* Merge pull request #24 from mrc4tt/fix/vfuncs-abi-protobufs in [#24](https://github.com/mrc4tt/CounterStrikeSharp/pull/24) ([5f08720](https://github.com/mrc4tt/CounterStrikeSharp/commit/5f08720d42e88a370929a9aa4a9fd56152b97fcc))
* test(native): keep live bots on the smoke server ([f45454c](https://github.com/mrc4tt/CounterStrikeSharp/commit/f45454c2d4e6caa6448fefd5d5add8b3292ac67e))
* test(native): wait for a live bot instead of one frame ([822813a](https://github.com/mrc4tt/CounterStrikeSharp/commit/822813a576d965bb3a695dfdca92dfb0ff6628bb))
* fix(native): return CEntityKeyValues colors by value ([116605e](https://github.com/mrc4tt/CounterStrikeSharp/commit/116605e10e9e1dd1ac94c48f83bbe25d2687d174))
* test(native): cover protobuf-backed native message paths ([d8b2a8e](https://github.com/mrc4tt/CounterStrikeSharp/commit/d8b2a8e5df55068068cacd693995308eeec5fc65))
* fix(api): keep fork-built plugins binding to VirtualFunctions ([8d2d211](https://github.com/mrc4tt/CounterStrikeSharp/commit/8d2d2110887a5dea5e077dbc59c0446892a816c4))
* chore(deps): bump Protobufs to SteamDatabase bd8f82d ([5402c2c](https://github.com/mrc4tt/CounterStrikeSharp/commit/5402c2c3f37288f1f1e1a14c3fe86e4a7e0f597d))
* fix(api): restore VirtualFunctions field ABI for upstream-built plugins ([96f2174](https://github.com/mrc4tt/CounterStrikeSharp/commit/96f2174c14e9547c6a0e064c6dbc2b687f3bcc0e))
* chore(gamedata): remove CCSPlayer_WeaponServices_SelectItem offset ([7d10d33](https://github.com/mrc4tt/CounterStrikeSharp/commit/7d10d336180ef39c7552d03536e6dcc031db85d5))
* Merge pull request #23 from mrc4tt/chore/automated/schema-update in [#23](https://github.com/mrc4tt/CounterStrikeSharp/pull/23) ([1a46388](https://github.com/mrc4tt/CounterStrikeSharp/commit/1a46388f3f895bce7ffa56f599703093032897c7))
* chore: update schema definitions to 1.41.8.8 ([e8d8e06](https://github.com/mrc4tt/CounterStrikeSharp/commit/e8d8e063c840178007e15393026886222dfc03a9))
* upd small stuff ([b520e7f](https://github.com/mrc4tt/CounterStrikeSharp/commit/b520e7f86b111cb527838f13a5d6d1cdbdaa70b2))
* gamedata: 14186 (auto-generated from CS2_VibeSignatures) ([50424a1](https://github.com/mrc4tt/CounterStrikeSharp/commit/50424a1f5455d0141468dafe26992aba26c6ff24))

## What's Changed in v1.0.406
* perf(schemagen): generated builtin/enum properties read through SchemaField<T> ([218e152](https://github.com/mrc4tt/CounterStrikeSharp/commit/218e152cefe11c2bdae3f0863cbe44179ed59996))
* feat: reject a gamedata update that breaks a working signature ([e5fac6d](https://github.com/mrc4tt/CounterStrikeSharp/commit/e5fac6d2aafe4af98ce843593c274d13a723551e))
* feat: SchemaField<T>, a cached by-name schema field handle ([c6d3812](https://github.com/mrc4tt/CounterStrikeSharp/commit/c6d3812201a01628b87ef336941b0fa7dabdff59))
* fix: resolve schema fields declared on base classes, warn on unknown names ([181bf2c](https://github.com/mrc4tt/CounterStrikeSharp/commit/181bf2cde6710848f9081bc77c7146c63d1b9a1d))
* feat: gamedata auto-update on Linux from our own VibeSignatures feed ([642844e](https://github.com/mrc4tt/CounterStrikeSharp/commit/642844e23f649b57c354b54420dbb83fff398feb))
* Merge pull request #20 from mrc4tt/chore/automated/schema-update in [#20](https://github.com/mrc4tt/CounterStrikeSharp/pull/20) ([3f93ca7](https://github.com/mrc4tt/CounterStrikeSharp/commit/3f93ca7474a62a7425d90f2c46afc2266c81332c))
* chore: update schema definitions to 1.41.8.5 ([80a9b1f](https://github.com/mrc4tt/CounterStrikeSharp/commit/80a9b1f035d0ab1b8ad95b2d3759ae2fcd6d95b7))
* gamedata: 14185 CCSPointScript_OnCustomHudClicked linux sig (real virtual), refreshed CCSPlayerPawnBase_PostThink/linux wildcards ([98892c7](https://github.com/mrc4tt/CounterStrikeSharp/commit/98892c77b2c933aab68b15c69e0f003e1fdaacc8))
* gamedata: 14185 (auto-generated from CS2_VibeSignatures) ([5343b5b](https://github.com/mrc4tt/CounterStrikeSharp/commit/5343b5bdee4739cb0421e5abc928d1571538ea93))
* merge some fixes ([d51d242](https://github.com/mrc4tt/CounterStrikeSharp/commit/d51d24242b40d2bbc9405a548191469e249cb097))
* Update CHANGELOG.md ([75a98c4](https://github.com/mrc4tt/CounterStrikeSharp/commit/75a98c40e7718c1baabcc9589337bd5d40aee0d0))

## What's Changed in v1.0.405
* gamedata: 14182 (auto-generated from CS2_VibeSignatures) ([7ae5cb1](https://github.com/mrc4tt/CounterStrikeSharp/commit/7ae5cb15c566d862258e3acf972fafb64f5f775a))
* fix: marshal System.Drawing.Color across the native boundary ([53ee78b](https://github.com/mrc4tt/CounterStrikeSharp/commit/53ee78bcbc2ce3060c9041b71ce5a7074d1e1f22))
* gamedata: fix AcceptInput signature and vtable offsets for 2000914 ([1eefb7d](https://github.com/mrc4tt/CounterStrikeSharp/commit/1eefb7df3b33196dcaba41f701b0bf22996515e3))
* build: bump hl2sdk-cs2 to AlliedModders cs2 tip (625bfd4e) ([6217552](https://github.com/mrc4tt/CounterStrikeSharp/commit/6217552d7d47e787c5333ce667c684c273634298))
* build: bump hl2sdk-cs2 to AlliedModders cs2 tip (aeaa10b6) ([c068ca1](https://github.com/mrc4tt/CounterStrikeSharp/commit/c068ca193b45b9e29ee3232ad9bf1053e805884e))
* build: bump hl2sdk-cs2 to AlliedModders cs2 tip (8d169eed) ([91bf5eb](https://github.com/mrc4tt/CounterStrikeSharp/commit/91bf5eb7becde26361d2ed072fd57a2df0e8e671))
* Revert "build: track mrc4tt/metamod-source for the strict KHook signature parser" ([11fa964](https://github.com/mrc4tt/CounterStrikeSharp/commit/11fa9645e057ab5606d6d0d85175b6b067b1f74e))
* Revert "build: track mrc4tt/hl2sdk cs2, resolve GetEconItemSystem from gamedata" ([14bc51e](https://github.com/mrc4tt/CounterStrikeSharp/commit/14bc51e7ea5fdcd3d7430490628906c4b55bf7c6))
* Merge pull request #18 from mrc4tt/chore/automated/schema-update in [#18](https://github.com/mrc4tt/CounterStrikeSharp/pull/18) ([400c2b2](https://github.com/mrc4tt/CounterStrikeSharp/commit/400c2b251c118959942488018bd5ba577038828f))
* chore: update schema definitions to 1.41.8.2 ([79433bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/79433bbec539e37d9e8855a10de6dee6bc5a8fe2))
* build: track mrc4tt/hl2sdk cs2, resolve GetEconItemSystem from gamedata ([461e9a4](https://github.com/mrc4tt/CounterStrikeSharp/commit/461e9a4b3955aafd5fa22383286fef97e2d620c6))
* build: track mrc4tt/metamod-source for the strict KHook signature parser ([de959dc](https://github.com/mrc4tt/CounterStrikeSharp/commit/de959dc1f52329d483bd218349cd7c1af2830556))
* fix: skip stub matches instead of ending the signature search ([eb3c020](https://github.com/mrc4tt/CounterStrikeSharp/commit/eb3c0202e4b2d1612e34ceba14bfc193a090f2c0))
* forgot entitymanager ([a581f9a](https://github.com/mrc4tt/CounterStrikeSharp/commit/a581f9af4905840dc33d75687d0ebcab5d90b6dc))
* fix: normalise signatures before handing them to KHook ([d099552](https://github.com/mrc4tt/CounterStrikeSharp/commit/d0995529fd9bee76d31572f923e354417970c5ab))
* fix: log signatures in IDA style ([e795ea8](https://github.com/mrc4tt/CounterStrikeSharp/commit/e795ea8e38baf274aa9cf4531eae79993604de1d))
* fix: send deletion deltas for entities hidden via CheckTransmit ([4b9e77c](https://github.com/mrc4tt/CounterStrikeSharp/commit/4b9e77cf5e27f72f298621cfabb458958af9453d))
* fix ([3403018](https://github.com/mrc4tt/CounterStrikeSharp/commit/3403018ebcbb6e8ffa90b8b6912232471da27c90))
* fix: drop the orphan DynoHook and funchook gitlinks again ([a0bdd13](https://github.com/mrc4tt/CounterStrikeSharp/commit/a0bdd1383a967afa311dea1e2f33a3259c302252))
* fix: stop opening log files in Serilog shared mode ([ad46f56](https://github.com/mrc4tt/CounterStrikeSharp/commit/ad46f56fc06a4eb1a02b3bdf8a18e9db96b8db36))
* gamedata: deploy the regenerated CCSCustomHudLayout win64 signatures ([067cd06](https://github.com/mrc4tt/CounterStrikeSharp/commit/067cd06de8eac8fe5587faf1e3fa2c868e489359))
* fix: report a signature that matches more than one address ([6bd7cec](https://github.com/mrc4tt/CounterStrikeSharp/commit/6bd7cec0bcec04681c33078e459fc479d24d07a0))
* fix: validate the PE headers before walking them in GetOriginalBytes ([6438a0f](https://github.com/mrc4tt/CounterStrikeSharp/commit/6438a0f7c95aed20948849608e149a1a9528a096))
* fix: resolve module handles by path, bound the signature scan, anchor RTTI names ([c35cb23](https://github.com/mrc4tt/CounterStrikeSharp/commit/c35cb237e23a93406e841c50fdaaed564e89012d))
* fix: stop treating vtable slot 0 as a missing gamedata offset ([47c09af](https://github.com/mrc4tt/CounterStrikeSharp/commit/47c09afd0449ccfa174c9cab75900e3d3ded9eac))
* update ([bd84a6b](https://github.com/mrc4tt/CounterStrikeSharp/commit/bd84a6bf0acb8747ade963a93dff51f73ebbf0e9))
* [fix] formatting. ([d66bc9a](https://github.com/mrc4tt/CounterStrikeSharp/commit/d66bc9a8cbeed35f612fcba8237667b8955fa67d))
* fix: correct ELF RVA to file offset, and stop freeing a static game system ([148fb3c](https://github.com/mrc4tt/CounterStrikeSharp/commit/148fb3c5ca7908a638154d0aa9aca967ce4322ed))
* RayTraceImpl included on core ([71dc009](https://github.com/mrc4tt/CounterStrikeSharp/commit/71dc0097088dae29c22fa65736fe91f27ed79af4))
* ⠀ ([4fcd489](https://github.com/mrc4tt/CounterStrikeSharp/commit/4fcd4899f7c23a19e44ab6cde8bc5ab6a9331b8d))
* ⠀ ([632e87a](https://github.com/mrc4tt/CounterStrikeSharp/commit/632e87a05a71202701a1a3566964aaa95a12313b))
* ⠀ ([5d1a527](https://github.com/mrc4tt/CounterStrikeSharp/commit/5d1a527d355dc8ad550a0724f1fca060c5763123))
* ⠀ ([a44dec0](https://github.com/mrc4tt/CounterStrikeSharp/commit/a44dec004a26521115a63f3dfa9672a7c45ffabd))
* ⠀ ([dfbd88c](https://github.com/mrc4tt/CounterStrikeSharp/commit/dfbd88cd24d6e88cb4cbbdf92f587de760ae5338))
* ⠀ ([4a5c056](https://github.com/mrc4tt/CounterStrikeSharp/commit/4a5c056e175094ec1430adce00f3b1d3d997f506))
* ⠀ ([0659e04](https://github.com/mrc4tt/CounterStrikeSharp/commit/0659e04147f3326692d726e1079fb564e75692d6))
* ⠀ ([8841a75](https://github.com/mrc4tt/CounterStrikeSharp/commit/8841a7530649df6c024971d10af8d47455d85344))
* ⠀ ([203e837](https://github.com/mrc4tt/CounterStrikeSharp/commit/203e83730dc8e0b3c78ab487bde0e5e7ef21dc51))
* Merge pull request #16 from mrc4tt/ci/gamedata-selfhosted in [#16](https://github.com/mrc4tt/CounterStrikeSharp/pull/16) ([357ab72](https://github.com/mrc4tt/CounterStrikeSharp/commit/357ab720b3925a03aa60ac32d79daa2b9116b858))
* ci: satisfy shellcheck, move off the node20 cache action, point at /srv ([db13d23](https://github.com/mrc4tt/CounterStrikeSharp/commit/db13d232e45a8ff760d8d99d049d5a6e1bda7c36))
* ci: check gamedata signatures against real binaries on a self-hosted runner ([26af716](https://github.com/mrc4tt/CounterStrikeSharp/commit/26af716785ecfff7fc591ccab2eaa4571c15e8fc))
* Merge pull request #15 from mrc4tt/chore/bump-hl2sdk-metamod in [#15](https://github.com/mrc4tt/CounterStrikeSharp/pull/15) ([de77d06](https://github.com/mrc4tt/CounterStrikeSharp/commit/de77d065ae601854fb86123688691b2ce179698d))
* ci: resolve the LLVM cross toolchain by directory, not by PATH ([e844444](https://github.com/mrc4tt/CounterStrikeSharp/commit/e844444f86317f74faca6b782f95fa18330fdfb1))
* feat(eng): scan gamedata signatures against binaries on disk ([ca3283a](https://github.com/mrc4tt/CounterStrikeSharp/commit/ca3283a608d0499f9784151412e6d8ad42aeca25))
* ci: build the Windows DLL on every PR via the clang-cl cross toolchain ([8869da9](https://github.com/mrc4tt/CounterStrikeSharp/commit/8869da951d10479bc2ae74008a4bf75ea9a59a45))
* chore: ignore xwin's download cache ([236054e](https://github.com/mrc4tt/CounterStrikeSharp/commit/236054e3075cc9d82471a0f30cd8a5a2d5105d34))
* build: add a clang-cl/xwin toolchain to cross-build win64 from Linux ([e2c30c8](https://github.com/mrc4tt/CounterStrikeSharp/commit/e2c30c84a8e56495fd1544264c1682f28c42968a))
* chore(deps): bump hl2sdk-cs2 to 3b9adbdf and port to the new tier1 API ([31fb4b5](https://github.com/mrc4tt/CounterStrikeSharp/commit/31fb4b51ab1d3d47adf9a8ac42ae1f6d170e4d49))
* chore(deps): bump metamod-source to fa6f80e ([e62768d](https://github.com/mrc4tt/CounterStrikeSharp/commit/e62768dd04f0962611cd9c064318748d21203819))
* Update README.md ([06585bc](https://github.com/mrc4tt/CounterStrikeSharp/commit/06585bcf3acf3f517d78b18a07a32ff629428b97))
* Update README.md ([03ac869](https://github.com/mrc4tt/CounterStrikeSharp/commit/03ac869ff3cb64624bcd8e86a8090a843d48f1d5))

## What's Changed in v1.0.404
* ⠀ ([c824638](https://github.com/mrc4tt/CounterStrikeSharp/commit/c824638984a837bc394b472e50a36020945407f6))
*  ([b212c4f](https://github.com/mrc4tt/CounterStrikeSharp/commit/b212c4ff98aed15ab5d782b9076f1545d1045079))
*  ([f81bdf0](https://github.com/mrc4tt/CounterStrikeSharp/commit/f81bdf0524b2ce7744d64b7ec86ddff9e2df96ae))
*  ([29920c0](https://github.com/mrc4tt/CounterStrikeSharp/commit/29920c0914f7eb24caac85bd07219b21e691b531))
*  ([e6454a4](https://github.com/mrc4tt/CounterStrikeSharp/commit/e6454a44e52cf89904e39f7ba024f48b4c97d74e))
* chore(release): add --linux-only to retry the local act build ([60c88ce](https://github.com/mrc4tt/CounterStrikeSharp/commit/60c88ce85716db8488ce7beb4068dfecadbda3de))
* ci: install node for act from the nodejs.org tarball, not apt ([fe575bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/fe575bb57f8879f8ea1efa844209f6eb3b0d86a4))
* fix(DynamicHook): decode arguments before clearing the result on win64 ([fbb47b2](https://github.com/mrc4tt/CounterStrikeSharp/commit/fbb47b2ba012b6e0b339f75bcaaf48abcf5e169c))

## What's Changed in v1.0.403
* chore: drop funchook and DynoHook submodules (unused since e98f3398) ([e84a520](https://github.com/mrc4tt/CounterStrikeSharp/commit/e84a52040ef3dd7734a58302d534e7b3141eedf4))
* feat: KHook function detours + DynamicHook (upstream PR 1418), keep SourceHook ([e98f339](https://github.com/mrc4tt/CounterStrikeSharp/commit/e98f33983aa8897177254f7b6cf1b7372fe9714f))
* perf(ScriptContext): allocate string finalizer queue lazily ([2f2c08c](https://github.com/mrc4tt/CounterStrikeSharp/commit/2f2c08cf3f68038b057743943639b7792e35bd45))
* chore: drop crash-dump wording from SIGABRT handler comments ([90c5e8e](https://github.com/mrc4tt/CounterStrikeSharp/commit/90c5e8e3176ca741130d3528613c81f150441150))

## What's Changed in v1.0.402
* Revert "feat(transmit): native-side entity hide table for CheckTransmit" ([271a14b](https://github.com/mrc4tt/CounterStrikeSharp/commit/271a14b60efe550e33591006010bb037fe6229ff))
* revert: remove crash dumps and on-disk crash evidence ([74d7394](https://github.com/mrc4tt/CounterStrikeSharp/commit/74d7394a0a3fe2948ea095f2430ee77509a03b5b))
* gamedata: fix EmitSoundFilter and NetworkStateChanged signatures ([ef565b3](https://github.com/mrc4tt/CounterStrikeSharp/commit/ef565b3da15fb87942a6b0b0536118225825c2d9))
* Update CODEOWNERS ([8928680](https://github.com/mrc4tt/CounterStrikeSharp/commit/8928680f60b303fda3e1e27c2c50f8842cc62cd7))
* perf: remove slow-frame profiling and GC/JIT tuning ([0f40d41](https://github.com/mrc4tt/CounterStrikeSharp/commit/0f40d4143c46fdeaeee4533c84ac0572b216060d))

## What's Changed in v1.0.401
* fix: default crash dumps to Triage, not Heap ([9b39df3](https://github.com/mrc4tt/CounterStrikeSharp/commit/9b39df325e4941843d24964353c7bdc2d62419ee))
* feat: name the plugin that was executing when a server died ([09f1e59](https://github.com/mrc4tt/CounterStrikeSharp/commit/09f1e59a9b0d3e8ca9bde8cd73dc12852275a3eb))

## What's Changed in v1.0.400
* Merge branch 'main' of github.com:mrc4tt/CounterStrikeSharp ([e85bd72](https://github.com/mrc4tt/CounterStrikeSharp/commit/e85bd72c5fc74dd1bb2500c5ebccce941c0e3802))
* Update core.example.json ([5bd1346](https://github.com/mrc4tt/CounterStrikeSharp/commit/5bd13467689b5e56eabf65391cab17d5ecc7984d))
* feat: timestamp, build and tick in crash evidence ([611a0bd](https://github.com/mrc4tt/CounterStrikeSharp/commit/611a0bdf4197a9c442f272e5bd5879295599ae3b))
* feat: crash dumps on by default, no per-server setup ([0a6f747](https://github.com/mrc4tt/CounterStrikeSharp/commit/0a6f74761e30f5459df8f8bae2d64cbbf165e224))
* feat: crash evidence on disk — state file, command breadcrumb, dump config ([af00ee8](https://github.com/mrc4tt/CounterStrikeSharp/commit/af00ee89de8479e4c9a0a8a656e7d0a63c590ca5))
* feat: attribute slow frames to the handler, not just the plugin ([7491703](https://github.com/mrc4tt/CounterStrikeSharp/commit/749170333e8d95a78416e42352dfda370a3311d8))
* plop ([70fcca3](https://github.com/mrc4tt/CounterStrikeSharp/commit/70fcca32b1d0e7f3d6dbce36254d5af9aa3c0e5b))
* feat: surface KHook hook-install failures instead of swallowing them ([19d4206](https://github.com/mrc4tt/CounterStrikeSharp/commit/19d420630f1b9d0ac7505fe5d3642fab8509cc0a))
* gamedata: 14181 ([440ddd5](https://github.com/mrc4tt/CounterStrikeSharp/commit/440ddd55678b9d704402043e311a85052bbd1cbd))
* gamedata upd ([0b2e806](https://github.com/mrc4tt/CounterStrikeSharp/commit/0b2e8062b0d057caf22859f74083a5bd3dbb879c))
* Revert "refactor: move inline detours from funchook to KHook" ([c312c5c](https://github.com/mrc4tt/CounterStrikeSharp/commit/c312c5c1387248c4be6cf8490177f5a9f84a8821))
* refactor: move inline detours from funchook to KHook ([888108e](https://github.com/mrc4tt/CounterStrikeSharp/commit/888108e06ecdfbb8567d0e7ff2e8f0bde14de0ce))
* format fix ([915ec14](https://github.com/mrc4tt/CounterStrikeSharp/commit/915ec14d6d937982e88bcd87c467bf6a8c602d4b))
* [test] some changes ([43244d4](https://github.com/mrc4tt/CounterStrikeSharp/commit/43244d4f8551e15cb33532be449acf3e5b48a241))
* 14181 upd ([9147eaa](https://github.com/mrc4tt/CounterStrikeSharp/commit/9147eaa0b48e6015069de80b5968f1c305025aa1))
* gamedata: 14181 (auto-generated from CS2_VibeSignatures) ([57f82e7](https://github.com/mrc4tt/CounterStrikeSharp/commit/57f82e7df023ab0720d3ce70b09f801cb0d08b0a))
* Merge pull request #14 from mrc4tt/chore/automated/schema-update in [#14](https://github.com/mrc4tt/CounterStrikeSharp/pull/14) ([7e9493a](https://github.com/mrc4tt/CounterStrikeSharp/commit/7e9493a199495ce4a89701cd83cfebcc5e83a543))
* chore: update schema definitions to 1.41.8.1 ([7e23f05](https://github.com/mrc4tt/CounterStrikeSharp/commit/7e23f05c519fe0abb4f5f2f3225177eaa7a4738e))
* fix: null-safe original return in KHook post hooks ([6a31c74](https://github.com/mrc4tt/CounterStrikeSharp/commit/6a31c74bca15202ed74676eb78624e9108d75266))
* gamedata: 14180 (auto-generated from CS2_VibeSignatures) ([5921d7b](https://github.com/mrc4tt/CounterStrikeSharp/commit/5921d7ba777f8d3c488c832d8d9015d3942d3672))
* gamedata: 14180 (auto-generated from CS2_VibeSignatures) ([f4694b6](https://github.com/mrc4tt/CounterStrikeSharp/commit/f4694b6e0932b89bd906f936f469aa5c94f958ca))
* gamedata: 14180 (auto-generated from CS2_VibeSignatures) ([43a7c78](https://github.com/mrc4tt/CounterStrikeSharp/commit/43a7c784425eaa5f7eeed34ba0b4912bb268e1c7))
* gamedata: 14180 (auto-generated from CS2_VibeSignatures) ([1982ead](https://github.com/mrc4tt/CounterStrikeSharp/commit/1982ead12e956891656d305f870ddfe256cf5d23))
* chore: ignore gamedata .bak files ([fee67f0](https://github.com/mrc4tt/CounterStrikeSharp/commit/fee67f07249fb8b66ff1a6c87603dd85dc571a45))
* workflow upd ([eae428f](https://github.com/mrc4tt/CounterStrikeSharp/commit/eae428f9f4c79d09faa8ca55171f50b37ac539a0))

## New Contributors
* [@](https://github.com/) made their first contribution

## What's Changed in v1.0.399
* KHook + CustomHudLayout api ([d42e3f1](https://github.com/mrc4tt/CounterStrikeSharp/commit/d42e3f1c3b97a76ca62d3ce10426fead84cd5073))
* plop ([b42bdfe](https://github.com/mrc4tt/CounterStrikeSharp/commit/b42bdfeeb64009648ebe23ee5bff9f846138e614))
* Merge branch 'main' of github.com:mrc4tt/CounterStrikeSharp ([5930918](https://github.com/mrc4tt/CounterStrikeSharp/commit/5930918c0651ae677fa0976a1197525cf9db2aa9))
* feat: Add `CustomHudLayout` api by [@qstage](https://github.com/qstage) ([76abee9](https://github.com/mrc4tt/CounterStrikeSharp/commit/76abee95d4c2bb76cb3cd302c4a8ae271489c4ac))
* feat: Add `CustomHudLayout` api by [@qstage](https://github.com/qstage) ([0622c4b](https://github.com/mrc4tt/CounterStrikeSharp/commit/0622c4b881ae4126ac06f26ec1429e541b1b7654))
* patches ([3ca622e](https://github.com/mrc4tt/CounterStrikeSharp/commit/3ca622e8db49385769c15d06d384b3b555506690))
* Fix sigs for CBaseEntity_EmitSoundFilter ([285f16e](https://github.com/mrc4tt/CounterStrikeSharp/commit/285f16e5da13f69b292d66f1723fb779bef60d3b))
* Merge pull request #13 from mrc4tt/chore/automated/schema-update in [#13](https://github.com/mrc4tt/CounterStrikeSharp/pull/13) ([f3d4904](https://github.com/mrc4tt/CounterStrikeSharp/commit/f3d49043576b4f1c2afd3961fdaeb9f10ba3a8fe))
* chore: update schema definitions to 1.41.7.8 ([134ad37](https://github.com/mrc4tt/CounterStrikeSharp/commit/134ad370e761930785266a34b6abb59ef68bcce1))
* Merge pull request #12 from mrc4tt/mrc4tt-patch-1 in [#12](https://github.com/mrc4tt/CounterStrikeSharp/pull/12) ([94057bf](https://github.com/mrc4tt/CounterStrikeSharp/commit/94057bf06ea6c7521ecd5f6162428497d3c46a73))
* Update gamedata.json [wip] ([d4869cf](https://github.com/mrc4tt/CounterStrikeSharp/commit/d4869cf19b0aaedc3bc981b91457c3db2b4331fb))
* Merge pull request #11 from mrc4tt/chore/automated/schema-update in [#11](https://github.com/mrc4tt/CounterStrikeSharp/pull/11) ([36d1a90](https://github.com/mrc4tt/CounterStrikeSharp/commit/36d1a90f752177e10bc1201baa1bd1691fe5c4f4))
* chore: update schema definitions to 1.41.7.7 ([778994f](https://github.com/mrc4tt/CounterStrikeSharp/commit/778994f3c6dd9ba3c5c3295beab17151f16ade7c))
* test new sigs setmodel ([4850b71](https://github.com/mrc4tt/CounterStrikeSharp/commit/4850b71b1ddb8227f20cc526ba86f32d5a35e5a8))
* core update. ([8a055d8](https://github.com/mrc4tt/CounterStrikeSharp/commit/8a055d8a2536844ee415a68273b45fa4dddf7be6))
* Merge pull request #10 from mrc4tt/chore/automated/schema-update in [#10](https://github.com/mrc4tt/CounterStrikeSharp/pull/10) ([8e7892e](https://github.com/mrc4tt/CounterStrikeSharp/commit/8e7892ed1b32cae63baf97afce549b4aa821b4ea))
* chore: update schema definitions to 1.41.7.4 ([1cd9078](https://github.com/mrc4tt/CounterStrikeSharp/commit/1cd90783583d396b035092d7b32f5360fc6480e8))
* Delete CONTRIBUTING.md ([e1eca8e](https://github.com/mrc4tt/CounterStrikeSharp/commit/e1eca8e99ec09f61b84df3ce96a76dacdace8ca6))
* Merge pull request #9 from mrc4tt/chore/automated/schema-update in [#9](https://github.com/mrc4tt/CounterStrikeSharp/pull/9) ([1fc590b](https://github.com/mrc4tt/CounterStrikeSharp/commit/1fc590b9cbab1343af606bf2876f6bf4e18721c2))
* chore: update schema definitions to 1.41.7.3 ([05a83e6](https://github.com/mrc4tt/CounterStrikeSharp/commit/05a83e64a17bcfe0ff3c54b20d97ac3d0bb0a71d))

## What's Changed in v1.0.398
* feat(transmit): native-side entity hide table for CheckTransmit ([c8a4eb0](https://github.com/mrc4tt/CounterStrikeSharp/commit/c8a4eb0ffe33799db3190432abe712aa9f42ceb6))
* claude update ([b6caa88](https://github.com/mrc4tt/CounterStrikeSharp/commit/b6caa889e88353f2fdafcc175fb3e7594290cf58))
* chore(gamedata): drop MatchZy sigs (now shipped in MatchZy's own gamedata) ([50a4f8c](https://github.com/mrc4tt/CounterStrikeSharp/commit/50a4f8c802c8e4d2917c7a8aebd13d978ecc4cc0))
* feat(gamedata): add MatchZy fork sigs (CCSGameRules_PostCleanUp + grenade Create) ([bf49926](https://github.com/mrc4tt/CounterStrikeSharp/commit/bf49926c3dcec63934d8b942d02fbda70b4387d7))
* chore: modules update ([7fa81b3](https://github.com/mrc4tt/CounterStrikeSharp/commit/7fa81b34b9737836efbc75762a5a9b539406ca14))
* fix(win): use auto for write() return type in fatal_reporter ([b7e23e0](https://github.com/mrc4tt/CounterStrikeSharp/commit/b7e23e0dec66e473631057817cf1e6b2e6d8edf5))
* fix(deps): resolve NU1903 high-severity advisories ([8201961](https://github.com/mrc4tt/CounterStrikeSharp/commit/82019617dd7760758ab96851e76360b07711a2ae))

## What's Changed in v1.0.397
* Update AddEntityIOEvent for the current CS2 ABI ([ed3bcd4](https://github.com/mrc4tt/CounterStrikeSharp/commit/ed3bcd44521e10ac389e9368d914c5a23b745b16))

## What's Changed in v1.0.396
* Merge pull request #8 from mrc4tt/fix/spdlog-symbol-isolation in [#8](https://github.com/mrc4tt/CounterStrikeSharp/pull/8) ([1d8ee94](https://github.com/mrc4tt/CounterStrikeSharp/commit/1d8ee94379f12ed9f0a48d294491e31dd20be29a))
* fix: isolate spdlog symbols to stop RayTrace logger crash ([c4ec11f](https://github.com/mrc4tt/CounterStrikeSharp/commit/c4ec11fea049f1c508ff95b2dc4932bc52418783))

## What's Changed in v1.0.395
* fix respawn ([4411d6a](https://github.com/mrc4tt/CounterStrikeSharp/commit/4411d6a31183dae1873ff5b2c354cafa315a7958))

## What's Changed in v1.0.394
* patch gamedata.json for linux/win ([d268122](https://github.com/mrc4tt/CounterStrikeSharp/commit/d268122aae1a9b0bcae133bde15ee939e0fe988d))
* windows sig included ([1456389](https://github.com/mrc4tt/CounterStrikeSharp/commit/145638990be4083cc5078b3c78a3a31ccdeabece))
* windows(gamedata) and small fix maybe ([63e0bee](https://github.com/mrc4tt/CounterStrikeSharp/commit/63e0beec6e5c4e526341ab014592b51ec95eb2e1))
* test ([6a8068c](https://github.com/mrc4tt/CounterStrikeSharp/commit/6a8068c663327f86a76164f83a6a2665760b3216))

## What's Changed in v1.0.393
* gamedata 14168 update ([811fbc0](https://github.com/mrc4tt/CounterStrikeSharp/commit/811fbc069e24845e5be3578f60a939c363a55344))
* Merge pull request #7 from mrc4tt/fix/schema-cgamesoundeventname-cutldict in [#7](https://github.com/mrc4tt/CounterStrikeSharp/pull/7) ([d681962](https://github.com/mrc4tt/CounterStrikeSharp/commit/d681962600cfe35ea39147ced07e31f0bdeb577f))
* fix(schema): map CGameSoundEventName to string, skip CUtlDict ([03bcc62](https://github.com/mrc4tt/CounterStrikeSharp/commit/03bcc6242b507e6dcf3e6f5c989b1b000eabbe31))
* Merge pull request #6 from mrc4tt/chore/automated/schema-update in [#6](https://github.com/mrc4tt/CounterStrikeSharp/pull/6) ([5cdca7c](https://github.com/mrc4tt/CounterStrikeSharp/commit/5cdca7c1e8c61142ad46a87725a033f6dea3ad7b))
* chore: update schema definitions to 1.41.6.8 ([8ad4d45](https://github.com/mrc4tt/CounterStrikeSharp/commit/8ad4d4598338b62be9a376806fb48dff0e05f420))

## What's Changed in v1.0.392
* fix: parse say-from-bind chat triggers (bind "say !cmd") ([94d3705](https://github.com/mrc4tt/CounterStrikeSharp/commit/94d3705913ac3a09974cfcec08b9dc3554198cd7))
* fix. m_rank typed Span<MedalRank_t> (enum 0-4) ([7682052](https://github.com/mrc4tt/CounterStrikeSharp/commit/768205226d0eb0a00b619004ee4b800ed008bfce))
* Update Asyncfix ([f35fab4](https://github.com/mrc4tt/CounterStrikeSharp/commit/f35fab4463dcc495c7832419c6abe6c50ea55925))
* update sync-schema ([943771f](https://github.com/mrc4tt/CounterStrikeSharp/commit/943771fd1b6e7ca6a00d0b33f8572ce1df697be7))

## What's Changed in v1.0.391
* Gamedata(update): CCSPlayer_WeaponServices_SelectItem ([7c90a68](https://github.com/mrc4tt/CounterStrikeSharp/commit/7c90a6883b795462decad4de95c2fbe06692f313))

## What's Changed in v1.0.390
* fix: Correct the trigger timing of the C# OnMapEnd listener ([a6068d9](https://github.com/mrc4tt/CounterStrikeSharp/commit/a6068d938a2a2fed88cc7cca24cb9ba5dbbfb04b))

## What's Changed in v1.0.389
* ups ([4e0ca46](https://github.com/mrc4tt/CounterStrikeSharp/commit/4e0ca4611d603830700526012e75efdf1dfe789e))
* feat: Profiler and SlowFrameReporter ([9daac98](https://github.com/mrc4tt/CounterStrikeSharp/commit/9daac985d7d116ad5fcd065d1a86f34f897e88fb))
* update ([a209380](https://github.com/mrc4tt/CounterStrikeSharp/commit/a20938074e5010ea2341ec9cbeccc2614bd10a01))
* Merge pull request #5 from mrc4tt/logging-resilience-and-lazy-gamedata in [#5](https://github.com/mrc4tt/CounterStrikeSharp/pull/5) ([eefb551](https://github.com/mrc4tt/CounterStrikeSharp/commit/eefb551b8d256bb33ab50e3b408ca2e99d6ccf2a))
* patch ([86445d5](https://github.com/mrc4tt/CounterStrikeSharp/commit/86445d5443135e0ae7a5f22335cd6f1dd91320ea))
* . ([c3e2093](https://github.com/mrc4tt/CounterStrikeSharp/commit/c3e2093685f7189577cfcacc0fe8af014c5f2414))
* fix(log): anchor log file under addons root + never crash on open failure ([c1d8bba](https://github.com/mrc4tt/CounterStrikeSharp/commit/c1d8bba0de69049da27850bf48aa634265adfc31))
* refactor(nullable): BasePlugin injected props + model derefs (batch 5) ([310f28e](https://github.com/mrc4tt/CounterStrikeSharp/commit/310f28e9bb75f9733a75c56d83fb9c44216f2e55))
* refactor(nullable): clear ScriptContext + PluginContext warnings (batch 4) ([4e2a6aa](https://github.com/mrc4tt/CounterStrikeSharp/commit/4e2a6aaf02e6ecff5ed427ba68c072f18426ad9a))
* refactor(nullable): clear internal nullable warnings (batch 3) ([124dcbc](https://github.com/mrc4tt/CounterStrikeSharp/commit/124dcbc91d1c55f2a843e6d194f5f7201b2f0754))
* refactor(nullable): clear internal nullable warnings (batch 2) ([5841f51](https://github.com/mrc4tt/CounterStrikeSharp/commit/5841f5183266ef52df994fd28f326ba81b590c9d))
* refactor(nullable): clear zero-ripple nullable warnings (batch 1) ([18faa93](https://github.com/mrc4tt/CounterStrikeSharp/commit/18faa937a01e6ad9b2605ff5811343fe117cf351))
* fix: disable obsolete upstream ApiCompat validation ([3538d41](https://github.com/mrc4tt/CounterStrikeSharp/commit/3538d414a44d2f38cc95431e5502d5b4fb8bf1c1))
* chore: trim cosmetic warnings, stop suppressions churn, add verbosity tests ([88a0bca](https://github.com/mrc4tt/CounterStrikeSharp/commit/88a0bcace4997feaeaee76820d33727bcec79a2f))
* feat: leaner boot logs, lazy gamedata resolution, and unload teardown ([49a0f9a](https://github.com/mrc4tt/CounterStrikeSharp/commit/49a0f9a87e832d61fdd797061f7c49a2d2929a1d))
* . ([d401978](https://github.com/mrc4tt/CounterStrikeSharp/commit/d4019785e97cc99a03fee429b7a44ab7e1372285))
* fix ([6e0e6d2](https://github.com/mrc4tt/CounterStrikeSharp/commit/6e0e6d246b30254c636ec3cac347fec08def6930))
* : ([5eec4fa](https://github.com/mrc4tt/CounterStrikeSharp/commit/5eec4fab5c235f36603130bbbda3f7bcb7d56e05))
* plop ([73e2b23](https://github.com/mrc4tt/CounterStrikeSharp/commit/73e2b23e72268f13e6daa93555f3a066093784f9))

## What's Changed in v1.0.388
* fix gamedata ([2803cdf](https://github.com/mrc4tt/CounterStrikeSharp/commit/2803cdf3e3eab2982c52456735f0f4133dd3c78b))
* ops ([35158bc](https://github.com/mrc4tt/CounterStrikeSharp/commit/35158bc2caa32cff8185ddfc909f823b7b8c6dd2))

## What's Changed in v1.0.387
* . ([cb6b930](https://github.com/mrc4tt/CounterStrikeSharp/commit/cb6b9304412f30bea9bef47cf0a30bf8d912e654))
* CCSNavArea update and some stuff revert I think.... lol ([09a80dd](https://github.com/mrc4tt/CounterStrikeSharp/commit/09a80dd7dab91c3e549a539d6fe388b2b0592a36))
* update packages from examples ([a72f7fd](https://github.com/mrc4tt/CounterStrikeSharp/commit/a72f7fd9158051e40fe652c4c7ddc45cdfea63bf))
* update permisison ([ceb474d](https://github.com/mrc4tt/CounterStrikeSharp/commit/ceb474defa17ebb5b1ac5d840c599890166b4622))
* update ([395e7b5](https://github.com/mrc4tt/CounterStrikeSharp/commit/395e7b5cbe284799e3eb5589e0c7172f3d40e8df))

## What's Changed in v1.0.386
* patcheZ ([6fc27ed](https://github.com/mrc4tt/CounterStrikeSharp/commit/6fc27ed229366d4b3736ba3bfbb3e5d6c72c0d8e))
* Update README.md ([5dd0928](https://github.com/mrc4tt/CounterStrikeSharp/commit/5dd0928d1ecdbe1b631c2a6bf7df276c64f3b7e7))
* Update README.md ([1f58e4d](https://github.com/mrc4tt/CounterStrikeSharp/commit/1f58e4d1e07bb0d7af82be8395b0be282c03e0e1))
* fix some menu by some plugins wont popup. ([7e895f4](https://github.com/mrc4tt/CounterStrikeSharp/commit/7e895f4f9fe8d8e3dff102d0e6f4a333a37125d7))
* Add log-errors.txt ([01dea32](https://github.com/mrc4tt/CounterStrikeSharp/commit/01dea32ecbf9f46ddf00c24f8f26b4ea171280aa))
* Feat: plugins/shared information, if server crash due plugin error ([dadcd8f](https://github.com/mrc4tt/CounterStrikeSharp/commit/dadcd8fe7234118004d6cf57042f709a8a703ec0))
* small patchz ([0d78577](https://github.com/mrc4tt/CounterStrikeSharp/commit/0d78577837ca0856c84df0d65de68c721e2adf51))
* Update README.md ([88095af](https://github.com/mrc4tt/CounterStrikeSharp/commit/88095afc9a39fec26b72fc2b79c8acd95a789594))
* small patchEZ. ([3c25572](https://github.com/mrc4tt/CounterStrikeSharp/commit/3c2557291eae4f51d0314b09d4b6e1bf75460be9))
* Feat: MOOOOREE patches. ([128dce6](https://github.com/mrc4tt/CounterStrikeSharp/commit/128dce6c7396cc19baa179cf2ff2c9520152a6f2))
* fix MaxEdictBits ([35471da](https://github.com/mrc4tt/CounterStrikeSharp/commit/35471da607d093a7d06e34ffc911f094b2c531fa))
* word fix ([b101f0e](https://github.com/mrc4tt/CounterStrikeSharp/commit/b101f0e41dcdb63ce0acc37c53f6e69383a1592e))
* merge: chat trim to avoid OOB ([daeca28](https://github.com/mrc4tt/CounterStrikeSharp/commit/daeca28111e2fa3d119475735cd056926ad5d5fc))
* chore: update schema definitions to 1.41.6.5 ([82c7300](https://github.com/mrc4tt/CounterStrikeSharp/commit/82c7300b293a6e8bffd67f70ffce327e043403e4))
* Merge branch 'feat/dotnet10' ([ed7a869](https://github.com/mrc4tt/CounterStrikeSharp/commit/ed7a869f2478a95a7ecfd86b68d36ba9d4f5101c))
* .NET10 ([e406167](https://github.com/mrc4tt/CounterStrikeSharp/commit/e406167c6d7b3ec64e3e272dba14586df0a40fe6))
* Update README.md ([75c8934](https://github.com/mrc4tt/CounterStrikeSharp/commit/75c8934cb118b5327338a376c762ae952d336d8e))
* soz ARM.. ([f5d2b78](https://github.com/mrc4tt/CounterStrikeSharp/commit/f5d2b781c75551182a937b3614279deeb3f8d0a1))

## What's Changed in v1.0.384
* test. ([983c38f](https://github.com/mrc4tt/CounterStrikeSharp/commit/983c38f7a2538e9d24ac0345dafe4ed63abffebd))
* update for c47b3f6 ([2e520bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/2e520bbd88209ff5ab2103fbb02e1285ab3c6caa))
* Task<TResult> ([727c6f9](https://github.com/mrc4tt/CounterStrikeSharp/commit/727c6f98afa14f77386e63084c1fa28b908a98ea))
* Merge pull request #4 from mrc4tt/chore/automated/schema-update in [#4](https://github.com/mrc4tt/CounterStrikeSharp/pull/4) ([752073b](https://github.com/mrc4tt/CounterStrikeSharp/commit/752073b258b7ad52a1207e6cfd95100647989454))
* chore: update schema definitions to 1.41.6.2 ([0bb8963](https://github.com/mrc4tt/CounterStrikeSharp/commit/0bb89639fad712682f16c7fb6127e77bf5076332))
* untested: Hook_StartupServer against spurious second call (HLTV wakeup / ss_dead) ([c47b3f6](https://github.com/mrc4tt/CounterStrikeSharp/commit/c47b3f6ebbe238137508cf4070023dfb1d55cd17))

## What's Changed in v1.0.383
* Merge pull request #3 from mrc4tt/chore/automated/schema-update in [#3](https://github.com/mrc4tt/CounterStrikeSharp/pull/3) ([ac8c94b](https://github.com/mrc4tt/CounterStrikeSharp/commit/ac8c94b01d86b390aeaca0d163f5f8aa2f2d879b))
* chore: update schema definitions to 1.41.6.0 ([e353b87](https://github.com/mrc4tt/CounterStrikeSharp/commit/e353b87f2a4ad333010426a6ef98568cc0d7e3fb))

## What's Changed in v1.0.382
* ooops dont crash plugins restart if updated after upload. GG ([08f030f](https://github.com/mrc4tt/CounterStrikeSharp/commit/08f030f1a29ebc162c19bd7580a96fbf61b1ddab))
* Revert "test: support for plugins/customNAME/pluginname.dll" ([c7fd1fb](https://github.com/mrc4tt/CounterStrikeSharp/commit/c7fd1fbf464eace4f080860d8a6a43966290fe0c))
* Revert "Fix plugin refuse reload (due error) opps" ([6600134](https://github.com/mrc4tt/CounterStrikeSharp/commit/66001346dfa5ad649d9cfd3514346462f0bff680))

## What's Changed in v1.0.381
* Fix plugin refuse reload (due error) opps ([eeccf50](https://github.com/mrc4tt/CounterStrikeSharp/commit/eeccf50f69dbd28d181ad7082ddca886d6d45a9f))
* test: support for plugins/customNAME/pluginname.dll ([59113b6](https://github.com/mrc4tt/CounterStrikeSharp/commit/59113b6389adac71abb2b2cd25bdfe42f7ce2ca7))
* fix CCSPlayerController.cs ([46372ce](https://github.com/mrc4tt/CounterStrikeSharp/commit/46372ceac423ab44961e5fc09f68396dee652ad5))
* patch CCSPlayer_ItemServices.cs ([4320db0](https://github.com/mrc4tt/CounterStrikeSharp/commit/4320db00152746aab4f3006a018845cb1a39fa31))
* Merge pull request #2 from mrc4tt/chore/automated/schema-update in [#2](https://github.com/mrc4tt/CounterStrikeSharp/pull/2) ([f22325d](https://github.com/mrc4tt/CounterStrikeSharp/commit/f22325d5c645059d75f4189328391a7678d1b379))
* chore: update schema definitions to 1.41.5.8 ([332d100](https://github.com/mrc4tt/CounterStrikeSharp/commit/332d100b46d9d366de03d468d297dd36bad66261))
* fix workflow ([6e4ed56](https://github.com/mrc4tt/CounterStrikeSharp/commit/6e4ed5672be1bf373b62242be3d57fa0b4f1e413))
* feat: TakeDamage back, SharedPluginFileWatcher, latest gamedata ([848e808](https://github.com/mrc4tt/CounterStrikeSharp/commit/848e808e27d7be0c8ad53cd0a61dde919a18ed40))
* fix schema file ([f6633c4](https://github.com/mrc4tt/CounterStrikeSharp/commit/f6633c45a2ad6defa57f9c4ceb06f5399128b100))
* small update ([07ab204](https://github.com/mrc4tt/CounterStrikeSharp/commit/07ab20414cf444e87f019c644c76baf214c0f7cb))

## What's Changed in v1.0.380
* fix readme ([0805adc](https://github.com/mrc4tt/CounterStrikeSharp/commit/0805adce76c2e501d6030a774136b4e777142003))
* fix: patch and missed fix for EntitySystem ([5c6f7f1](https://github.com/mrc4tt/CounterStrikeSharp/commit/5c6f7f196ea43ba2ab3726e995f65368c0aa45e0))
* feat: lettryandseeifmypluginnolongercrashofthisversion ([478de78](https://github.com/mrc4tt/CounterStrikeSharp/commit/478de7836de006c6c86ba0172cabdf07f5106d7c))
* fix: update CBaseEntity_TakeDamageOld linux signature by [@tk1114632](https://github.com/tk1114632) ([d935b08](https://github.com/mrc4tt/CounterStrikeSharp/commit/d935b08cfa040c9b9c238615a544e1119bf10c29))
* fix: apply changes for AG2 update by [@roflmuffin](https://github.com/roflmuffin) ([8a9fbe8](https://github.com/mrc4tt/CounterStrikeSharp/commit/8a9fbe8fb5e1f50124911fec823d0cf07357a71f))
* perf: improve ScriptContext performance by [@roflmuffin](https://github.com/roflmuffin) ([9b6d971](https://github.com/mrc4tt/CounterStrikeSharp/commit/9b6d971a04419aafeb54ca767143769a5b71be36))
* test: add benchmarking script by [@roflmuffin](https://github.com/roflmuffin) ([1dbed74](https://github.com/mrc4tt/CounterStrikeSharp/commit/1dbed74afd5b73cf50a5105cad7a2a5c60dddc73))
* chore: Update Schema Definitions to 1.41.4.1 by [@roflmuffin](https://github.com/roflmuffin) ([4799da3](https://github.com/mrc4tt/CounterStrikeSharp/commit/4799da3eae839dcba206f8ad8f23385b9b7e9529))
* fix: Update Linux signatures for PostThink and TerminateRound by [@ianlucas](https://github.com/ianlucas) ([03a452c](https://github.com/mrc4tt/CounterStrikeSharp/commit/03a452ca37f310d8a7d25c0370ef6787565f5116))
* fix(gamedata): Update linux sig for CEntitySystem_AddEntityIOEvent by [@xLeviNx](https://github.com/xLeviNx) ([4006494](https://github.com/mrc4tt/CounterStrikeSharp/commit/4006494c1edd530c861cee93375c555f455e7155))
* chore(deps): bump libraries/hl2sdk-cs2 from `2530f5d` to `1227cc3` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([aa89325](https://github.com/mrc4tt/CounterStrikeSharp/commit/aa89325cd7a3767f3a586e762dcb344988078d06))
* chore: Update Schema Definitions to 1.41.3.5 by [@roflmuffin](https://github.com/roflmuffin) ([c543797](https://github.com/mrc4tt/CounterStrikeSharp/commit/c5437970f72242619d5da44b03bdfcf803187528))
* refactor: Fix memory leak caused by allocating `Vector`, `QAngle`, etc. class objects by [@ELDment](https://github.com/ELDment) ([f06283a](https://github.com/mrc4tt/CounterStrikeSharp/commit/f06283aebc580b52e472684341583db58f9f896d))
* chore(schema): Update Schema Definitions to 1.41.3.3 by [@roflmuffin](https://github.com/roflmuffin) ([60db1df](https://github.com/mrc4tt/CounterStrikeSharp/commit/60db1df2a21e22c4d29c8108d0f45f92bea9f759))
* fix: use personal PAT for cronjob PRs by [@roflmuffin](https://github.com/roflmuffin) ([acc5744](https://github.com/mrc4tt/CounterStrikeSharp/commit/acc57441391a629ead8a4af788f4a87bf92fba5b))
* feat(schema): add cronjob to re-generate schema by [@roflmuffin](https://github.com/roflmuffin) ([f0d6512](https://github.com/mrc4tt/CounterStrikeSharp/commit/f0d6512e7be4bbdec8cc0f9e38d2813540985b35))
* fix: setup server next frame listeners at startup by [@roflmuffin](https://github.com/roflmuffin) ([dc138c1](https://github.com/mrc4tt/CounterStrikeSharp/commit/dc138c16f3e63ce2fb8f364da5c1d418a3214d84))
* fix: update windows signatures for CCSPlayerPawnBase and CCSGameRules by [@K4ryuu](https://github.com/K4ryuu) ([9841c92](https://github.com/mrc4tt/CounterStrikeSharp/commit/9841c92e2da1d1f389f2374e4fb0f556f2a3e1a5))
* fix: update set state changed offset for linux by [@roflmuffin](https://github.com/roflmuffin) ([3262827](https://github.com/mrc4tt/CounterStrikeSharp/commit/326282757fe094cc2eabfcb32fc8e86f6db9aabe))
* fix: CPlayerPawnComponent pawn reference by [@roflmuffin](https://github.com/roflmuffin) ([1614e5c](https://github.com/mrc4tt/CounterStrikeSharp/commit/1614e5c50c8f80063902fe282b28dafd46ad0135))
* fix(schema): update schema after followup update by [@roflmuffin](https://github.com/roflmuffin) ([c1d6bf4](https://github.com/mrc4tt/CounterStrikeSharp/commit/c1d6bf4f838de75382e91f8232bbe2f9b96d2b0f))
* fix: bump sdk & update gamedata for patch 1.41.3.x by [@roflmuffin](https://github.com/roflmuffin) ([fe3e32f](https://github.com/mrc4tt/CounterStrikeSharp/commit/fe3e32f37984da992c6ec331525252eadc18c509))
* fix(schema): update schema for 1.41.3.0 by [@roflmuffin](https://github.com/roflmuffin) ([f9617b9](https://github.com/mrc4tt/CounterStrikeSharp/commit/f9617b9a7e52d30d5c5c4433aa8c7ce0e3ad7e16))
* feat: adds configurable limit to `NextFrame` tasks allowed to execute per frame by [@roflmuffin](https://github.com/roflmuffin) ([925fec0](https://github.com/mrc4tt/CounterStrikeSharp/commit/925fec04801fc09ce294051055b761069fcb733f))
* chore(deps): bump libraries/hl2sdk-cs2 from `6e735c1` to `aba345d` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([2eea759](https://github.com/mrc4tt/CounterStrikeSharp/commit/2eea759a2c8cc61bd2679157b78a6e4fb1f51a0e))
* fix linux signature for CBaseEntity_TakeDamageOld ([90d3a12](https://github.com/mrc4tt/CounterStrikeSharp/commit/90d3a1222e9f59766855387a778f93325b43f060))
* . ([00f0a26](https://github.com/mrc4tt/CounterStrikeSharp/commit/00f0a265f5cf577bcec019486aacc33f6bf2df5f))
* opps ([4f77d82](https://github.com/mrc4tt/CounterStrikeSharp/commit/4f77d82d9b1bd0dcc06a4a9ca8544d1c1403b2cf))
* patch gamedata(win/linux) ([7004291](https://github.com/mrc4tt/CounterStrikeSharp/commit/7004291b9f8eb3aef0ae256137b77111ab9484e7))

## New Contributors
* [@tk1114632](https://github.com/tk1114632) made their first contribution

## What's Changed in v1.0.378
* node.js for act only ([6d518bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/6d518bba243b9208ee422ded06bd34067e57ea6d))

## What's Changed in v1.0.376
* test new action ([d3f0fd1](https://github.com/mrc4tt/CounterStrikeSharp/commit/d3f0fd1530abfce10b3cd1fb9fbe41eca217f24b))
* feat: update API.cs ([69a2382](https://github.com/mrc4tt/CounterStrikeSharp/commit/69a23820e33d179178092499134171aa3827616b))

## What's Changed in v1.0.374
* ag2 update-test (gamedata LINUX only updated) ([d5845aa](https://github.com/mrc4tt/CounterStrikeSharp/commit/d5845aa6a50c63fefb9a7bdf5c75a9aa187d4b38))
* testing ([6398b28](https://github.com/mrc4tt/CounterStrikeSharp/commit/6398b28aa2634d5994a51a936b702ee49b2f33ac))
* devtest-fixmanaged ([994d603](https://github.com/mrc4tt/CounterStrikeSharp/commit/994d6030bd20319643ea9c9a2740bb3c2c2b7951))
* Test dev ([62ee568](https://github.com/mrc4tt/CounterStrikeSharp/commit/62ee56821454224fa3750a7aa56baa525d7316ea))
* forgot gamedata update ops ([d89f292](https://github.com/mrc4tt/CounterStrikeSharp/commit/d89f292e528a2f87d134fc1692e4a6fd3ed34170))

## What's Changed in v1.0.373
* test unsafe fix ([fcbfba4](https://github.com/mrc4tt/CounterStrikeSharp/commit/fcbfba4c590915b2ada736e7b9e39e41d169bdfc))

## What's Changed in v1.0.372
* gamedata upd ([00a416b](https://github.com/mrc4tt/CounterStrikeSharp/commit/00a416bc385cebb3a3655bf86c957c9b53da6f6b))

## What's Changed in v1.0.371
* Fix entity error ([46b0974](https://github.com/mrc4tt/CounterStrikeSharp/commit/46b0974111ec1fb7e6be7cd959bbcba7ca405759))
* patch ([205d173](https://github.com/mrc4tt/CounterStrikeSharp/commit/205d173a23bc787481bceee5ebd5498af65ac72e))

## What's Changed in v1.0.370
* . ([c5d793c](https://github.com/mrc4tt/CounterStrikeSharp/commit/c5d793ce006e9314221d499507dd861746c57fa9))

## What's Changed in v1.0.369
* test2 ([9a86a95](https://github.com/mrc4tt/CounterStrikeSharp/commit/9a86a957ea0b5996ea3a8f00b77d38d58b5d3f0f))
* test ([4c2daf4](https://github.com/mrc4tt/CounterStrikeSharp/commit/4c2daf41c9af8ce7ff5c407293ec420eb54211e2))
* . ([520a54c](https://github.com/mrc4tt/CounterStrikeSharp/commit/520a54cb18846c6fa6bf6f5289d87fe2e7a08254))

## What's Changed in v1.0.368
* fix format again ([cfeb30f](https://github.com/mrc4tt/CounterStrikeSharp/commit/cfeb30fa78049639df1c5c637252252b99015cba))
* revert back to use 8.0.3 hostfxr ([2910e70](https://github.com/mrc4tt/CounterStrikeSharp/commit/2910e708fa19ab1ce55cad8ee605faa34d7ff069))

## What's Changed in v1.0.367
* 0x38 ([3f340e0](https://github.com/mrc4tt/CounterStrikeSharp/commit/3f340e0a5f7a9f0f65b7c6c36c7f9c4064966616))

## What's Changed in v1.0.366
* feat: manual update ([2a16897](https://github.com/mrc4tt/CounterStrikeSharp/commit/2a1689790d8e10b1106cfabc35fa3e59954b31c7))

## What's Changed in v1.0.365
* next frame listeners at start ([2fc5309](https://github.com/mrc4tt/CounterStrikeSharp/commit/2fc53096672219c7df9ae542c3b8d6ee802f4794))

## What's Changed in v1.0.364
* . ([1a14656](https://github.com/mrc4tt/CounterStrikeSharp/commit/1a146562d541dcea3313b2ff4fd19b1f57a39889))

## What's Changed in v1.0.363
* . ([95d40fa](https://github.com/mrc4tt/CounterStrikeSharp/commit/95d40faf96b089810f488a284b73b7e40f43ecfc))
* fix: bump sdk & update gamedata for patch 1.41.3.x by [@roflmuffin](https://github.com/roflmuffin) ([d2a32eb](https://github.com/mrc4tt/CounterStrikeSharp/commit/d2a32ebc24a89ddd402360ee9b95443b5f5b5e8b))

## What's Changed in v1.0.362
* UTF8 huh ([5c71dcd](https://github.com/mrc4tt/CounterStrikeSharp/commit/5c71dcdfa3c6add4f935925bbbb23320b6395004))

## What's Changed in v1.0.361
* Update Linux signatures in gamedata.json ([4b47dde](https://github.com/mrc4tt/CounterStrikeSharp/commit/4b47dde964029137f80dbc0531ab08e7af4a0fb3))
* fix(schema): update schema for 1.41.3.0 by [@roflmuffin](https://github.com/roflmuffin) ([17e88c5](https://github.com/mrc4tt/CounterStrikeSharp/commit/17e88c587c7349c3928e02a692c427fd18556974))

## What's Changed in v1.0.360
* Test: memory ([b9f8fca](https://github.com/mrc4tt/CounterStrikeSharp/commit/b9f8fcae9df9200ce0cab0e2237e948f990054af))

## What's Changed in v1.0.359
* Fix Windows runtime: Download hostfxr.dll separately ([bfaf02b](https://github.com/mrc4tt/CounterStrikeSharp/commit/bfaf02b1c947f3af3228def30bac3171587f874e))
* opps... ([94bab9f](https://github.com/mrc4tt/CounterStrikeSharp/commit/94bab9f6e89a5ce5aa648a7f2084af80e3aa7cb3))
* Test: changes for dotnet_host ([36ff475](https://github.com/mrc4tt/CounterStrikeSharp/commit/36ff475524facfc0f90fce132ecf6c560caf68d4))
* nextframe limit ([b553c9d](https://github.com/mrc4tt/CounterStrikeSharp/commit/b553c9d87542211954415eda34604884e93132bb))
* Add Debian 13 and Ubuntu 24 support to README ([0b1d041](https://github.com/mrc4tt/CounterStrikeSharp/commit/0b1d0414b29c05d16f83ca92de4a98bb19b8093c))

## What's Changed in v1.0.358
* winfix 0.1 ([2202f2e](https://github.com/mrc4tt/CounterStrikeSharp/commit/2202f2ea14940e270ab3b8cd975c778cdb3de7e8))
* windows-build fix? ([07d368e](https://github.com/mrc4tt/CounterStrikeSharp/commit/07d368ee988e6807c4fbdc62bbfe030eb2cf3bf9))
* format ([a09c438](https://github.com/mrc4tt/CounterStrikeSharp/commit/a09c438055b87d514d518ff8bda8fe9c5342abb4))
* fix dotnet ([857e800](https://github.com/mrc4tt/CounterStrikeSharp/commit/857e800422e0e072c5a7662f6082b25a91d89cce))
* try again ([933273d](https://github.com/mrc4tt/CounterStrikeSharp/commit/933273df056d1e847bacbbc8a42816089e95a920))
* fix workflow again ([1d5fb6f](https://github.com/mrc4tt/CounterStrikeSharp/commit/1d5fb6fb25010fcb50c9c57418493cae06b9b00b))
* Feat: fix flags to work - if admin has single flag from customDB ([5fd5ae9](https://github.com/mrc4tt/CounterStrikeSharp/commit/5fd5ae9e50e9a457bbad467427d533d855b6c7f1))
* test: workflow ([f1219bd](https://github.com/mrc4tt/CounterStrikeSharp/commit/f1219bd3ec420f37bea2b4edce3fcbec84cf3399))

## What's Changed in v1.0.357
* temp: fix z permission to work, rest need rework ([4d23c41](https://github.com/mrc4tt/CounterStrikeSharp/commit/4d23c419fcf2f6ca6e3d44237e65c51946b40fad))

## What's Changed in v1.0.356-beta
* feat: fix sourcemod-style support/aliases ([77a6cb0](https://github.com/mrc4tt/CounterStrikeSharp/commit/77a6cb0fc1c49158712ff1d27346dfb94ce4745e))
* feat: support sourcemod admin-flags examples ([24accbf](https://github.com/mrc4tt/CounterStrikeSharp/commit/24accbfbca0744b5eb6420cc17c5cfe3ff53649b))
* fix space ([6f25619](https://github.com/mrc4tt/CounterStrikeSharp/commit/6f2561902ca541c5e3a414e501f14c0312686d9a))
* fix build ([5cdec9b](https://github.com/mrc4tt/CounterStrikeSharp/commit/5cdec9bd329327fa8926a631877cadef47fbec5b))
* . ([9c85df6](https://github.com/mrc4tt/CounterStrikeSharp/commit/9c85df63e2c38f7f6d801ceabc734ecd758f0ddc))
* feat: fix ([d725e8a](https://github.com/mrc4tt/CounterStrikeSharp/commit/d725e8a9cf97c3e06c7ddb7e1602e04aeb4c46fe))
* fix: `TerminateRound` parameter order mismatch by [@ELDment](https://github.com/ELDment) ([7dbb12f](https://github.com/mrc4tt/CounterStrikeSharp/commit/7dbb12f72ce09dff0efca71d0c3591862c222d53))
* fix: ensure compatibility with `CS2Fixes` by [@ELDment](https://github.com/ELDment) ([9a8d45c](https://github.com/mrc4tt/CounterStrikeSharp/commit/9a8d45c9e646ed6419f54fbd0205cca9e2d1e612))
* tests: fix unhooking of some functions in tests by [@roflmuffin](https://github.com/roflmuffin) ([c0093a6](https://github.com/mrc4tt/CounterStrikeSharp/commit/c0093a6ced7767c240cf1a474ed12411f3854b57))
* chore(deps): bump libraries/hl2sdk-cs2 from `3bb772f` to `6e735c1` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([3485169](https://github.com/mrc4tt/CounterStrikeSharp/commit/3485169de126aa15fa2326944898160fbbb5316a))
* fix(async): nested nextframes now run on expected tick by [@roflmuffin](https://github.com/roflmuffin) ([3a0093b](https://github.com/mrc4tt/CounterStrikeSharp/commit/3a0093b3950be98166ba10953a0a7668cab7a3d8))
* fix: use dynohook for take damage for compatibility by [@roflmuffin](https://github.com/roflmuffin) ([38c64c1](https://github.com/mrc4tt/CounterStrikeSharp/commit/38c64c1c330605817561d62bd6b7154c972c77fa))
* feat(timers): run timer logic every tick to enable tick based timers by [@roflmuffin](https://github.com/roflmuffin) ([55d7939](https://github.com/mrc4tt/CounterStrikeSharp/commit/55d79391693cfe3f9ddd45ed8bc4d75598a68386))
* perf: improve performance of next frame and next world update by [@roflmuffin](https://github.com/roflmuffin) ([5895683](https://github.com/mrc4tt/CounterStrikeSharp/commit/5895683e5d1e989c25eb4f809f857f05dfb97cf3))
* fix(async): Server.NextFrame not queueing after 1024 concurrent tasks by [@roflmuffin](https://github.com/roflmuffin) ([39d26d1](https://github.com/mrc4tt/CounterStrikeSharp/commit/39d26d1e954ff320a5da0d29b5824741bf513657))
* tests: add more in-game tests by [@roflmuffin](https://github.com/roflmuffin) ([fb27d6f](https://github.com/mrc4tt/CounterStrikeSharp/commit/fb27d6fa6f236ba5bf6c5c008f6254e05d0c250f))
* fix: ensure compatibility with `CS2Fixes` by [@ELDment](https://github.com/ELDment) ([b0e25fd](https://github.com/mrc4tt/CounterStrikeSharp/commit/b0e25fd5c2c7ee945f976f6db383dfea3dec4315))

## What's Changed in v1.0.355
* We dont need to publish nuget ([0d1563b](https://github.com/mrc4tt/CounterStrikeSharp/commit/0d1563b9fa12d3ef67c7cedce145e0a5be67e469))

## What's Changed in v1.0.354
* small fixes ([89be6ee](https://github.com/mrc4tt/CounterStrikeSharp/commit/89be6ee048511a2d407d2547b8108bf3fc84eac2))
* Fix: code-format ([7400d62](https://github.com/mrc4tt/CounterStrikeSharp/commit/7400d622f4ae82d1b7aa4fb0cdb6fdb53940b09e))
* Fix Debian 13 Support + Added support for CommandLine ([bd990b9](https://github.com/mrc4tt/CounterStrikeSharp/commit/bd990b9a6a883ef6efbafef54d451915e9802ee2))

## What's Changed in v1.0.353
* chore(release): v1.0.353 ([0bbcc38](https://github.com/mrc4tt/CounterStrikeSharp/commit/0bbcc38f4cec259618dc1fa3beabe4e1a1addce9))
* DEB13 support? ([ce61d68](https://github.com/mrc4tt/CounterStrikeSharp/commit/ce61d6803a2a9e1e77e27f5916015a687551ddcb))

## New Contributors
* [@mrc4tt](https://github.com/mrc4tt) made their first contribution

## What's Changed in v1.0.352
* feat(listeners): add entity & player damage listeners by [@roflmuffin](https://github.com/roflmuffin) ([395b237](https://github.com/mrc4tt/CounterStrikeSharp/commit/395b237dce74f4b1d933e8df3e5518818107b274))

## What's Changed in v1.0.351
* feat: add `CEntityKeyValues` with dispatch by [@roflmuffin](https://github.com/roflmuffin) ([0112853](https://github.com/mrc4tt/CounterStrikeSharp/commit/011285338148436f97768fc6849e1719f59398a7))

## What's Changed in v1.0.350
* Revert "fix(admin): root flags in RequirePermissionsOr & registering admin groups " by [@roflmuffin](https://github.com/roflmuffin) ([50a42a2](https://github.com/mrc4tt/CounterStrikeSharp/commit/50a42a2472173b13093353e6efc652c233356555))

## What's Changed in v1.0.349
* feat(memory): allow hooking of offset based virtual functions by [@roflmuffin](https://github.com/roflmuffin) ([3990128](https://github.com/mrc4tt/CounterStrikeSharp/commit/3990128c8cfd1ba1eb97223c7b34210ca2dc9205))
* fix(admin): root flags in RequirePermissionsOr & registering admin groups by [@zonical](https://github.com/zonical) ([436fca1](https://github.com/mrc4tt/CounterStrikeSharp/commit/436fca197d22051a732c780d82ddd958c767c310))
* chore(i18n): add Simplified and Traditional Chinese translations by [@ELDment](https://github.com/ELDment) ([cfab6af](https://github.com/mrc4tt/CounterStrikeSharp/commit/cfab6af7e156dc8eb4f6289291610af7b914a0bb))
* fix(schema): add missing `new` property specifiers by [@roflmuffin](https://github.com/roflmuffin) ([00fccae](https://github.com/mrc4tt/CounterStrikeSharp/commit/00fccae3793bf4e136708cefc74bd5360a20cc9c))
* chore(ci): auto merge hl2sdk dependabot PRs by [@roflmuffin](https://github.com/roflmuffin) ([1091401](https://github.com/mrc4tt/CounterStrikeSharp/commit/109140185533a5744c3de16d299b1f4c6740d3f0))
* chore(deps): revert back to daily dependabot updates by [@roflmuffin](https://github.com/roflmuffin) ([1ac05e7](https://github.com/mrc4tt/CounterStrikeSharp/commit/1ac05e70dad4a9f65c0c180408756047d7d4a4dc))
* chore(deps): run dependabot every 15 minutes by [@roflmuffin](https://github.com/roflmuffin) ([1460830](https://github.com/mrc4tt/CounterStrikeSharp/commit/146083050e421a61afb8c1d9fdf63ddcab0d5ffb))
* chore(deps): update hl2sdk by [@roflmuffin](https://github.com/roflmuffin) ([ad731c1](https://github.com/mrc4tt/CounterStrikeSharp/commit/ad731c160125b4ad4e8019d8060047cc87bacf63))
* chore(ci): disable discord notifications for pre-release versions by [@Copilot](https://github.com/Copilot) ([1a6ff70](https://github.com/mrc4tt/CounterStrikeSharp/commit/1a6ff70df1f7cf6614bd87a5c33efd803a24477b))
* fix: do nothing when pressing 7 (prev) on the 1st page of a menu by [@ericek111](https://github.com/ericek111) ([edb0872](https://github.com/mrc4tt/CounterStrikeSharp/commit/edb0872c70c4e3a20e96b15e26205a70a99bfc10))
* fix: prevent VirtualFunction memory leak in native layer by [@ELDment](https://github.com/ELDment) ([ff29836](https://github.com/mrc4tt/CounterStrikeSharp/commit/ff298368c200a750c3651778dc226383549f0923))
* feat: add translations for pt-BR by [@crashzk](https://github.com/crashzk) ([832b687](https://github.com/mrc4tt/CounterStrikeSharp/commit/832b68776cc30e5a93b6cd5faeaf5d5aeef9381c))

## New Contributors
* [@Copilot](https://github.com/Copilot) made their first contribution
* [@ericek111](https://github.com/ericek111) made their first contribution
* [@crashzk](https://github.com/crashzk) made their first contribution

## What's Changed in v1.0.347
* chore: update signatures for GiveNamedItem by [@ianlucas](https://github.com/ianlucas) ([6461235](https://github.com/mrc4tt/CounterStrikeSharp/commit/6461235c2a5d2cafd1444cebcb0477e1c44ad670))
* chore(generators): regenerate game events, schema & natives into `generated/` subfolder by [@roflmuffin](https://github.com/roflmuffin) ([f32e745](https://github.com/mrc4tt/CounterStrikeSharp/commit/f32e74515b7a10beb06e1e35406ade8a80ceb6d2))
* chore(generators): re-organise generated files by [@roflmuffin](https://github.com/roflmuffin) ([0318713](https://github.com/mrc4tt/CounterStrikeSharp/commit/0318713cbeda9f0bda42811315fbafedf56c4ef4))
* chore(deps): bump libraries/metamod-source from `4399ff0` to `07c708a` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([0322548](https://github.com/mrc4tt/CounterStrikeSharp/commit/0322548ebdeb1a0e26e21cc785af7b0bd3ee77f8))
* chore(deps): bump libraries/hl2sdk-cs2 from `84a823d` to `da981a8` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([e4b1a35](https://github.com/mrc4tt/CounterStrikeSharp/commit/e4b1a35308cd85ae921205f16b6acccb3a571017))
* chore(deps): bump libraries/Protobufs from `53da9bc` to `7af53a5` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([fd8defc](https://github.com/mrc4tt/CounterStrikeSharp/commit/fd8defc1b9899d8e87433d9fb0429245465dbd46))

## What's Changed in v1.0.346
* chore: update server.json by [@roflmuffin](https://github.com/roflmuffin) ([52550e3](https://github.com/mrc4tt/CounterStrikeSharp/commit/52550e31bc142ba672ac50b5b9e76b1681a6f510))
* fix: changes for 2025-11-5 Update by [@MatthewNeko](https://github.com/MatthewNeko) ([e59e9cf](https://github.com/mrc4tt/CounterStrikeSharp/commit/e59e9cf1485f6bdf26e12bce4f59f116ac68b03a))
* feat: add localization for no permission error messages & spanish language support. by [@wiruwiru](https://github.com/wiruwiru) ([1568d07](https://github.com/mrc4tt/CounterStrikeSharp/commit/1568d077e8def7688069a91ed374b70841546b26))
* feat: allow plugins to be loaded from subdirectories by [@Ravid-A](https://github.com/Ravid-A) ([55542db](https://github.com/mrc4tt/CounterStrikeSharp/commit/55542dba7c5318dfbb37b0862256f4dcde7cf0f4))

## What's Changed in v1.0.345
* fix: update linux signature for GetCSWeaponDataFromKey by [@roflmuffin](https://github.com/roflmuffin) ([b4e83df](https://github.com/mrc4tt/CounterStrikeSharp/commit/b4e83dfb4a1a1723c08ac79ea68da4ab8a0255fd))
* feat(schema): update schema generator to use @GAMMACASE schema dumper format by [@roflmuffin](https://github.com/roflmuffin) ([4ff2732](https://github.com/mrc4tt/CounterStrikeSharp/commit/4ff2732d8a55297c18cea6181b9022f56cd8fae3))

## What's Changed in v1.0.344
* chore(schema): update schema to latest by [@roflmuffin](https://github.com/roflmuffin) ([f505405](https://github.com/mrc4tt/CounterStrikeSharp/commit/f50540583d079a6cf546ca590147905ba5eb2c83))
* fix(schema): allow for negative enum values in source schema file by [@roflmuffin](https://github.com/roflmuffin) ([97957f6](https://github.com/mrc4tt/CounterStrikeSharp/commit/97957f62208fa782f89e9629ddde1944aaadd149))
* chore: update devcontainer location by [@roflmuffin](https://github.com/roflmuffin) ([0c2f1cd](https://github.com/mrc4tt/CounterStrikeSharp/commit/0c2f1cd078c0c54a6cf1fb402082b3f38c6303d2))

## What's Changed in v1.0.343
* feat: add `BuyWithCtrl` to `AcquireMethod` enum by [@NockyCZ](https://github.com/NockyCZ) ([7be3294](https://github.com/mrc4tt/CounterStrikeSharp/commit/7be329466ad7d40a92608e7d6c4e2c6cd1a05a3c))
* fix: update ConVar flag retrieval that adapts to different Source 2 SDK versions by [@Matlord93](https://github.com/Matlord93) ([a21f0b5](https://github.com/mrc4tt/CounterStrikeSharp/commit/a21f0b5277541434fa71f595d7c0c420305e9a50))
* feat(experimental): add NuGet Dependency Resolver for Plugins by [@dxqshka](https://github.com/dxqshka) ([b4ba7d8](https://github.com/mrc4tt/CounterStrikeSharp/commit/b4ba7d8ca02bdf487ee9424f2bdb119510ab1d2c))
* feat: add FindVirtualTable method by [@SlynxCZ](https://github.com/SlynxCZ) ([0eb73eb](https://github.com/mrc4tt/CounterStrikeSharp/commit/0eb73eb3487f7c0200b14c58b34aaa39b2408e29))
* feat: use shared libgcc and libc++ by [@markus-wa](https://github.com/markus-wa) ([43c1c89](https://github.com/mrc4tt/CounterStrikeSharp/commit/43c1c8959605ccafa54f8fc155ef3e37016ed7f6))
* feat: implement `TerminateSelf(string reason)` to allow plugins to safely terminate themselves by [@ELDment](https://github.com/ELDment) ([5399666](https://github.com/mrc4tt/CounterStrikeSharp/commit/53996666f8fbc99a989af5e79dae710912439115))
* feat: add core translations & processtargetstring by [@schwarper](https://github.com/schwarper) ([a8510d1](https://github.com/mrc4tt/CounterStrikeSharp/commit/a8510d183d1edc6dd9ed97536def64a4d219c135))

## New Contributors
* [@NockyCZ](https://github.com/NockyCZ) made their first contribution
* [@Matlord93](https://github.com/Matlord93) made their first contribution
* [@dxqshka](https://github.com/dxqshka) made their first contribution

## What's Changed in v1.0.342
* fix: update Sigs & CTakeDamageResult & EmitSound_t by [@MatthewNeko](https://github.com/MatthewNeko) ([34598dd](https://github.com/mrc4tt/CounterStrikeSharp/commit/34598dd56ea2e9e18229185dc225db00a336bb5d))

## What's Changed in v1.0.341
* fix: update schema for update by [@roflmuffin](https://github.com/roflmuffin) ([56e0074](https://github.com/mrc4tt/CounterStrikeSharp/commit/56e007402b49bc2d638958e34f1c783c4156ba49))
* chore(deps): bump libraries/hl2sdk-cs2 from `bc59586` to `9310e72` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([bf75d43](https://github.com/mrc4tt/CounterStrikeSharp/commit/bf75d430392f3813c9e279267bda8d64400630fc))
* chore(deps): bump libraries/metamod-source from `3f3136d` to `4399ff0` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([7572722](https://github.com/mrc4tt/CounterStrikeSharp/commit/7572722de4b33c9683a7da981a2cf12c3e5b6374))
* fix: EmitSoundFilter Crash by [@MatthewNeko](https://github.com/MatthewNeko) ([638d744](https://github.com/mrc4tt/CounterStrikeSharp/commit/638d74470e27753da19d9e643fae833db4e89da1))
* fix(update): update signatures and offsets for 1.41.1.3 Update by [@MatthewNeko](https://github.com/MatthewNeko) ([37951f2](https://github.com/mrc4tt/CounterStrikeSharp/commit/37951f287554832e334d258dd30cdf40dc285963))
* feat: improve getplayers & RemoveItemByDesignerName by [@schwarper](https://github.com/schwarper) ([7b9df90](https://github.com/mrc4tt/CounterStrikeSharp/commit/7b9df9097cb50a1be928c0955ef764f9279adae9))
* feat: Allow custom CS# directory for flexible server deployment (aka. `css_basepath`) by [@ELDment](https://github.com/ELDment) ([31cedca](https://github.com/mrc4tt/CounterStrikeSharp/commit/31cedca2b71052a977b70eb90750966d96751961))

## New Contributors
* [@MatthewNeko](https://github.com/MatthewNeko) made their first contribution

## What's Changed in v1.0.340
* fix: update for CS2 09-17-25 (patch 20022951) by [@oylsister](https://github.com/oylsister) ([2c80971](https://github.com/mrc4tt/CounterStrikeSharp/commit/2c809713937675cef245b79d9ad39674b4d37fd8))
* fix: Invalid string pointers passed by `SetResult` due to C++ memory lifecycle by [@ELDment](https://github.com/ELDment) ([44922da](https://github.com/mrc4tt/CounterStrikeSharp/commit/44922da680a5c167d5745267f849d37de35ca4b1))
* feat: Implement bypass hook for Invoke method by [@ELDment](https://github.com/ELDment) ([1ca8ff2](https://github.com/mrc4tt/CounterStrikeSharp/commit/1ca8ff217289ac09eec195828af5294ebebcca0b))

## New Contributors
* [@oylsister](https://github.com/oylsister) made their first contribution
* [@ELDment](https://github.com/ELDment) made their first contribution

## What's Changed in v1.0.339
* Fixed offset values of Respawn and Slay for Windows by [@zakriamansoor47](https://github.com/zakriamansoor47) ([54f8d5e](https://github.com/mrc4tt/CounterStrikeSharp/commit/54f8d5ef95dd4aa0ccf118ff734fdf5adf6b4d32))

## New Contributors
* [@zakriamansoor47](https://github.com/zakriamansoor47) made their first contribution

## What's Changed in v1.0.338
* Update gamedata.json by [@xLeviNx](https://github.com/xLeviNx) ([72d66cb](https://github.com/mrc4tt/CounterStrikeSharp/commit/72d66cb5d52ccaa87881a40663fb7891007398e0))

## What's Changed in v1.0.337
* feat(schema): add new schema classes for build 19644975 by [@roflmuffin](https://github.com/roflmuffin) ([fc7301a](https://github.com/mrc4tt/CounterStrikeSharp/commit/fc7301a8d374ea8888f01703e43fd2d5a8bad488))
* feat(schema): update schema classes for build 19644975 by [@roflmuffin](https://github.com/roflmuffin) ([ef4b8f9](https://github.com/mrc4tt/CounterStrikeSharp/commit/ef4b8f9442eee6ddeadcb0fa8775c2eba7108e90))
* fix: update `FindPickerEntity` implementation (thanks @KillStr3aK) by [@roflmuffin](https://github.com/roflmuffin) ([245f55d](https://github.com/mrc4tt/CounterStrikeSharp/commit/245f55daf3a474bf95d0e871aa8c4117394593a3))
* fix(gamedata): update `CBasePlayerController_SetPawn` signature by [@roflmuffin](https://github.com/roflmuffin) ([936b88d](https://github.com/mrc4tt/CounterStrikeSharp/commit/936b88d57cc8444f22ed2e17e2a1f83e86db37ad))

## What's Changed in v1.0.336
* fix: re-add GetHitGroup with GameData backed offset by [@roflmuffin](https://github.com/roflmuffin) ([624ca0f](https://github.com/mrc4tt/CounterStrikeSharp/commit/624ca0f0de35da5fd7f09a7498860a2f697ff59c))

## What's Changed in v1.0.335
* fix: obsolete `GetHitGroup()` and point to `HitGroupId` schema property by [@roflmuffin](https://github.com/roflmuffin) ([51b6b45](https://github.com/mrc4tt/CounterStrikeSharp/commit/51b6b45390f9562a3f0d8bdc34af474b28a0e8b1))
* chore(deps): update hl2sdk by [@roflmuffin](https://github.com/roflmuffin) ([d5fad8d](https://github.com/mrc4tt/CounterStrikeSharp/commit/d5fad8d80105f8f521a24d63d1ed1d16cbb4dd7e))
* chore(gamedata): update offsets & signatures by [@roflmuffin](https://github.com/roflmuffin) ([bf1ce2e](https://github.com/mrc4tt/CounterStrikeSharp/commit/bf1ce2e8a34b0d89b21cfc5180ca9feec6fd64c2))
* fix: revert MaxPlayers caching by [@roflmuffin](https://github.com/roflmuffin) ([0761d26](https://github.com/mrc4tt/CounterStrikeSharp/commit/0761d267ba27d3a0c522a030cd512119b3d10ed8))

## What's Changed in v1.0.334
* fix: update hl2sdk for patch 19602992 (Aug 14 2025) by [@switz](https://github.com/switz) ([f7c69a6](https://github.com/mrc4tt/CounterStrikeSharp/commit/f7c69a60bea983be132d27cedafd904679b6415c))

## What's Changed in v1.0.333
* perf: cache `Server.MaxPlayers` to improve performance of `Utilities.GetPlayers()` by [@roflmuffin](https://github.com/roflmuffin) ([1f9c7a0](https://github.com/mrc4tt/CounterStrikeSharp/commit/1f9c7a090bf39b3bcf54a34a62962de1f4cf501b))
* feat: add `OnPlayerChat` listener by [@roflmuffin](https://github.com/roflmuffin) ([2cf2d45](https://github.com/mrc4tt/CounterStrikeSharp/commit/2cf2d45e8e2f86f6a51c1e7e6c118d9333efea58))
* chore: apply alliedmodders hl2sdk again by [@roflmuffin](https://github.com/roflmuffin) ([fa383cd](https://github.com/mrc4tt/CounterStrikeSharp/commit/fa383cda68e91ff618d2f6e2c67a17b9d25a1a11))

## What's Changed in v1.0.332
* fix: re-enable `EmitSoundFilter` by [@samyycX](https://github.com/samyycX) ([dc503e7](https://github.com/mrc4tt/CounterStrikeSharp/commit/dc503e7f57a6d0320f211f00309519555a0cdd29))
* fix: update GetHitGroup offset by [@wiruwiru](https://github.com/wiruwiru) ([fedfe75](https://github.com/mrc4tt/CounterStrikeSharp/commit/fedfe756012a2db8c0d4d1fd2161a05ced064924))
* fix: crash caused by `AddEntityIOEvent` by [@samyycX](https://github.com/samyycX) ([3508fdf](https://github.com/mrc4tt/CounterStrikeSharp/commit/3508fdfd8c46231a2ff523c8561f7a909cca8db8))

## New Contributors
* [@wiruwiru](https://github.com/wiruwiru) made their first contribution

## What's Changed in v1.0.331
* fix: revert chat command hooking back to detour of Host_Say by [@roflmuffin](https://github.com/roflmuffin) ([356152a](https://github.com/mrc4tt/CounterStrikeSharp/commit/356152a567a756da47e6584d05fca331feb849aa))

## What's Changed in v1.0.330
* fix: `CheckTransmit` hook not firing by [@samyycX](https://github.com/samyycX) ([529a0cb](https://github.com/mrc4tt/CounterStrikeSharp/commit/529a0cbf5b1c67396469c85f6965bdc5b2891507))

## What's Changed in v1.0.329
* fix: Update CS# for Patch 19388062 by [@roflmuffin](https://github.com/roflmuffin) ([1f30e56](https://github.com/mrc4tt/CounterStrikeSharp/commit/1f30e5619ff7f89f0980745169f8223c841b30c8))
* chore: schema update for patch 19388062 by [@roflmuffin](https://github.com/roflmuffin) ([af3bb52](https://github.com/mrc4tt/CounterStrikeSharp/commit/af3bb528d700a9e031c01c2509cb3cd1cb15fa85))
* chore: update Gamedata for Patch 19388062 by [@K4ryuu](https://github.com/K4ryuu) ([b7abd1d](https://github.com/mrc4tt/CounterStrikeSharp/commit/b7abd1d59e34614f3ed822c5b3ec10c5dd8a70ef))
* feat: add `OnPlayerButtonsChanged` listener by [@roflmuffin](https://github.com/roflmuffin) ([dd50221](https://github.com/mrc4tt/CounterStrikeSharp/commit/dd502213214247c91bdcf35c5046636a7c31ec9c))
* feat: add Vector3 and QAngle explicit casts to System.Numerics.Vector3 by [@roflmuffin](https://github.com/roflmuffin) ([9491732](https://github.com/mrc4tt/CounterStrikeSharp/commit/9491732a38f6d79474cdf92a7f94af8536afb1c4))
* feat: add `OnServerPreEntityThink` and `OnServerPostEntityThink` listeners by [@roflmuffin](https://github.com/roflmuffin) ([6c9321e](https://github.com/mrc4tt/CounterStrikeSharp/commit/6c9321e3e7288227af4a98cd6de8e3c99f4c71d7))

## New Contributors
* [@K4ryuu](https://github.com/K4ryuu) made their first contribution

## What's Changed in v1.0.328
* feat: add `css_dump_leaks` command which outputs vector/angle count by [@roflmuffin](https://github.com/roflmuffin) ([ad8116d](https://github.com/mrc4tt/CounterStrikeSharp/commit/ad8116d4d2c2cd05f3045eb33a06ba4c3d08e49f))
* test: add integration tests xunit plugin/runner by [@roflmuffin](https://github.com/roflmuffin) ([26a8f64](https://github.com/mrc4tt/CounterStrikeSharp/commit/26a8f641c854dae723e8251549bab424620aed43))
* chore(build): prevent unnecessary test builds by [@roflmuffin](https://github.com/roflmuffin) ([f08b5e8](https://github.com/mrc4tt/CounterStrikeSharp/commit/f08b5e84397ff84e8e645ce85bf7fd142659976c))

## What's Changed in v1.0.327
* fix: update core.example.json by [@roflmuffin](https://github.com/roflmuffin) ([a8eff60](https://github.com/mrc4tt/CounterStrikeSharp/commit/a8eff60d0ba5c0102028dfd357206a5061bcc124))

## What's Changed in v1.0.326
* fix: remove requirement for https for game config updates by [@roflmuffin](https://github.com/roflmuffin) ([ffb274d](https://github.com/mrc4tt/CounterStrikeSharp/commit/ffb274d636ea5ec6ff389644853005e46f42a756))
* Support operating `bytes` type protobuf field by [@samyycX](https://github.com/samyycX) ([b5303d1](https://github.com/mrc4tt/CounterStrikeSharp/commit/b5303d15ab31beb6ea1299f9c7fd0e8cf4b5ca15))
* fix: prefix dump_schema command to enable compat with Source2 Schema Dumper by GAMMACASE by [@roflmuffin](https://github.com/roflmuffin) ([1a521ec](https://github.com/mrc4tt/CounterStrikeSharp/commit/1a521ec3bb10178d86d22fff6d4389cb4d8431ba))

## What's Changed in v1.0.325
* fix: revert internal stack trace for performance by [@roflmuffin](https://github.com/roflmuffin) ([260015d](https://github.com/mrc4tt/CounterStrikeSharp/commit/260015d765f7feea8eb75773cc307dfe21c3a084))

## What's Changed in v1.0.324
* feat: Add Automatic Gamedata Updates by [@roflmuffin](https://github.com/roflmuffin) ([8ab61b0](https://github.com/mrc4tt/CounterStrikeSharp/commit/8ab61b00e8d6e1321b11a0a1c132728ae227c611))
* chore(dev): add node to devcontainer by [@roflmuffin](https://github.com/roflmuffin) ([c746c4e](https://github.com/mrc4tt/CounterStrikeSharp/commit/c746c4e2e789e1f8e7fff255630d53549557b2ac))
* chore(dev): create release script by [@roflmuffin](https://github.com/roflmuffin) ([32d3e18](https://github.com/mrc4tt/CounterStrikeSharp/commit/32d3e1865792c57510ce69e502bffffc8bc9cdd9))

## What's Changed in v1.0.323
* feat: update schema for game update 1.40.8.5 (03.07.2025) by [@roflmuffin](https://github.com/roflmuffin) ([22809e3](https://github.com/mrc4tt/CounterStrikeSharp/commit/22809e3ec6aebacfa707f79ac39a2d740f92d23b))
* chore(dev): add build & sync commands for .NET API by [@roflmuffin](https://github.com/roflmuffin) ([87d1973](https://github.com/mrc4tt/CounterStrikeSharp/commit/87d197309be882fd55293f2c1933226d60ec8eff))
* chore(dev): add build & sync commands to vscode tasks by [@roflmuffin](https://github.com/roflmuffin) ([e6bfb79](https://github.com/mrc4tt/CounterStrikeSharp/commit/e6bfb7939d13769f0854e2443ae1c027a802b001))
* chore(deps): bump libraries/metamod-source from `6091f15` to `b17dc63` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([0ae9227](https://github.com/mrc4tt/CounterStrikeSharp/commit/0ae9227d730dfaaf05181407fb44e2ef7bb0f229))

## What's Changed in v1.0.322
* Implement CVariant functions by [@zonical](https://github.com/zonical) ([124ffac](https://github.com/mrc4tt/CounterStrikeSharp/commit/124ffac7a959b1d769a7b9ab570a6706f7406d3e))

## What's Changed in v1.0.321
* Continued: Fixes for game update 1.40.8.5 (03.07.2025) by [@ianlucas](https://github.com/ianlucas) ([018bcba](https://github.com/mrc4tt/CounterStrikeSharp/commit/018bcba6556001c26ea0bdaf8b048008bf540597))

## What's Changed in v1.0.320
* Fixes for game update 1.40.8.5 (03.07.2025) by [@AspectUnk](https://github.com/AspectUnk) ([bebeedf](https://github.com/mrc4tt/CounterStrikeSharp/commit/bebeedf27221e8ecffbab420272058746cc2fedd))

## New Contributors
* [@AspectUnk](https://github.com/AspectUnk) made their first contribution

## What's Changed in v1.0.319
* Improve FunctionReference trace logging with real user stack origin by [@SlynxCZ](https://github.com/SlynxCZ) ([6f66316](https://github.com/mrc4tt/CounterStrikeSharp/commit/6f663164ee887bd1fd67c3bb3aef62314ada99e2))

## New Contributors
* [@SlynxCZ](https://github.com/SlynxCZ) made their first contribution

## What's Changed in v1.0.318
* fix(gameevents): merge and sort game event properties if duplicate events by [@roflmuffin](https://github.com/roflmuffin) ([073728b](https://github.com/mrc4tt/CounterStrikeSharp/commit/073728b4ceb408e797ad0003f54ed6e232c41793))
* chore: cleanup cpp & add clang format linting by [@roflmuffin](https://github.com/roflmuffin) ([6511a00](https://github.com/mrc4tt/CounterStrikeSharp/commit/6511a0098a5fa40f523411d149cca62bdfc4d132))
* chore(build): duplicate include path: ${SOURCESDK}/public/entity2 by [@jonathan-up](https://github.com/jonathan-up) ([f50fb78](https://github.com/mrc4tt/CounterStrikeSharp/commit/f50fb783bb76a4984e263736ec2cc5d59b5b1bae))

## New Contributors
* [@jonathan-up](https://github.com/jonathan-up) made their first contribution

## What's Changed in v1.0.317
* chore(gameevents): update game events (bullet_damage changes) by [@roflmuffin](https://github.com/roflmuffin) ([4be0634](https://github.com/mrc4tt/CounterStrikeSharp/commit/4be063462547c9894169e6c816ff34f105513fbe))
* chore(schema): update (mainly removal of danger zone classes) by [@roflmuffin](https://github.com/roflmuffin) ([7025b62](https://github.com/mrc4tt/CounterStrikeSharp/commit/7025b626156cf14a664c40ef9c6901c8db7217a6))
* chore(deps): upgrade metamod & hl2sdk by [@roflmuffin](https://github.com/roflmuffin) ([462ca52](https://github.com/mrc4tt/CounterStrikeSharp/commit/462ca52229d859b593f02e3001d2c819877352af))
* chore(deps): bump libraries/Protobufs from `3d85413` to `53da9bc` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([d7e23e8](https://github.com/mrc4tt/CounterStrikeSharp/commit/d7e23e8282e8247e99305db9bfcc45c4ff4e9012))
* feat: add Scoreboard and Inspect buttons to `PlayerButtons` by [@roflmuffin](https://github.com/roflmuffin) ([3ddfa71](https://github.com/mrc4tt/CounterStrikeSharp/commit/3ddfa71e3f5d785510a7e3f85ac76155a29d3479))
* Fix potential event natives crashes by [@ipsvn](https://github.com/ipsvn) ([688b226](https://github.com/mrc4tt/CounterStrikeSharp/commit/688b226bcf41aca7b622b7db5f0168a70e3296ac))

## What's Changed in v1.0.316
* fix(gamedata): update `CCSPlayer_WeaponServices_CanUse` signature by [@roflmuffin](https://github.com/roflmuffin) ([68e6ffa](https://github.com/mrc4tt/CounterStrikeSharp/commit/68e6ffaebe6497814d757b276a6d0371d731e61d))
* fix: commit links in changelog finally by [@roflmuffin](https://github.com/roflmuffin) ([2f8f370](https://github.com/mrc4tt/CounterStrikeSharp/commit/2f8f370cd3dd162dff745671a159f361e1ce487b))

## What's Changed in v1.0.315
* Update CCSPlayer_ItemServices_CanAcquire signature by [@schwarper](https://github.com/schwarper) ([0ce4a29](https://github.com/mrc4tt/CounterStrikeSharp/commit/0ce4a2903cd661c0e5702bf6db38abfc6cb340e3))
* docs: add automatic build and deploy guide by [@uFloppyDisk](https://github.com/uFloppyDisk) ([33b46eb](https://github.com/mrc4tt/CounterStrikeSharp/commit/33b46eb2147224825ff2411b6973e41780f58e36))
* fix: move EventPlayerChat to dedicated file and exclude from generator by [@roflmuffin](https://github.com/roflmuffin) ([a27ba3b](https://github.com/mrc4tt/CounterStrikeSharp/commit/a27ba3b0058b08b5aa9ddea12d36adc9d31374d3))
* chore(changelog): cleanup whitespace once and for all by [@roflmuffin](https://github.com/roflmuffin) ([57286c9](https://github.com/mrc4tt/CounterStrikeSharp/commit/57286c9990db1033c3baa3c351d40d1f534b07e5))
* chore: fix commit links in release changelog by [@roflmuffin](https://github.com/roflmuffin) ([ae808c0](https://github.com/mrc4tt/CounterStrikeSharp/commit/ae808c05c8b1ce0287c33b0daf754c54692b5ba8))

## New Contributors
* [@uFloppyDisk](https://github.com/uFloppyDisk) made their first contribution

## What's Changed in v1.0.314
* fix: manually revert EventPlayerChat to old value by [@roflmuffin](https://github.com/roflmuffin) ([2398ba0](https://github.com/mrc4tt/CounterStrikeSharp/commit/2398ba0a5deb0780cc2fb9d94849c8e427034967))
* ci: hide release commits in changelog by [@roflmuffin](https://github.com/roflmuffin) ([e45c204](https://github.com/mrc4tt/CounterStrikeSharp/commit/e45c20481d07a236dd8b6c79f22c42edfd1f7b5c))
* ci: include full changelog link in discord message by [@roflmuffin](https://github.com/roflmuffin) ([fe321ee](https://github.com/mrc4tt/CounterStrikeSharp/commit/fe321ee93de7984d3808e9df33b045aefa43ad60))
* chore: remove footer from cliff changelog by [@roflmuffin](https://github.com/roflmuffin) ([be19103](https://github.com/mrc4tt/CounterStrikeSharp/commit/be191035563df9786770f8c61c05527db1c9eda4))
* chore: fix newlines in changelog by [@roflmuffin](https://github.com/roflmuffin) ([64cb26b](https://github.com/mrc4tt/CounterStrikeSharp/commit/64cb26b86d1818841af91164f44a2c62c5667969))

## What's Changed in v1.0.313
* ci: fix cliff generation by [@roflmuffin](https://github.com/roflmuffin) ([637224d](https://github.com/mrc4tt/CounterStrikeSharp/commit/637224dc55a32e55163df64f809f9a64462e05e3))
* ci: add changelog to release & webhook by [@roflmuffin](https://github.com/roflmuffin) ([3aca7c3](https://github.com/mrc4tt/CounterStrikeSharp/commit/3aca7c37f1f1a1f3bb7c630d373751ddab3cb5a2))
* chore(changelog): update cliff.toml by [@roflmuffin](https://github.com/roflmuffin) ([5daf947](https://github.com/mrc4tt/CounterStrikeSharp/commit/5daf94791f2c468f1ff5b08c48d0f4cdd00003cc))
* feat(config): add toml loading support by [@roflmuffin](https://github.com/roflmuffin) ([c50213c](https://github.com/mrc4tt/CounterStrikeSharp/commit/c50213c4425992ab13c3555b32428d0a58694516))
* chore: add links to contributors github page by [@roflmuffin](https://github.com/roflmuffin) ([c02d31c](https://github.com/mrc4tt/CounterStrikeSharp/commit/c02d31cb2ee1dab4b662ba305ee0eab3c625561c))
* chore: update changelog to use semantic tags by [@roflmuffin](https://github.com/roflmuffin) ([98cbca4](https://github.com/mrc4tt/CounterStrikeSharp/commit/98cbca44d4202d05bbf3fd1f8ec7f38255bacf4a))
* fix(gameevents): promote `core.gameevents` to have higher priority by [@roflmuffin](https://github.com/roflmuffin) ([4cf88fc](https://github.com/mrc4tt/CounterStrikeSharp/commit/4cf88fc03e0dea699cef1a2f51ec9d7088769523))
* chrore: Implement SemVer instead of build numbers by [@roflmuffin](https://github.com/roflmuffin) ([f1dff6d](https://github.com/mrc4tt/CounterStrikeSharp/commit/f1dff6d4d3f2b0dbf64615560e848b697d3a8904))

## What's Changed in v1.0.312
* fix(schema): inherited schema classes with clashing properties by [@roflmuffin](https://github.com/roflmuffin) ([414a59a](https://github.com/mrc4tt/CounterStrikeSharp/commit/414a59a36de25735088a167158c3f0891baad575))

## What's Changed in v1.0.311
* fix(concommand): don't remove reference flags when running convar/concmd unlocker by [@roflmuffin](https://github.com/roflmuffin) ([f1c1080](https://github.com/mrc4tt/CounterStrikeSharp/commit/f1c108087b6b176b0c08c50644575ba250b6455c))
* add CHANGELOG.md by [@roflmuffin](https://github.com/roflmuffin) ([47ddf42](https://github.com/mrc4tt/CounterStrikeSharp/commit/47ddf42c115ca1ea8db165c0c4ab160e39abbc9f))

## What's Changed in v1.0.310
* Fix `EmitSoundFilter` signature for linux by [@samyycX](https://github.com/samyycX) ([ded133f](https://github.com/mrc4tt/CounterStrikeSharp/commit/ded133f1db95303c7f07118688fb5ee40e95206a))

## What's Changed in v1.0.309
* feat: Implement `EmitSoundFilter` by [@samyycX](https://github.com/samyycX) ([bbc621a](https://github.com/mrc4tt/CounterStrikeSharp/commit/bbc621acdc36cabf0f9b1d5ba1262129071ef536))

## What's Changed in v1.0.308
* fix: change terrorist chat colour to orange to be more in line with the game by [@roflmuffin](https://github.com/roflmuffin) ([f7784c2](https://github.com/mrc4tt/CounterStrikeSharp/commit/f7784c26c67980830ed56d89a683661e9143affc))

## What's Changed in v1.0.307
* feat: add `ListenerHandlerAttribute<T>` by [@qstage](https://github.com/qstage) ([2da5448](https://github.com/mrc4tt/CounterStrikeSharp/commit/2da5448c8ea43eafc93be701c668b7ac332c477c))
* chore: update protobuf by [@roflmuffin](https://github.com/roflmuffin) ([e406b78](https://github.com/mrc4tt/CounterStrikeSharp/commit/e406b78044e5ebd727f3277918ee84431b1c1406))
* Update publish-docs.yml by [@roflmuffin](https://github.com/roflmuffin) ([3839831](https://github.com/mrc4tt/CounterStrikeSharp/commit/3839831ea9076f0c5624c161096a27ed3189f26a))

## What's Changed in v1.0.306
* feat: Expose Metamod `MetaFactory` to NativeAPI by [@samyycX](https://github.com/samyycX) ([54ad6c0](https://github.com/mrc4tt/CounterStrikeSharp/commit/54ad6c0b790e2725624bbf6705479fb3e22a9c31))
* chore: fix deprecated CI steps by [@roflmuffin](https://github.com/roflmuffin) ([7c2cc8a](https://github.com/mrc4tt/CounterStrikeSharp/commit/7c2cc8a7f6785fd34e70e34f45ee9279e88385a7))

## What's Changed in v1.0.305
* fix: errors when reloading auto generated config by [@qstage](https://github.com/qstage) ([e99d27c](https://github.com/mrc4tt/CounterStrikeSharp/commit/e99d27ca30e80e8693d179570ccbee41b2af19f4))
* chore(deps): bump libraries/Protobufs from `b46090a` to `157162d` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([44d3c51](https://github.com/mrc4tt/CounterStrikeSharp/commit/44d3c51bc70ac343d064add47e1eae0cb6b08c03))

## What's Changed in v1.0.304
* feat: add ReplicateConVar by [@21Joakim](https://github.com/21Joakim) ([f72e6d5](https://github.com/mrc4tt/CounterStrikeSharp/commit/f72e6d5daf7c9f9efb5ccda2cf0e842bcb5d35a9))

## New Contributors
* [@21Joakim](https://github.com/21Joakim) made their first contribution

## What's Changed in v1.0.303
* Remove the characters limit for CenterHtmlMenu by [@samyycX](https://github.com/samyycX) ([c8bccb0](https://github.com/mrc4tt/CounterStrikeSharp/commit/c8bccb07e0e4080131b03ce110941ac255b60284))

## New Contributors
* [@samyycX](https://github.com/samyycX) made their first contribution

## What's Changed in v1.0.302
* fix: `ArgumentOutOfRangeException` when calling `GetArgTargetResult` by [@qstage](https://github.com/qstage) ([2c06407](https://github.com/mrc4tt/CounterStrikeSharp/commit/2c0640700aa464283bcbd958203cc3045731a01d))

## New Contributors
* [@qstage](https://github.com/qstage) made their first contribution

## What's Changed in v1.0.301
* feat: handle quotes for `FakeConVar<string>` by [@ianlucas](https://github.com/ianlucas) ([0f71e1a](https://github.com/mrc4tt/CounterStrikeSharp/commit/0f71e1aebec79c877b8702309518638eb9085555))

## What's Changed in v1.0.300
* chore(deps): bump libraries/hl2sdk-cs2 from `a658a0f` to `a26ca82` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([ac38ec2](https://github.com/mrc4tt/CounterStrikeSharp/commit/ac38ec249b17ac0c836db373436ba24ed9cf5dc0))

## What's Changed in v1.0.299
* Revert "Make NetworkedVector support Vector and QAngle " by [@roflmuffin](https://github.com/roflmuffin) ([cff24f4](https://github.com/mrc4tt/CounterStrikeSharp/commit/cff24f4321c46aa2bf46a2cb7351d45c9a836407))

## What's Changed in v1.0.298
* fix: NetworkedVector throwing error by [@roflmuffin](https://github.com/roflmuffin) ([f05cc5e](https://github.com/mrc4tt/CounterStrikeSharp/commit/f05cc5e043ce7c1b8e288150b6cfff9c8d74ddc3))

## What's Changed in v1.0.297
* Make NetworkedVector support Vector and QAngle by [@Yarukon](https://github.com/Yarukon) ([bd1105d](https://github.com/mrc4tt/CounterStrikeSharp/commit/bd1105d752cd9cdaed73e78ddc6681be67910a31))

## What's Changed in v1.0.296
* Fix RemoveMapChangeTimers by [@roflmuffin](https://github.com/roflmuffin) ([9b4ee72](https://github.com/mrc4tt/CounterStrikeSharp/commit/9b4ee727c7cc3d3f29114296826971c55d98f7b1))
* chore: use ninja in linux build by [@roflmuffin](https://github.com/roflmuffin) ([38d248d](https://github.com/mrc4tt/CounterStrikeSharp/commit/38d248defe4d2919014d70317b6627b5b74c8a43))

## What's Changed in v1.0.295
* Update Schema to Latest by [@roflmuffin](https://github.com/roflmuffin) ([6b43069](https://github.com/mrc4tt/CounterStrikeSharp/commit/6b4306948ba3b378bc89546eb9441d95dea00fa9))
* Update getting-started.md by [@roflmuffin](https://github.com/roflmuffin) ([3fee00e](https://github.com/mrc4tt/CounterStrikeSharp/commit/3fee00e8c483d995331e7be341d0b4d769ff151e))
* chore: upgrade to cxx20 by [@roflmuffin](https://github.com/roflmuffin) ([d22af14](https://github.com/mrc4tt/CounterStrikeSharp/commit/d22af142cbde5e66dd2a586b2221eefe849e1025))
* chore(deps): bump libraries/hl2sdk-cs2 from `14e77af` to `a658a0f` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([c1176a3](https://github.com/mrc4tt/CounterStrikeSharp/commit/c1176a3192a981e1ce71d8171792bf887c226528))
* chore(deps): bump libraries/Protobufs from `76e070d` to `b46090a` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([3c321be](https://github.com/mrc4tt/CounterStrikeSharp/commit/3c321be5a09b3848fd026315abc4eb1b4e816ee4))

## What's Changed in v1.0.294
* chore: back to using hl2sdk by [@roflmuffin](https://github.com/roflmuffin) ([466da1b](https://github.com/mrc4tt/CounterStrikeSharp/commit/466da1b193d45d2f01d6fc3a69230b529b6583eb))

## What's Changed in v1.0.293
* fix: temporary patch hl2sdk entity listeners by [@roflmuffin](https://github.com/roflmuffin) ([ba860a9](https://github.com/mrc4tt/CounterStrikeSharp/commit/ba860a92d2cb36db7c4664ee63dacab7c4435ec7))

## What's Changed in v1.0.292
* Fix `GiveNamedItem` and `CanAcquire` signatures by [@ianlucas](https://github.com/ianlucas) ([461fc0e](https://github.com/mrc4tt/CounterStrikeSharp/commit/461fc0ea6797eb6f80eb90f6bc24f12265cc1eeb))

## What's Changed in v1.0.291
* fix: revert base entity teleport changes, add warning to player controller by [@roflmuffin](https://github.com/roflmuffin) ([6349c11](https://github.com/mrc4tt/CounterStrikeSharp/commit/6349c11d07af8ba95d280e4a0f994ccb46053ef5))
* Shuffle player documentation, add to game event documentation by [@zonical](https://github.com/zonical) ([b2046b2](https://github.com/mrc4tt/CounterStrikeSharp/commit/b2046b21c4412c84c85ffd933119871888fe22cb))
* Update publish-docs.yml by [@roflmuffin](https://github.com/roflmuffin) ([3c6be48](https://github.com/mrc4tt/CounterStrikeSharp/commit/3c6be481c57464b7a5adfa901065f1695c8c3c85))
* Allow manual publish-docs.yml by [@roflmuffin](https://github.com/roflmuffin) ([0a6fe09](https://github.com/mrc4tt/CounterStrikeSharp/commit/0a6fe0946db2d62f3d01f2abd275300fe78f37d8))

## What's Changed in v1.0.290
* Added hitgroup to CTakeDamageInfo by [@schwarper](https://github.com/schwarper) ([7929751](https://github.com/mrc4tt/CounterStrikeSharp/commit/79297511e386e32042fe0bb2d6e95aad37ef1389))

## What's Changed in v1.0.289
* CBaseEntity player teleport adjustment update by [@schwarper](https://github.com/schwarper) ([c6d3988](https://github.com/mrc4tt/CounterStrikeSharp/commit/c6d39889026c995bfe131434b6a3891a4019388c))

## What's Changed in v1.0.288
* Added PluginConfigExtensions by [@schwarper](https://github.com/schwarper) ([8a063f4](https://github.com/mrc4tt/CounterStrikeSharp/commit/8a063f4fb63a839a6a515c92d22df59947dafee0))

## What's Changed in v1.0.287
* System.ArgumentException: Player with slot X not found by [@oqyh](https://github.com/oqyh) ([6cf124b](https://github.com/mrc4tt/CounterStrikeSharp/commit/6cf124bfb6708c9decf653eae356718c2954b91e))

## New Contributors
* [@oqyh](https://github.com/oqyh) made their first contribution

## What's Changed in v1.0.286
* Added TargetType.PlayerAim by [@schwarper](https://github.com/schwarper) ([1f904a5](https://github.com/mrc4tt/CounterStrikeSharp/commit/1f904a52a7a41558128cd360e82c89562848c066))

## What's Changed in v1.0.285
* Implemented entity transmit feature by [@KillStr3aK](https://github.com/KillStr3aK) ([32c99b2](https://github.com/mrc4tt/CounterStrikeSharp/commit/32c99b2e4983eb68aa0cb80384aa41f38c8009f3))

## What's Changed in v1.0.284
* fix: only close the menu if it has exit button by [@KillStr3aK](https://github.com/KillStr3aK) ([5c9d38b](https://github.com/mrc4tt/CounterStrikeSharp/commit/5c9d38b2b006e7edf544bb8f185acb4bd5fb6722))

## What's Changed in v1.0.283
* fix: gamedata update by [@KillStr3aK](https://github.com/KillStr3aK) ([b54f5c3](https://github.com/mrc4tt/CounterStrikeSharp/commit/b54f5c3dee56779e2b62410935b2b84f9c2e5173))

## What's Changed in v1.0.282
* CCSPlayer_ItemServices_CanAcquire and GetCSWeaponDataFromKey signatures update by [@schwarper](https://github.com/schwarper) ([761380d](https://github.com/mrc4tt/CounterStrikeSharp/commit/761380dff600860ca702d74a98be6edef1fa9e3a))

## What's Changed in v1.0.281
* Add GetGameframeTime to NativeAPI by [@Interesting-exe](https://github.com/Interesting-exe) ([71ae253](https://github.com/mrc4tt/CounterStrikeSharp/commit/71ae253e5ef3ff42a0b85b4eb7d7da9fa2278f72))

## New Contributors
* [@Interesting-exe](https://github.com/Interesting-exe) made their first contribution

## What's Changed in v1.0.280
* Add GetCSWeaponDataFromKey and CCSPlayer_ItemServices_CanAcquire by [@schwarper](https://github.com/schwarper) ([c2f212d](https://github.com/mrc4tt/CounterStrikeSharp/commit/c2f212df518c7d12c7d916be95d02e0c7af8c580))

## New Contributors
* [@schwarper](https://github.com/schwarper) made their first contribution

## What's Changed in v1.0.279
* fix: `InvalidOperationException` when removing command in its callback by [@ianlucas](https://github.com/ianlucas) ([ad7f7bd](https://github.com/mrc4tt/CounterStrikeSharp/commit/ad7f7bd365d7080060acc94539830a9066cc4633))

## What's Changed in v1.0.278
* fix: remove command to use command manager by [@ianlucas](https://github.com/ianlucas) ([a0fcb78](https://github.com/mrc4tt/CounterStrikeSharp/commit/a0fcb7817ee1fe00183d54cc0c6e01062d7c95fb))
* New `NetworkDisconnectionReason` values by [@KillStr3aK](https://github.com/KillStr3aK) ([cdb7a6e](https://github.com/mrc4tt/CounterStrikeSharp/commit/cdb7a6ed17654937b3976268ba1fcc374376f610))
* chore(deps): bump libraries/hl2sdk-cs2 from `9be8cba` to `fc4b98f` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([38e2953](https://github.com/mrc4tt/CounterStrikeSharp/commit/38e29531c396631cd1d9ff97faed55673200c233))
* chore(deps): bump libraries/Protobufs from `3ea793c` to `76e070d` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([5f95969](https://github.com/mrc4tt/CounterStrikeSharp/commit/5f9596998059fb9baec1d193be2af8f048a641e1))

## What's Changed in v1.0.276
* chore(deps): bump libraries/Protobufs from `686a062` to `3ea793c` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([42dd270](https://github.com/mrc4tt/CounterStrikeSharp/commit/42dd270b7852c7d866a8bdf835524fc0bd27a787))

## What's Changed in v1.0.275
* chore(deps): bump libraries/hl2sdk-cs2 from `1f1d158` to `9be8cba` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([b807c3e](https://github.com/mrc4tt/CounterStrikeSharp/commit/b807c3eda80330eadcbd2e018fa1a3714687f1c2))

## What's Changed in v1.0.274
* Update dependabot.yaml by [@roflmuffin](https://github.com/roflmuffin) ([3ede4c3](https://github.com/mrc4tt/CounterStrikeSharp/commit/3ede4c366cde8d8f46f36cadf9a30113b763a0d1))
* fix CreateEvent leak by [@number201724](https://github.com/number201724) ([49cc91e](https://github.com/mrc4tt/CounterStrikeSharp/commit/49cc91e373b5b7cfc40d15ec34e1ed1a3a94e352))

## New Contributors
* [@number201724](https://github.com/number201724) made their first contribution

## What's Changed in v1.0.273
* fix: CCSPlayerPawnBase_PostThink signature by [@stefanx111](https://github.com/stefanx111) ([8a795de](https://github.com/mrc4tt/CounterStrikeSharp/commit/8a795de9fa7631e0f887378b0b75a88b3b6beadb))

## What's Changed in v1.0.272
* chore(deps): bump libraries/hl2sdk-cs2 from `3c7b355` to `1f1d158` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([e36d2e0](https://github.com/mrc4tt/CounterStrikeSharp/commit/e36d2e07e43c581ce19edc0ff4604e51efd37030))

## What's Changed in v1.0.271
* Fix crash after map change by [@Pisex](https://github.com/Pisex) ([cdd2a82](https://github.com/mrc4tt/CounterStrikeSharp/commit/cdd2a8275e138787588157d867df77aa0588c8c7))

## New Contributors
* [@Pisex](https://github.com/Pisex) made their first contribution

## What's Changed in v1.0.270
* Update Schema for Armory Update by [@roflmuffin](https://github.com/roflmuffin) ([2b31f51](https://github.com/mrc4tt/CounterStrikeSharp/commit/2b31f519ebcffc14384d915f2a70740fc73185bd))

## What's Changed in v1.0.269
* fix: armory update broken signatures and offsets by [@KillStr3aK](https://github.com/KillStr3aK) ([2c7f896](https://github.com/mrc4tt/CounterStrikeSharp/commit/2c7f896189fe04b4f25f6da2b4014a00a90923c3))

## What's Changed in v1.0.268
* chore(deps): bump libraries/hl2sdk-cs2 from `40a9bb9` to `3c7b355` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([5a354a2](https://github.com/mrc4tt/CounterStrikeSharp/commit/5a354a25e3e3b05e67cd3eac6eb3ea5625add899))

## What's Changed in v1.0.267
* chore(deps): bump libraries/hl2sdk-cs2 from `f21e0c9` to `40a9bb9` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([74ce0d2](https://github.com/mrc4tt/CounterStrikeSharp/commit/74ce0d295a9c0b9402817e9077f72459a6600418))

## What's Changed in v1.0.266
* Fix calling Send using UM instance from UM hook by [@Yarukon](https://github.com/Yarukon) ([9c8f25f](https://github.com/mrc4tt/CounterStrikeSharp/commit/9c8f25f721ed5a5e2043b348ebc92fe646935c0a))

## What's Changed in v1.0.265
* CoreConfig: Prevent "Error invoking callback" if core.json not found by [@markus-wa](https://github.com/markus-wa) ([4b1a2c4](https://github.com/mrc4tt/CounterStrikeSharp/commit/4b1a2c427ec5681b603da33a35c5cb15cea5c62a))

## New Contributors
* [@markus-wa](https://github.com/markus-wa) made their first contribution

## What's Changed in v1.0.264
* fix: prevent early global cleanup when inside invoke by [@roflmuffin](https://github.com/roflmuffin) ([8f59fd5](https://github.com/mrc4tt/CounterStrikeSharp/commit/8f59fd5b97bd1f62cd9b3fb6c0a08f3d374766d8))
* Update README by [@roflmuffin](https://github.com/roflmuffin) ([cbeac50](https://github.com/mrc4tt/CounterStrikeSharp/commit/cbeac50e4a07b243262d4f215fcb3124a7558f74))
* Update README.md by [@roflmuffin](https://github.com/roflmuffin) ([eba7d9c](https://github.com/mrc4tt/CounterStrikeSharp/commit/eba7d9c313e7a05f0c296f7a18cd571eba9683b2))

## What's Changed in v1.0.263
* chore(deps): bump libraries/hl2sdk-cs2 from `0b862d7` to `f21e0c9` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([2382815](https://github.com/mrc4tt/CounterStrikeSharp/commit/23828153eb1436794eb4f83608a76ec1db3ad6ce))

## What's Changed in v1.0.262
* feat: add `player.Disconnect(reason)` method by [@roflmuffin](https://github.com/roflmuffin) ([0e3698b](https://github.com/mrc4tt/CounterStrikeSharp/commit/0e3698b3705c0a660bfcdf519a721dc67436e69f))

## What's Changed in v1.0.261
* Cleanup Protobuf Generation by [@roflmuffin](https://github.com/roflmuffin) ([bb38b1c](https://github.com/mrc4tt/CounterStrikeSharp/commit/bb38b1cb1af3df079cdf9d3227e1025d41bfa0b3))

## What's Changed in v1.0.260
* Implement Usermessages by [@roflmuffin](https://github.com/roflmuffin) ([10f472e](https://github.com/mrc4tt/CounterStrikeSharp/commit/10f472ec85cf7dd8f7d338c1fdf742e0d9c2355b))

## What's Changed in v1.0.259
* chore(deps): bump libraries/hl2sdk-cs2 from `c57d5ab` to `0b862d7` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([28ce183](https://github.com/mrc4tt/CounterStrikeSharp/commit/28ce183cdcabdc9533aae20dc359f7e23c0938aa))

## What's Changed in v1.0.258
* feat: add localizer extension methods for player language by [@roflmuffin](https://github.com/roflmuffin) ([dddf24d](https://github.com/mrc4tt/CounterStrikeSharp/commit/dddf24d0f3207af59b79823a4e92b1eccdbac637))

## What's Changed in v1.0.257
* Update SetStateChanged parameters by [@Yarukon](https://github.com/Yarukon) ([fce68cb](https://github.com/mrc4tt/CounterStrikeSharp/commit/fce68cb16067379685dbda241b29aee331d04f80))

## What's Changed in v1.0.256
* Fix CBasePlayerController_SetPawn signature by [@ianlucas](https://github.com/ianlucas) ([a82faeb](https://github.com/mrc4tt/CounterStrikeSharp/commit/a82faeb5c8b9600181f9fdcc981141dc499993d3))

## What's Changed in v1.0.255
* chore(deps): bump libraries/hl2sdk-cs2 from `a5d9f80` to `c57d5ab` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([ce3ff44](https://github.com/mrc4tt/CounterStrikeSharp/commit/ce3ff449b95d34cfaa4e658e3239a21f4d1a3827))
* fix: update gamedata json for update by [@roflmuffin](https://github.com/roflmuffin) ([aa40d81](https://github.com/mrc4tt/CounterStrikeSharp/commit/aa40d81a86d0196e11dec23d200ec2c3afea0cdf))

## What's Changed in v1.0.253
* Improve plugin unloading consistency by [@roflmuffin](https://github.com/roflmuffin) ([5644921](https://github.com/mrc4tt/CounterStrikeSharp/commit/5644921873663fada02f63ba70bbef60653d4cc0))

## What's Changed in v1.0.252
* fix: update CNetworkQuantizedFloat to resolve to float by [@roflmuffin](https://github.com/roflmuffin) ([3860ca1](https://github.com/mrc4tt/CounterStrikeSharp/commit/3860ca1662bd66593fe02bd3f366427024d640ab))

## What's Changed in v1.0.251
* chore: update schema by [@roflmuffin](https://github.com/roflmuffin) ([b79fd19](https://github.com/mrc4tt/CounterStrikeSharp/commit/b79fd19c8594a014744d64cb6edfcac492d64355))
* chore(deps): bump libraries/hl2sdk-cs2 from `4b31db7` to `a5d9f80` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([b7ea025](https://github.com/mrc4tt/CounterStrikeSharp/commit/b7ea025b03001a7caf06085b6d96e2fa3b6a1496))
* chore: add actionlint by [@roflmuffin](https://github.com/roflmuffin) ([5ac173d](https://github.com/mrc4tt/CounterStrikeSharp/commit/5ac173df51e9d3c5f7b4d4a1938ecafe907147c8))

## What's Changed in v1.0.249
* feat: update game events (adds `bullet_damage` event) by [@roflmuffin](https://github.com/roflmuffin) ([c82a58f](https://github.com/mrc4tt/CounterStrikeSharp/commit/c82a58f5ab4c532981b8fe64c31c4c98ece4a575))

## What's Changed in v1.0.248
* Fix function hooking on windows by [@Yarukon](https://github.com/Yarukon) ([1806919](https://github.com/mrc4tt/CounterStrikeSharp/commit/180691955935ed02b48efd93410c7742c5b194fa))

## What's Changed in v1.0.247
* Update gamedata.json by [@xLeviNx](https://github.com/xLeviNx) ([f8451c2](https://github.com/mrc4tt/CounterStrikeSharp/commit/f8451c2818a26380b49229655956e3058c3855ff))

## New Contributors
* [@xLeviNx](https://github.com/xLeviNx) made their first contribution

## What's Changed in v1.0.246
* Improve Teleport Function by [@Yarukon](https://github.com/Yarukon) ([a87bd25](https://github.com/mrc4tt/CounterStrikeSharp/commit/a87bd25b48ff1407a71cfdce3222f5f55c8a2e0b))

## What's Changed in v1.0.245
* fix: bad vector natives by [@roflmuffin](https://github.com/roflmuffin) ([9c5468e](https://github.com/mrc4tt/CounterStrikeSharp/commit/9c5468e5baecd8b9dd6b4187fd1b50f1474215fb))
* Add Linux Dev Container by [@roflmuffin](https://github.com/roflmuffin) ([f826be6](https://github.com/mrc4tt/CounterStrikeSharp/commit/f826be664fc7ab1d337ad540da8832b7fcdda4ae))

## What's Changed in v1.0.244
* Add Basic VPROF Budgets, Add Con Command Unlocker to Core by [@roflmuffin](https://github.com/roflmuffin) ([7f5103d](https://github.com/mrc4tt/CounterStrikeSharp/commit/7f5103d9ee5fdef2138eb4ca65c6033df43468db))

## What's Changed in v1.0.243
* chore(deps): bump libraries/hl2sdk-cs2 from `4202f1c` to `4b31db7` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([877b7c5](https://github.com/mrc4tt/CounterStrikeSharp/commit/877b7c5a4ae45aa5cbfd5397f793348113f4013d))
* Change example command prefix to follow "best practice" by [@WidovV](https://github.com/WidovV) ([24363d6](https://github.com/mrc4tt/CounterStrikeSharp/commit/24363d6352c93d523a67677296df5a4190eb6cb6))

## What's Changed in v1.0.242
* Fix AddResource offset for Linux by [@Yarukon](https://github.com/Yarukon) ([2eaf7c2](https://github.com/mrc4tt/CounterStrikeSharp/commit/2eaf7c2d8c7ab0810ed87756ac5f6c1cf6d756e4))
* chore(deps): bump libraries/hl2sdk-cs2 from `739c88f` to `4202f1c` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([8b486ec](https://github.com/mrc4tt/CounterStrikeSharp/commit/8b486ecf7e77e913f1987d49e810de0451280002))

## What's Changed in v1.0.240
* fix: CBasePlayerController_SetPawn signature by [@stefanx111](https://github.com/stefanx111) ([54cc93e](https://github.com/mrc4tt/CounterStrikeSharp/commit/54cc93e0f8df345257ce236f23ee0f9d7aeaaccb))

## New Contributors
* [@stefanx111](https://github.com/stefanx111) made their first contribution

## What's Changed in v1.0.239
* Revert "fix: improve error handling if globals are accessed before ready" by [@roflmuffin](https://github.com/roflmuffin) ([a695eec](https://github.com/mrc4tt/CounterStrikeSharp/commit/a695eec4fafd20ac3966f45ead12c695216a2f61))

## What's Changed in v1.0.238
* fix: improve error handling if globals are accessed before ready by [@roflmuffin](https://github.com/roflmuffin) ([e207be2](https://github.com/mrc4tt/CounterStrikeSharp/commit/e207be2fbff11b575bc4a757634b95e394f331bf))

## What's Changed in v1.0.237
* Update ``GiveNamedItem`` signature for linux by [@Nukoooo](https://github.com/Nukoooo) ([eea6451](https://github.com/mrc4tt/CounterStrikeSharp/commit/eea64519a65333b27a714feb87d9e563077d9cac))

## What's Changed in v1.0.236
* Update `GiveNamedItem` signature on Linux by [@ianlucas](https://github.com/ianlucas) ([13ec19e](https://github.com/mrc4tt/CounterStrikeSharp/commit/13ec19e4121af82e3724a02d88c19917a9fe67e1))

## What's Changed in v1.0.235
* Update `GiveNamedItem` signature on Linux by [@ianlucas](https://github.com/ianlucas) ([3240a5e](https://github.com/mrc4tt/CounterStrikeSharp/commit/3240a5e582b30e500401e7b1083351568f229575))

## What's Changed in v1.0.234
* Initial update after 2024-05-23 CS2 update by [@roflmuffin](https://github.com/roflmuffin) ([cafc4e2](https://github.com/mrc4tt/CounterStrikeSharp/commit/cafc4e237fb51541ad6c722f2b550d8c4e2932dd))

## What's Changed in v1.0.233
* chore(deps): bump libraries/hl2sdk-cs2 from `f7ed6a0` to `36dd2db` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([02d5191](https://github.com/mrc4tt/CounterStrikeSharp/commit/02d5191e746aa08fb912746ceac61d4c891f9146))

## What's Changed in v1.0.232
* chore(deps): bump libraries/hl2sdk-cs2 from `9ddef9a` to `f7ed6a0` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([aec696a](https://github.com/mrc4tt/CounterStrikeSharp/commit/aec696abc097010e1b23a4060ff9e4d3d75235a8))

## What's Changed in v1.0.231
* chore: fix dependabot prefix by [@roflmuffin](https://github.com/roflmuffin) ([c01aeec](https://github.com/mrc4tt/CounterStrikeSharp/commit/c01aeec14bb136a1cf9e7803a01e3913592157a9))
* chore(deps): update hl2sdk: bump libraries/metamod-source from `e857fbe` to `607301a` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([41e7bee](https://github.com/mrc4tt/CounterStrikeSharp/commit/41e7bee85adbf01ef5efee99e2e1dbe4bf0078d8))
* chore: add metamod source dependabot config by [@roflmuffin](https://github.com/roflmuffin) ([9834271](https://github.com/mrc4tt/CounterStrikeSharp/commit/9834271956cd28307874a77281084ee09b22703e))

## What's Changed in v1.0.230
* Back to C++17 by [@roflmuffin](https://github.com/roflmuffin) ([fb5967d](https://github.com/mrc4tt/CounterStrikeSharp/commit/fb5967d102bb5aac480a17372734411d0f78f4e1))

## What's Changed in v1.0.229
* chore(deps): update hl2sdk: bump libraries/hl2sdk-cs2 from `3fc8d0f` to `9ddef9a` by [@dependabot[bot]](https://github.com/dependabot[bot]) ([928bc3f](https://github.com/mrc4tt/CounterStrikeSharp/commit/928bc3f74d1b5da88c072411f6425057ee08ceae))
* feat: add hl2sdk-cs2 dependabot by [@roflmuffin](https://github.com/roflmuffin) ([6a7d7db](https://github.com/mrc4tt/CounterStrikeSharp/commit/6a7d7dba4f8403c350728a3e6cbf03c62735dd5c))

## New Contributors
* [@dependabot[bot]](https://github.com/dependabot[bot]) made their first contribution

## What's Changed in v1.0.228
* fix: concommand crash when no description by [@roflmuffin](https://github.com/roflmuffin) ([11e5e99](https://github.com/mrc4tt/CounterStrikeSharp/commit/11e5e9972d48d8280a2b35003b95f48a2c45aee7))

## What's Changed in v1.0.227
* chore: bump hl2sdk after update by [@roflmuffin](https://github.com/roflmuffin) ([9a221b4](https://github.com/mrc4tt/CounterStrikeSharp/commit/9a221b4ebb1f6f68440659a4b432b09c5fb88699))

## What's Changed in v1.0.226
* AcceptInput changes by [@Yarukon](https://github.com/Yarukon) ([e270bdf](https://github.com/mrc4tt/CounterStrikeSharp/commit/e270bdfd4459c57ae77c96495d7a2e8ec66a2ef9))

## What's Changed in v1.0.225
* fix: add memoverride on windows, use correct MT flag by [@roflmuffin](https://github.com/roflmuffin) ([f591fe5](https://github.com/mrc4tt/CounterStrikeSharp/commit/f591fe58d050dab2e30692ecf7add09cfce8b5d2))

## What's Changed in v1.0.224
* chore: improve ccsplayercontroller helpers validity checks by [@roflmuffin](https://github.com/roflmuffin) ([052cb4e](https://github.com/mrc4tt/CounterStrikeSharp/commit/052cb4e14e7db947e8f1f7d40705fddf37de56f7))

## What's Changed in v1.0.222
* feat: improve docs and add more null checking for handle accesses by [@roflmuffin](https://github.com/roflmuffin) ([bc3bec4](https://github.com/mrc4tt/CounterStrikeSharp/commit/bc3bec4aa888dd1cbb6f0e17a947bc2c3998381f))

## What's Changed in v1.0.221
* feat: add `PrintToCenterAlert` player helper by [@roflmuffin](https://github.com/roflmuffin) ([20bab7f](https://github.com/mrc4tt/CounterStrikeSharp/commit/20bab7f4a8fc1136fb299d08d6edb02471bea35d))

## What's Changed in v1.0.220
* feat: add generic math operators to Vector by [@roflmuffin](https://github.com/roflmuffin) ([c7eac71](https://github.com/mrc4tt/CounterStrikeSharp/commit/c7eac71109accde348806c4362043989813ec013))

## What's Changed in v1.0.219
* chore: use IDA style sigs for gamedata by [@roflmuffin](https://github.com/roflmuffin) ([e3d2370](https://github.com/mrc4tt/CounterStrikeSharp/commit/e3d2370e2e8ab0725a8666389a7887504d3c2ac1))

## What's Changed in v1.0.218
* chore: update give named item sig for linux by [@roflmuffin](https://github.com/roflmuffin) ([1422427](https://github.com/mrc4tt/CounterStrikeSharp/commit/142242744c122ca8aac0dfe285a08b0668653c5b))

## What's Changed in v1.0.217
* Copy bytes of a module to prevent signature scanning failures and some minor changes by [@Nukoooo](https://github.com/Nukoooo) ([0eebffd](https://github.com/mrc4tt/CounterStrikeSharp/commit/0eebffd860ab893822f015618576e6291262ea7b))

## What's Changed in v1.0.216
* chore: use offsets for give named item by [@roflmuffin](https://github.com/roflmuffin) ([25ca5db](https://github.com/mrc4tt/CounterStrikeSharp/commit/25ca5dbe0c4ebca038e97750c781ca116eee874b))

## What's Changed in v1.0.215
* Fix: new game update broke signatures by [@KillStr3aK](https://github.com/KillStr3aK) ([7cae4be](https://github.com/mrc4tt/CounterStrikeSharp/commit/7cae4be96d72b2ab3b48ffac28e29956759a2583))

## What's Changed in v1.0.214
* Make shared type loader less strict by [@KillStr3aK](https://github.com/KillStr3aK) ([83bc1a9](https://github.com/mrc4tt/CounterStrikeSharp/commit/83bc1a95fb7c781c7fa3ca7e707980546df9e27a))
* add windows install script by [@roflmuffin](https://github.com/roflmuffin) ([71c694b](https://github.com/mrc4tt/CounterStrikeSharp/commit/71c694b52ea32fe60a0972b9c775abb09fb52e96))
* feat: add install script by [@roflmuffin](https://github.com/roflmuffin) ([a452d79](https://github.com/mrc4tt/CounterStrikeSharp/commit/a452d79ba31d70e56a57d3db545a9ce4fa8ba6d6))

## What's Changed in v1.0.213
* Make signature support IDA/x64Dbg style by [@Nukoooo](https://github.com/Nukoooo) ([dfc9859](https://github.com/mrc4tt/CounterStrikeSharp/commit/dfc98598065e36b0f700545ad693aab53ceed533))

## What's Changed in v1.0.212
* Add mising ``GameData.GetSignature`` to ``NetworkStateChangedFunc`` by [@Nukoooo](https://github.com/Nukoooo) ([f99f584](https://github.com/mrc4tt/CounterStrikeSharp/commit/f99f58402a438dd3d30b70ca26c215cf86373278))
* Update .clang-format & add formatting tool install scripts by [@roflmuffin](https://github.com/roflmuffin) ([6317559](https://github.com/mrc4tt/CounterStrikeSharp/commit/6317559bd22d34af99b70f7ee67724b6d9f79454))

## New Contributors
* [@Nukoooo](https://github.com/Nukoooo) made their first contribution

## What's Changed in v1.0.211
* chore: bump hl2sdk by [@roflmuffin](https://github.com/roflmuffin) ([ad6e1ca](https://github.com/mrc4tt/CounterStrikeSharp/commit/ad6e1ca2e2fe0ba65d231569187779436cdb233c))

## What's Changed in v1.0.210
* fix: fix startup server listener by [@roflmuffin](https://github.com/roflmuffin) ([2564ef9](https://github.com/mrc4tt/CounterStrikeSharp/commit/2564ef9f39a30051a73188689f91255a5dd25a79))

## What's Changed in v1.0.209
* feat: expose TargetTypeMap by [@roflmuffin](https://github.com/roflmuffin) ([83a341d](https://github.com/mrc4tt/CounterStrikeSharp/commit/83a341d3cfbb677e646e0675f3be88bda0221c41))

## What's Changed in v1.0.208
* fix: bad commit by [@roflmuffin](https://github.com/roflmuffin) ([534fc42](https://github.com/mrc4tt/CounterStrikeSharp/commit/534fc42444aae0d2354d8e116d3cd1109ad456a4))
* docs: add more comments to base plugin by [@roflmuffin](https://github.com/roflmuffin) ([41355d0](https://github.com/mrc4tt/CounterStrikeSharp/commit/41355d05fa747a5688a2b9a58de0733cd004c2c6))

## What's Changed in v1.0.206
* Add teleport overloads by [@partiusfabaa](https://github.com/partiusfabaa) ([d9da15b](https://github.com/mrc4tt/CounterStrikeSharp/commit/d9da15be83dc37b869db75082c6820766ccb6071))
* Rename ACKNOWLEDGEMENTS to ACKNOWLEDGEMENTS.md by [@B3none](https://github.com/B3none) ([75e2f6e](https://github.com/mrc4tt/CounterStrikeSharp/commit/75e2f6e8aaa2bbb81b2323a3f2c703ab7ce41e8e))
* add basic contributing guide by [@roflmuffin](https://github.com/roflmuffin) ([37b34e1](https://github.com/mrc4tt/CounterStrikeSharp/commit/37b34e1d416b65f7b3163265da04e6bee4ff4939))

## What's Changed in v1.0.205
* Add CenterHtmlMenu button colors by [@WidovV](https://github.com/WidovV) ([5ce0464](https://github.com/mrc4tt/CounterStrikeSharp/commit/5ce04649fd973e761632d3748d60520da7e38b77))
* Update README.md by [@roflmuffin](https://github.com/roflmuffin) ([7b7202f](https://github.com/mrc4tt/CounterStrikeSharp/commit/7b7202fe8a10ed878e1de7d78cfa80996a0869f8))

## New Contributors
* [@WidovV](https://github.com/WidovV) made their first contribution

## What's Changed in v1.0.204
* fix: mark center html menu constructor as obsolete, throw error by [@roflmuffin](https://github.com/roflmuffin) ([cadb817](https://github.com/mrc4tt/CounterStrikeSharp/commit/cadb817ed2aee2cd6f1d7209d17c7e32987d0f76))

## What's Changed in v1.0.203
* added `Open` method to each menu type by [@partiusfabaa](https://github.com/partiusfabaa) ([211516c](https://github.com/mrc4tt/CounterStrikeSharp/commit/211516cce5b830aaba31ab361ad4d9798ac7b24a))
* [skip ci] chore: update ApiCompat to v202, disable suppression file by [@roflmuffin](https://github.com/roflmuffin) ([ab211a4](https://github.com/mrc4tt/CounterStrikeSharp/commit/ab211a42e699eb3c01f5a23880161926c2663242))

## What's Changed in v1.0.202
* fix: bad vector math by [@roflmuffin](https://github.com/roflmuffin) ([696ecad](https://github.com/mrc4tt/CounterStrikeSharp/commit/696ecadee4002e16c58d589c40ea39ef003c4d34))

## What's Changed in v1.0.201
* fix: main version number by [@roflmuffin](https://github.com/roflmuffin) ([e4d598d](https://github.com/mrc4tt/CounterStrikeSharp/commit/e4d598dba8b1c93ec36bee517d1e329458776984))
* feat: improve version stamping by [@roflmuffin](https://github.com/roflmuffin) ([5c67d88](https://github.com/mrc4tt/CounterStrikeSharp/commit/5c67d888445f3cd7215a87240bb611f237668e64))

## What's Changed in v1.0.199
* .NET8 Upgrade by [@roflmuffin](https://github.com/roflmuffin) ([9d8b6be](https://github.com/mrc4tt/CounterStrikeSharp/commit/9d8b6beae6a89f3fc4addb73c0d0135d27cb4cee))

## What's Changed in v1.0.198
* Fix backwards compatibility in DynamicHook by [@ipsvn](https://github.com/ipsvn) ([39604b7](https://github.com/mrc4tt/CounterStrikeSharp/commit/39604b7ad7a8547dce8f79bff854e7460514614c))

## New Contributors
* [@ipsvn](https://github.com/ipsvn) made their first contribution

## What's Changed in v1.0.197
* minor menu changes by [@partiusfabaa](https://github.com/partiusfabaa) ([1b1f1d0](https://github.com/mrc4tt/CounterStrikeSharp/commit/1b1f1d04dd288e051c27b21c01a5d2312fe7388e))
* Add `RemoveAll` method to `NetworkedVector` class by [@ianlucas](https://github.com/ianlucas) ([dbc348c](https://github.com/mrc4tt/CounterStrikeSharp/commit/dbc348c1bf96d3069a110e188215857ca8603478))

## New Contributors
* [@ianlucas](https://github.com/ianlucas) made their first contribution

## What's Changed in v1.0.195
* fix: update collision groups by [@roflmuffin](https://github.com/roflmuffin) ([d295589](https://github.com/mrc4tt/CounterStrikeSharp/commit/d295589c44d1fac10f34e7ef3b319c84c2683351))

## What's Changed in v1.0.194
* feat: add `Server.RunOnTick` method which allows tick scheduling by [@roflmuffin](https://github.com/roflmuffin) ([16767fd](https://github.com/mrc4tt/CounterStrikeSharp/commit/16767fd49438cab8ee42df87c6370e5cc281e928))

## What's Changed in v1.0.193
* fix: disable autoload plugin but allow shared library loading by [@roflmuffin](https://github.com/roflmuffin) ([36a97bf](https://github.com/mrc4tt/CounterStrikeSharp/commit/36a97bfffda9c0077f196e0ddcb5c5716281137c))

## What's Changed in v1.0.192
* feat: add `PluginAutoLoadEnabled` config option by [@roflmuffin](https://github.com/roflmuffin) ([178f747](https://github.com/mrc4tt/CounterStrikeSharp/commit/178f7472c66bd0ee5ebae53dbd25eef15e9d13cf))

## What's Changed in v1.0.191
* remove unused arguments by [@partiusfabaa](https://github.com/partiusfabaa) ([cba5144](https://github.com/mrc4tt/CounterStrikeSharp/commit/cba5144bbf513ea04ac1eb8ea4582252fe9e6b2b))

## New Contributors
* [@partiusfabaa](https://github.com/partiusfabaa) made their first contribution

## What's Changed in v1.0.190
* fix: allows game events to be freed, frees event in print to center html by [@roflmuffin](https://github.com/roflmuffin) ([0de951c](https://github.com/mrc4tt/CounterStrikeSharp/commit/0de951cb6f3150d78ede0003957096583fc4e869))

## What's Changed in v1.0.189
* feat: use concurrent queue for next frame & world update tasks by [@roflmuffin](https://github.com/roflmuffin) ([c3d44a8](https://github.com/mrc4tt/CounterStrikeSharp/commit/c3d44a87bc06afa5d569cd61d25f06b46fedddb2))
* Update minimum api version for shared api docs by [@B3none](https://github.com/B3none) ([bd3c0c7](https://github.com/mrc4tt/CounterStrikeSharp/commit/bd3c0c76e3a797e4f7379c6abc075f25caa46e81))

## What's Changed in v1.0.188
* Fix TerminateRound params by [@Yarukon](https://github.com/Yarukon) ([656c0e3](https://github.com/mrc4tt/CounterStrikeSharp/commit/656c0e3a840e47de6aa3747ffb3b2bffb90d66d1))

## What's Changed in v1.0.187
* fix: add error handling to `OnAllPluginsLoaded` by [@roflmuffin](https://github.com/roflmuffin) ([40c8421](https://github.com/mrc4tt/CounterStrikeSharp/commit/40c842149c3f3db473b18be2220ee209dc020683))

## What's Changed in v1.0.186
* chore: remove erroneous log by [@roflmuffin](https://github.com/roflmuffin) ([64d1c0a](https://github.com/mrc4tt/CounterStrikeSharp/commit/64d1c0a9f4da7aff090a9a86bc5bead672535cc1))

## What's Changed in v1.0.185
* fix: use concurrent dictionary for function reference by [@roflmuffin](https://github.com/roflmuffin) ([a6de51c](https://github.com/mrc4tt/CounterStrikeSharp/commit/a6de51c444e791020a1f088c49b4adff24d736b1))

## What's Changed in v1.0.184
* feat: add assembly name lazy loading of shared libraries by [@roflmuffin](https://github.com/roflmuffin) ([2535ac0](https://github.com/mrc4tt/CounterStrikeSharp/commit/2535ac057518006a874da4105321e5c9e1938b37))

## What's Changed in v1.0.183
* chore: migrate to protobufs submodule by [@roflmuffin](https://github.com/roflmuffin) ([bc61323](https://github.com/mrc4tt/CounterStrikeSharp/commit/bc61323315eb235976b77fbd848b0cc5371f484a))

## What's Changed in v1.0.182
* feat: update game events dump from Feb 14 update by [@roflmuffin](https://github.com/roflmuffin) ([241817b](https://github.com/mrc4tt/CounterStrikeSharp/commit/241817b7f2b70fa3423d9e79d309fa9fb3c883bb))

## What's Changed in v1.0.181
* fix: allow empty overrides to skip checks by [@busheezy](https://github.com/busheezy) ([fbcdce3](https://github.com/mrc4tt/CounterStrikeSharp/commit/fbcdce34fc0efdebfb36f5af3eb25ac3bbe1ae3f))

## What's Changed in v1.0.180
* Shared Plugin APIs/Capabilities by [@roflmuffin](https://github.com/roflmuffin) ([daf0d25](https://github.com/mrc4tt/CounterStrikeSharp/commit/daf0d25f36db2c2705edb5a6d9816f2c9786339c))

## What's Changed in v1.0.179
* Adding the proper way to do resource precache by [@Yarukon](https://github.com/Yarukon) ([12485be](https://github.com/mrc4tt/CounterStrikeSharp/commit/12485be29f8c779dbe9dbdcf74d968d8dea426bd))

## New Contributors
* [@Yarukon](https://github.com/Yarukon) made their first contribution

## What's Changed in v1.0.178
* fix: update gamedata by [@roflmuffin](https://github.com/roflmuffin) ([983d914](https://github.com/mrc4tt/CounterStrikeSharp/commit/983d91491d1fbef120cb6be50d0b52e3dc472aa1))

## What's Changed in v1.0.177
* fix: allow using an empty flag array in overrides by [@busheezy](https://github.com/busheezy) ([71507b1](https://github.com/mrc4tt/CounterStrikeSharp/commit/71507b1e25eefd3fa738e847a2e9022a9c9ba772))
* Bump the min api version in the fake convars example plugin by [@B3none](https://github.com/B3none) ([cfe14b3](https://github.com/mrc4tt/CounterStrikeSharp/commit/cfe14b35fecaffcf335d7dc9c6660e184be088d4))

## What's Changed in v1.0.176
* feat: improve entity validation by [@Poggicek](https://github.com/Poggicek) ([5a6cdf0](https://github.com/mrc4tt/CounterStrikeSharp/commit/5a6cdf0da336a013c3558f8ed62baa637c59aa50))

## What's Changed in v1.0.175
* feat: add `FakeConVar` class by [@roflmuffin](https://github.com/roflmuffin) ([a5399dd](https://github.com/mrc4tt/CounterStrikeSharp/commit/a5399dd5fe0c2354cb0b1c9f589d800ac65e4047))

## What's Changed in v1.0.174
* fix: use function reference for next frame tasks by [@roflmuffin](https://github.com/roflmuffin) ([ab996c3](https://github.com/mrc4tt/CounterStrikeSharp/commit/ab996c34e9da7362fbe406b56abe0d52a1707915))

## What's Changed in v1.0.173
* Re-implemented css_lang command by [@B3none](https://github.com/B3none) ([6e2e25b](https://github.com/mrc4tt/CounterStrikeSharp/commit/6e2e25b96e23d0d84713eb9ea900c464cb65d2d9))
* remove `untriaged` label when milestoning issues by [@roflmuffin](https://github.com/roflmuffin) ([1142c9f](https://github.com/mrc4tt/CounterStrikeSharp/commit/1142c9f063d9d5c0ddbe49ead78943f912244974))

## What's Changed in v1.0.172
* feat: add chat color method for player controller by [@roflmuffin](https://github.com/roflmuffin) ([72178c9](https://github.com/mrc4tt/CounterStrikeSharp/commit/72178c95980aacfea8b2128930f5ae9321db3d58))

## What's Changed in v1.0.171
* fix: handle byte array schema properties correctly by [@roflmuffin](https://github.com/roflmuffin) ([7617bd1](https://github.com/mrc4tt/CounterStrikeSharp/commit/7617bd15566a89b93529f0424125fe937cd6e048))

## What's Changed in v1.0.170
* feat: add CommandCallingContext to commands by [@roflmuffin](https://github.com/roflmuffin) ([501d51a](https://github.com/mrc4tt/CounterStrikeSharp/commit/501d51a6686860b5554e3bd5e4521630e3a0f06a))

## What's Changed in v1.0.169
* chore: update hl2sdk by [@roflmuffin](https://github.com/roflmuffin) ([87f48cb](https://github.com/mrc4tt/CounterStrikeSharp/commit/87f48cb35cc947796b06a47600f002123471206c))
* Create FUNDING.yml 🥰 by [@roflmuffin](https://github.com/roflmuffin) ([39aa430](https://github.com/mrc4tt/CounterStrikeSharp/commit/39aa4305289d591aa21131e3fcba699269f989c4))
* remove untriaged when author action label applied by [@roflmuffin](https://github.com/roflmuffin) ([a404a4d](https://github.com/mrc4tt/CounterStrikeSharp/commit/a404a4d9d536291297b83592331f354f2caf5048))
* add basic issue management workflows by [@roflmuffin](https://github.com/roflmuffin) ([62ba298](https://github.com/mrc4tt/CounterStrikeSharp/commit/62ba29891d3060edec9b785e91209ae9f9bfd6d5))

## What's Changed in v1.0.168
* Command Overhaul by [@roflmuffin](https://github.com/roflmuffin) ([48fa9ca](https://github.com/mrc4tt/CounterStrikeSharp/commit/48fa9ca0768f7b7300ce0d7a66227d1e9e5517c7))

## What's Changed in v1.0.167
* feat: add `ExecuteClientCommandFromServer` native by [@roflmuffin](https://github.com/roflmuffin) ([607e6c6](https://github.com/mrc4tt/CounterStrikeSharp/commit/607e6c61f53aa40e8b97a50d3fdec58464d46a6a))
* Update LICENSE by [@roflmuffin](https://github.com/roflmuffin) ([2675d28](https://github.com/mrc4tt/CounterStrikeSharp/commit/2675d280e37fab4e7ff55337531cd8f9dcd3de4d))

## What's Changed in v1.0.166
* Update .gitmodules to use https references rather than git reference by [@B3none](https://github.com/B3none) ([f336dec](https://github.com/mrc4tt/CounterStrikeSharp/commit/f336dec61611f2a76b5b48374529f445220415c5))

## What's Changed in v1.0.165
* Dev -> Main (Schema Updates) by [@roflmuffin](https://github.com/roflmuffin) ([2d8f7be](https://github.com/mrc4tt/CounterStrikeSharp/commit/2d8f7be84f0c803e3860ea1e792963bb706e0bad))

## What's Changed in v1.0.164
* fix: update gamedata (thanks to xLeviNx) by [@roflmuffin](https://github.com/roflmuffin) ([8967c40](https://github.com/mrc4tt/CounterStrikeSharp/commit/8967c40bedee786c46c88a78cb618884b166191e))

## What's Changed in v1.0.163
* fix linux::CCSPlayerPawnBase_PostThink and windows::CEntityIOOutput_FireOutputInternal by [@KillStr3aK](https://github.com/KillStr3aK) ([12c6f4d](https://github.com/mrc4tt/CounterStrikeSharp/commit/12c6f4d0a1e03ce798d16e5c404d71d25283e140))

## What's Changed in v1.0.162
* Update gamedata for Call To Arms Update by [@zonical](https://github.com/zonical) ([f2b8044](https://github.com/mrc4tt/CounterStrikeSharp/commit/f2b8044b8c7b6973c3facf05b21a42f261973cf0))

## What's Changed in v1.0.161
* [skip ci] Update README.md by [@roflmuffin](https://github.com/roflmuffin) ([eb9f566](https://github.com/mrc4tt/CounterStrikeSharp/commit/eb9f5667d8d11f94ffd862d82615948c2354b7fe))
* fix: default base menu post select action to reset by [@roflmuffin](https://github.com/roflmuffin) ([b9ca63a](https://github.com/mrc4tt/CounterStrikeSharp/commit/b9ca63a60375dc6c75298df4ae0b1d3aacd804bf))

## What's Changed in v1.0.160
* Improved menu closing by [@B3none](https://github.com/B3none) ([8fc926e](https://github.com/mrc4tt/CounterStrikeSharp/commit/8fc926eacf8238e063763b11fca3a2513d7b421b))

## What's Changed in v1.0.159
* Updated css_plugins sub command responses. by [@B3none](https://github.com/B3none) ([5695c3f](https://github.com/mrc4tt/CounterStrikeSharp/commit/5695c3f922c7e42fc8b9525c108ebf0c15219926))

## What's Changed in v1.0.158
* Tidy CCSPlayerController by [@B3none](https://github.com/B3none) ([9071d51](https://github.com/mrc4tt/CounterStrikeSharp/commit/9071d51ecdaed9e6c2987a90f12ae46af6e4953f))

## What's Changed in v1.0.157
* fix: move discord notify into release pipeline by [@roflmuffin](https://github.com/roflmuffin) ([0a32962](https://github.com/mrc4tt/CounterStrikeSharp/commit/0a32962f4ab2532ec88bfba1a65e6514791e53b1))

## What's Changed in v1.0.156
* Update discord-notify.yml by [@roflmuffin](https://github.com/roflmuffin) ([271705b](https://github.com/mrc4tt/CounterStrikeSharp/commit/271705b37792f3a75b0f6862ddce1c116e2a64e3))

## What's Changed in v1.0.155
* Update discord-notify.yml by [@roflmuffin](https://github.com/roflmuffin) ([cdcddbb](https://github.com/mrc4tt/CounterStrikeSharp/commit/cdcddbb5f30365504608ca03d36e068c6d27bb98))
* Update discord-notify.yml by [@roflmuffin](https://github.com/roflmuffin) ([91f51d0](https://github.com/mrc4tt/CounterStrikeSharp/commit/91f51d0c5ccc9e7907cf1d810995812bf811181c))

## What's Changed in v1.0.154
* HTML Menu improvements by [@ValMadBox](https://github.com/ValMadBox) ([e97f804](https://github.com/mrc4tt/CounterStrikeSharp/commit/e97f8042945fdb29e3f54295e365c60daa00e868))

## What's Changed in v1.0.153
* Added canUse virtual method by [@ValMadBox](https://github.com/ValMadBox) ([4f805b1](https://github.com/mrc4tt/CounterStrikeSharp/commit/4f805b18e2af2c04f1848d38d81a5d1834813d74))

## New Contributors
* [@ValMadBox](https://github.com/ValMadBox) made their first contribution

## What's Changed in v1.0.152
* chore: update API compatibility version to 151 by [@roflmuffin](https://github.com/roflmuffin) ([e1f9b56](https://github.com/mrc4tt/CounterStrikeSharp/commit/e1f9b5635eb21a7e2e31b1783b1b676719f88593))

## What's Changed in v1.0.151
* feat: add discord notify through GH actions by [@roflmuffin](https://github.com/roflmuffin) ([59bff4f](https://github.com/mrc4tt/CounterStrikeSharp/commit/59bff4f500dfaccacb0b53584bf678c005a87598))

## What's Changed in v1.0.150
* Log exception if plugin load fails using the `load` command by [@D4n13X](https://github.com/D4n13X) ([a2581d8](https://github.com/mrc4tt/CounterStrikeSharp/commit/a2581d8e9116e3ab505029720719a82e4dd2fac5))
* Change TerroristsPlanned to TerroristsPlanted in RoundEndReason by [@Ravid-A](https://github.com/Ravid-A) ([e7d190a](https://github.com/mrc4tt/CounterStrikeSharp/commit/e7d190a6f74f9ccbf30e16f8a6a92b36e037e9a4))
* Menu system updates by [@B3none](https://github.com/B3none) ([5513d57](https://github.com/mrc4tt/CounterStrikeSharp/commit/5513d5710a20195922e725c9401ae1cb1291b3e8))
* fix(Offsets/Win): CCSPlayer_ItemServices.RemoveWeapons() by [@M1kep](https://github.com/M1kep) ([e5c2236](https://github.com/mrc4tt/CounterStrikeSharp/commit/e5c223699ccb300558788f86850a8e478e893156))
* Admin manager improvements by [@zonical](https://github.com/zonical) ([fa37c22](https://github.com/mrc4tt/CounterStrikeSharp/commit/fa37c222d9d8598a67cb2433c36b46a941813b14))

## New Contributors
* [@D4n13X](https://github.com/D4n13X) made their first contribution
* [@Ravid-A](https://github.com/Ravid-A) made their first contribution
* [@M1kep](https://github.com/M1kep) made their first contribution

## What's Changed in v1.0.149
* Create CODEOWNERS by [@roflmuffin](https://github.com/roflmuffin) ([3b633fa](https://github.com/mrc4tt/CounterStrikeSharp/commit/3b633fafc7a1373fab8cc6e89f83953a88b4d20c))

## What's Changed in v1.0.148
* Fix css_plugins commands number of args check by [@abnerfs](https://github.com/abnerfs) ([765c56a](https://github.com/mrc4tt/CounterStrikeSharp/commit/765c56a38af0f0e5a7a8f4fcb9786cb56461c8bc))

## What's Changed in v1.0.147
* Add casted property .Team to CCSPlayerController by [@B3none](https://github.com/B3none) ([204850f](https://github.com/mrc4tt/CounterStrikeSharp/commit/204850fb55ef39143a6a2802b1b57fa5c45372ec))

## What's Changed in v1.0.144
* Purge disabled folder by [@zonical](https://github.com/zonical) ([bac31b9](https://github.com/mrc4tt/CounterStrikeSharp/commit/bac31b9190edcb2ab0e9ffdde93ddcb69ee50a8a))

## What's Changed in v1.0.143
* Add DarkRed to ChatColors class to follow naming convention by [@B3none](https://github.com/B3none) ([289f95a](https://github.com/mrc4tt/CounterStrikeSharp/commit/289f95a6b7e8fee693c8ca4992dd8d6993dc5e00))

## What's Changed in v1.0.142
* chore: remove `schema::GetOffset` warning message by [@roflmuffin](https://github.com/roflmuffin) ([7b45a88](https://github.com/mrc4tt/CounterStrikeSharp/commit/7b45a884d461c362f21f6aa101515a3757402795))

## What's Changed in v1.0.141
* feat: add state changed and network state changed handler by [@roflmuffin](https://github.com/roflmuffin) ([6ea6d0a](https://github.com/mrc4tt/CounterStrikeSharp/commit/6ea6d0a22de2cdde496910d59dbc1f215e25ea0e))

## What's Changed in v1.0.140
* fix: bad max player count by [@roflmuffin](https://github.com/roflmuffin) ([1252345](https://github.com/mrc4tt/CounterStrikeSharp/commit/12523455c02736b605e5055b78536acf6a345c6d))

## What's Changed in v1.0.139
* feat: add `AcceptInput` method to `CEntityInstance` by [@roflmuffin](https://github.com/roflmuffin) ([db63fdc](https://github.com/mrc4tt/CounterStrikeSharp/commit/db63fdc00c0050b7f83bcd09d0a872442ce66f94))

## What's Changed in v1.0.138
* fix: update `GetPlayers` to use slot access by [@roflmuffin](https://github.com/roflmuffin) ([57747f2](https://github.com/mrc4tt/CounterStrikeSharp/commit/57747f2e1c5cc9cffc58fe89d51ffe79875644c4))

## What's Changed in v1.0.137
* feat: add GetMaxClients native, fixes #184 by [@roflmuffin](https://github.com/roflmuffin) ([66b5f77](https://github.com/mrc4tt/CounterStrikeSharp/commit/66b5f77a2d06a37c7b377b2380e1001226dbd892))

## What's Changed in v1.0.136
* chore: update hl2sdk by [@roflmuffin](https://github.com/roflmuffin) ([8dbcb6d](https://github.com/mrc4tt/CounterStrikeSharp/commit/8dbcb6d53147fa8d5f33299dfb52138eeb8e6e18))

## What's Changed in v1.0.135
* chore: disable compat suppression file by default by [@roflmuffin](https://github.com/roflmuffin) ([2f0d34b](https://github.com/mrc4tt/CounterStrikeSharp/commit/2f0d34b27195800a1340bd8da2a181f589e7dd52))

## What's Changed in v1.0.134
* feat: add ApiCompat checker to determine breaking API changes by [@roflmuffin](https://github.com/roflmuffin) ([2a59544](https://github.com/mrc4tt/CounterStrikeSharp/commit/2a59544fbce11df792e362be473c8944c8beffb3))
* Fix getting started image by [@pedrotski](https://github.com/pedrotski) ([f80f2ae](https://github.com/mrc4tt/CounterStrikeSharp/commit/f80f2ae9495c037c3e4030b9b4b82638e02dd25e))

## What's Changed in v1.0.133
* fix: ignore null designer names in FindAllEntitiesByDesignerNameFixes #212 by [@roflmuffin](https://github.com/roflmuffin) ([f68a0ab](https://github.com/mrc4tt/CounterStrikeSharp/commit/f68a0abc6115d748b5401ac08b67b1a2ed769ffd))

## What's Changed in v1.0.132
* Fix CanPlayerTarget Immu by [@srtnlgn](https://github.com/srtnlgn) ([a07dd9d](https://github.com/mrc4tt/CounterStrikeSharp/commit/a07dd9d7d4d51341f58441730fa4e147c2a7feda))

## New Contributors
* [@srtnlgn](https://github.com/srtnlgn) made their first contribution

## What's Changed in v1.0.131
* Added a parameter for people to optionally remove the entity when calling RemoveItemByDesignerName by [@B3none](https://github.com/B3none) ([d527038](https://github.com/mrc4tt/CounterStrikeSharp/commit/d527038fba6543b065f4d947fa7f21537ce8d592))
* Update Getting Started Guide by [@pedrotski](https://github.com/pedrotski) ([ca85922](https://github.com/mrc4tt/CounterStrikeSharp/commit/ca8592227075c8050b2b4181bd8bd340aa8e8e44))

## What's Changed in v1.0.130
* Added links to referenced projects in the credits for the README.md by [@B3none](https://github.com/B3none) ([b837479](https://github.com/mrc4tt/CounterStrikeSharp/commit/b837479f98bd62fae415327bf3c433b0166978ab))
* Docs: Using DOTNET_SYSTEM_GLOBALIZATION_INVARIANT is no longer valid. by [@Hackmastr](https://github.com/Hackmastr) ([1e42f72](https://github.com/mrc4tt/CounterStrikeSharp/commit/1e42f72655c821a51a408f9241246e030f31a577))

## New Contributors
* [@B3none](https://github.com/B3none) made their first contribution

## What's Changed in v1.0.129
* feat: Add `SchemaMember` attribute to schema objects` by [@roflmuffin](https://github.com/roflmuffin) ([1ad1828](https://github.com/mrc4tt/CounterStrikeSharp/commit/1ad1828e30d28c82999ef709efb04e8305bf4e86))

## What's Changed in v1.0.128
* feat: Added RemovePlayerItem() to CBasePlayerPawn. by [@CharlesBarone](https://github.com/CharlesBarone) ([563a5d7](https://github.com/mrc4tt/CounterStrikeSharp/commit/563a5d7b3a1c41c8c24208e2df66f12e34e7048e))
* feat: Add OnClientVoice listener by [@charliethomson](https://github.com/charliethomson) ([983b673](https://github.com/mrc4tt/CounterStrikeSharp/commit/983b673b4c02b36fcd9cb7b527cb3e035d2624d4))

## New Contributors
* [@charliethomson](https://github.com/charliethomson) made their first contribution

## What's Changed in v1.0.126
* fix: offsets for `CBaseEntity` derived classes by [@roflmuffin](https://github.com/roflmuffin) ([74fd0e0](https://github.com/mrc4tt/CounterStrikeSharp/commit/74fd0e0832dbd8a8a2385bc76f0c5f585196b452))

## What's Changed in v1.0.125
* chore: license updates by [@roflmuffin](https://github.com/roflmuffin) ([44e3f22](https://github.com/mrc4tt/CounterStrikeSharp/commit/44e3f2240c4c00ca70706b5e3bb37478fb66f0e4))
* CHANGE: visual adjustments by [@busheezy](https://github.com/busheezy) ([8af219e](https://github.com/mrc4tt/CounterStrikeSharp/commit/8af219e7a8fffef1232bbc59160d20baedd39820))

## What's Changed in v1.0.124
* Add voice manager (ability to override voice chat / mute players) by [@Poggicek](https://github.com/Poggicek) ([bff04e7](https://github.com/mrc4tt/CounterStrikeSharp/commit/bff04e77959a51f01fe5cd5ba4772b450b2cdd8b))

## What's Changed in v1.0.123
* chore: bump version by [@roflmuffin](https://github.com/roflmuffin) ([d495ac6](https://github.com/mrc4tt/CounterStrikeSharp/commit/d495ac62307eb21792f96d3475f0f74273726335))
* fix: fallback to `en` language files for invariant mode by [@roflmuffin](https://github.com/roflmuffin) ([f78abf0](https://github.com/mrc4tt/CounterStrikeSharp/commit/f78abf0c81419c00e94bd372b04245121e8d662b))

## What's Changed in v1.0.122
* feat: Added support for custom gamedata files. by [@CharlesBarone](https://github.com/CharlesBarone) ([bcacc42](https://github.com/mrc4tt/CounterStrikeSharp/commit/bcacc42d0e4a12bb760560ad0ac106e241c1af96))

## What's Changed in v1.0.121
* Update docs link in README.md by [@HerrMagiic](https://github.com/HerrMagiic) ([8235d5e](https://github.com/mrc4tt/CounterStrikeSharp/commit/8235d5e72808e8edde44fa04a657a224acf21190))

## New Contributors
* [@HerrMagiic](https://github.com/HerrMagiic) made their first contribution

## What's Changed in v1.0.120
* Plugin Translations by [@roflmuffin](https://github.com/roflmuffin) ([5673935](https://github.com/mrc4tt/CounterStrikeSharp/commit/56739356d5aea39e8ae264cc698525b83f73e204))

## What's Changed in v1.0.119
* Admin improvements round 2! (this time it's personal) by [@zonical](https://github.com/zonical) ([aaba875](https://github.com/mrc4tt/CounterStrikeSharp/commit/aaba87551d998a3f5ce6dba1deb245bd350721de))

## What's Changed in v1.0.118
* chore: cleanup null reference warnings in virtual funcs by [@roflmuffin](https://github.com/roflmuffin) ([a3466dd](https://github.com/mrc4tt/CounterStrikeSharp/commit/a3466dd5d119b11fbdb3c47ef32c5361ba765a1c))
* Update docs by [@johnoclockdk](https://github.com/johnoclockdk) ([c860476](https://github.com/mrc4tt/CounterStrikeSharp/commit/c8604760f27075d7bdf69fc4b5c5dfd046efeeee))

## What's Changed in v1.0.117
* feat: defers calls to `HookEvent` until after game loop mode init by [@roflmuffin](https://github.com/roflmuffin) ([d50a945](https://github.com/mrc4tt/CounterStrikeSharp/commit/d50a945317dcaf63add1b4f22d9a5d0e788a8354))

## What's Changed in v1.0.116
* fix: discord links by [@roflmuffin](https://github.com/roflmuffin) ([55396e0](https://github.com/mrc4tt/CounterStrikeSharp/commit/55396e005c1be2b2421b655ca3ac9835f4c84846))

## What's Changed in v1.0.115
* Merge branch 'FixSteamIdOnWindowsServer' into main by [@roflmuffin](https://github.com/roflmuffin) ([98b2b01](https://github.com/mrc4tt/CounterStrikeSharp/commit/98b2b01992ce99054a5aac6dc5f2bafe818f2792))
* tests: update tests, throw out of range exception <= 0 by [@roflmuffin](https://github.com/roflmuffin) ([a537be8](https://github.com/mrc4tt/CounterStrikeSharp/commit/a537be89e41e05a6e76b0aefc31d5212b248eb0c))
* Merge remote-tracking branch 'origin/main' into FixSteamIdOnWindowsServer by [@roflmuffin](https://github.com/roflmuffin) ([c07d5d2](https://github.com/mrc4tt/CounterStrikeSharp/commit/c07d5d2aa95ffddbb12e3f6869daab1a6bd66262))
* Fix SteamId on Windows Server #182 by [@TheR00st3r](https://github.com/TheR00st3r) ([c7343c3](https://github.com/mrc4tt/CounterStrikeSharp/commit/c7343c3b7a511ecaefac181ab0c9d6f273ac630e))

## New Contributors
* [@TheR00st3r](https://github.com/TheR00st3r) made their first contribution

## What's Changed in v1.0.114
* feat: add basic tests project with SteamID tests by [@roflmuffin](https://github.com/roflmuffin) ([1cc9555](https://github.com/mrc4tt/CounterStrikeSharp/commit/1cc95555feda6c6e4a1e7285a7288a2ff775defb))
* chore: bump hl2sdk version by [@roflmuffin](https://github.com/roflmuffin) ([378c28d](https://github.com/mrc4tt/CounterStrikeSharp/commit/378c28dfd0b235cdf14acecdd9ced0b8763a0500))

## What's Changed in v1.0.112
* Add VData Access by [@roflmuffin](https://github.com/roflmuffin) ([62f6b09](https://github.com/mrc4tt/CounterStrikeSharp/commit/62f6b09f50aff80007f5496c0383aa59faf687c4))

## What's Changed in v1.0.111
* Add Entity Output Hooks by [@roflmuffin](https://github.com/roflmuffin) ([2a15a8d](https://github.com/mrc4tt/CounterStrikeSharp/commit/2a15a8de71cec166ad4bbfeccc9518588e2bfc43))
* docs: win32 related by [@laper32](https://github.com/laper32) ([1d6bee0](https://github.com/mrc4tt/CounterStrikeSharp/commit/1d6bee02cdafbb5142ada7c2649336ed61de3335))
* Fix svg colors/optimization by [@switz](https://github.com/switz) ([72e1f22](https://github.com/mrc4tt/CounterStrikeSharp/commit/72e1f22e147f29f96b843fe9bcc3efd748e7977e))

## What's Changed in v1.0.110
* docx: update 404 page by [@roflmuffin](https://github.com/roflmuffin) ([a8a238b](https://github.com/mrc4tt/CounterStrikeSharp/commit/a8a238bdee2f5ef3eddcbc0f77b4576aeff2f751))
* docs: exclude system object inheritance by [@roflmuffin](https://github.com/roflmuffin) ([cec8ef3](https://github.com/mrc4tt/CounterStrikeSharp/commit/cec8ef3d3054829a76f647605604d1a14592cc14))

## What's Changed in v1.0.109
* docs: update docfx fonts to match old docs by [@roflmuffin](https://github.com/roflmuffin) ([c7384df](https://github.com/mrc4tt/CounterStrikeSharp/commit/c7384df39678af37dae2120b6597d1e4d32b23df))

## What's Changed in v1.0.108
* Replace documenation with docfx by [@busheezy](https://github.com/busheezy) ([84d4998](https://github.com/mrc4tt/CounterStrikeSharp/commit/84d4998a72d43449673fb1b7ffbb8ce51e87bc8c))

## New Contributors
* [@busheezy](https://github.com/busheezy) made their first contribution

## What's Changed in v1.0.107
* chore: update hl2sdk, gitignore by [@roflmuffin](https://github.com/roflmuffin) ([1b19431](https://github.com/mrc4tt/CounterStrikeSharp/commit/1b194318af4628b0c8a99ec9e9bb4d822ede0c0e))

## What's Changed in v1.0.102
* fix: always run preworld update if tasks is empty by [@roflmuffin](https://github.com/roflmuffin) ([22d0dd8](https://github.com/mrc4tt/CounterStrikeSharp/commit/22d0dd8200587949fbefcb5156a0cd6a91f1d1b2))

## What's Changed in v1.0.101
* Prevent calling natives on non-main thread by [@Poggicek](https://github.com/Poggicek) ([7baf0a2](https://github.com/mrc4tt/CounterStrikeSharp/commit/7baf0a25e228721802c06e1cfde285467b04fb13))

## New Contributors
* [@Poggicek](https://github.com/Poggicek) made their first contribution

## What's Changed in v1.0.100
* fix: run deleted plugin handler in next world update by [@roflmuffin](https://github.com/roflmuffin) ([9fdbb95](https://github.com/mrc4tt/CounterStrikeSharp/commit/9fdbb9500bb742c82a1a82853bf3fb222885b80e))

## What's Changed in v1.0.99
* feat: add `NextWorldUpdate` helper to run on next pre world update by [@roflmuffin](https://github.com/roflmuffin) ([0ab3cf4](https://github.com/mrc4tt/CounterStrikeSharp/commit/0ab3cf429a3764fd58c924886a4e62422fd96f8f))

## What's Changed in v1.0.98
* Enriched SteamID by [@chte](https://github.com/chte) ([1f9630b](https://github.com/mrc4tt/CounterStrikeSharp/commit/1f9630b92d5ee68a8443f431afaf375a3322905c))

## New Contributors
* [@chte](https://github.com/chte) made their first contribution

## What's Changed in v1.0.97
* docs: add database (dapper) example plugin by [@roflmuffin](https://github.com/roflmuffin) ([02bf248](https://github.com/mrc4tt/CounterStrikeSharp/commit/02bf2483d3fd8352c080f707868b1c2cc37f0a72))
* docs: add database (dapper) example plugin by [@roflmuffin](https://github.com/roflmuffin) ([cb181b6](https://github.com/mrc4tt/CounterStrikeSharp/commit/cb181b6a4976ebb33e8978a3bcf72362a68bd3a1))

## What's Changed in v1.0.96
* Exposing from `ISource2Server` and `IVEngineServer2` by [@KillStr3aK](https://github.com/KillStr3aK) ([cc21dca](https://github.com/mrc4tt/CounterStrikeSharp/commit/cc21dca5a0e836549e37e64abc1f6b80075715ea))

## What's Changed in v1.0.95
* feat: add overload for `PrintToCenterHtml` that accepts duration by [@roflmuffin](https://github.com/roflmuffin) ([5721d06](https://github.com/mrc4tt/CounterStrikeSharp/commit/5721d060ea9fbc120ecc6e7c2c62acfc58ec3128))

## What's Changed in v1.0.94
* fix: free callback property on game event unhook by [@roflmuffin](https://github.com/roflmuffin) ([220521d](https://github.com/mrc4tt/CounterStrikeSharp/commit/220521d57127d57643556b4f0ee501a499075c69))

## What's Changed in v1.0.93
* fix: use authorized Steam ID for admin system by [@roflmuffin](https://github.com/roflmuffin) ([5698b51](https://github.com/mrc4tt/CounterStrikeSharp/commit/5698b511e9a5655ee0c0ca849c85194b68fefbc5))

## What's Changed in v1.0.92
* feat: add `IpAddress` to `CCSPlayerController` by [@roflmuffin](https://github.com/roflmuffin) ([48c9d19](https://github.com/mrc4tt/CounterStrikeSharp/commit/48c9d195ff9e43876687af989a9863353382f271))

## What's Changed in v1.0.91
* fix: remove reference equality for `CEntityInstance` by [@roflmuffin](https://github.com/roflmuffin) ([603827d](https://github.com/mrc4tt/CounterStrikeSharp/commit/603827d3318c03505064e23bac304caf55421b72))

## What's Changed in v1.0.90
* fix: fires client authorize on map change by [@roflmuffin](https://github.com/roflmuffin) ([e557d54](https://github.com/mrc4tt/CounterStrikeSharp/commit/e557d54c3285691e46056e3823c0d13f609cb08f))

## What's Changed in v1.0.89
* VirtualFunction & MemoryFunction rework to support arbitrary binary path by [@KillStr3aK](https://github.com/KillStr3aK) ([48d3ade](https://github.com/mrc4tt/CounterStrikeSharp/commit/48d3ade5cfa76320365c919249c2f6759df1019c))

## What's Changed in v1.0.88
* fix github actions xml warnings by [@dran1x](https://github.com/dran1x) ([77b05e9](https://github.com/mrc4tt/CounterStrikeSharp/commit/77b05e912e8b0f5f065fc3f0a2eb1dafec06a938))

## New Contributors
* [@dran1x](https://github.com/dran1x) made their first contribution

## What's Changed in v1.0.87
* docs: add some example plugins by [@roflmuffin](https://github.com/roflmuffin) ([1354b49](https://github.com/mrc4tt/CounterStrikeSharp/commit/1354b4972d0d8cf8e8cd0f59dfde66232dd312ba))

## What's Changed in v1.0.86
* Update README.md by [@johnoclockdk](https://github.com/johnoclockdk) ([8b5eb7e](https://github.com/mrc4tt/CounterStrikeSharp/commit/8b5eb7e38d5404f235747d890ef601cfbbd0bf27))
* docs: add missing core config doc by [@roflmuffin](https://github.com/roflmuffin) ([2dd62c4](https://github.com/mrc4tt/CounterStrikeSharp/commit/2dd62c44d3b3f0ba36e4d17d28b9eabcc05d0c57))

## New Contributors
* [@johnoclockdk](https://github.com/johnoclockdk) made their first contribution

## What's Changed in v1.0.85
* feat: add option to disable plugin hot reload, closes #151 by [@roflmuffin](https://github.com/roflmuffin) ([f811338](https://github.com/mrc4tt/CounterStrikeSharp/commit/f811338ce4eea6f5cbf0f784e9e02e1dee7bad88))
* Improve plugin setup docs by [@switz](https://github.com/switz) ([194c340](https://github.com/mrc4tt/CounterStrikeSharp/commit/194c340ae7b2eaddcba530ce6a8fb0b3e553458c))

## What's Changed in v1.0.84
* hotfix: revert entity enumeration by [@roflmuffin](https://github.com/roflmuffin) ([6b0912d](https://github.com/mrc4tt/CounterStrikeSharp/commit/6b0912d3cdd5f42235f1de1b4aaa04c880d029db))

## What's Changed in v1.0.83
* hotfix: allow handles to be written to again by [@roflmuffin](https://github.com/roflmuffin) ([2d3aa09](https://github.com/mrc4tt/CounterStrikeSharp/commit/2d3aa09aa466bca4dcfa874ca753de238e8e99c4))

## What's Changed in v1.0.82
* feat: Add Schema Size Native by [@roflmuffin](https://github.com/roflmuffin) ([911084e](https://github.com/mrc4tt/CounterStrikeSharp/commit/911084e71ecb51fcb51687ef4815827939f96d58))
* Merge remote-tracking branch 'origin/main' into feature/add-schema-class-size by [@roflmuffin](https://github.com/roflmuffin) ([5b99206](https://github.com/mrc4tt/CounterStrikeSharp/commit/5b9920656827bd5b0e7d1c1ab5ecd42088beaf3f))
* Merge branch 'feature/entity-handle-overhaul' into feature/add-schema-class-size by [@roflmuffin](https://github.com/roflmuffin) ([4bfdf28](https://github.com/mrc4tt/CounterStrikeSharp/commit/4bfdf28beb2f91f079469eb4f377846ba864cb2d))
* chore: update test plugin version by [@roflmuffin](https://github.com/roflmuffin) ([11c6486](https://github.com/mrc4tt/CounterStrikeSharp/commit/11c6486ec59fdabc8e17e07e0341292bae51b2c9))
* fix: bad style by [@roflmuffin](https://github.com/roflmuffin) ([ee69560](https://github.com/mrc4tt/CounterStrikeSharp/commit/ee69560a66a94deae63e3d40e9968a79eff388c0))
* fix: use IntPtr.Zero instead of 0 by [@roflmuffin](https://github.com/roflmuffin) ([d37e5e1](https://github.com/mrc4tt/CounterStrikeSharp/commit/d37e5e194a3f0dbc59ea6027a23d65cf7b2bd28c))
* feat: add schema class size native, cast native objects to input argument by [@roflmuffin](https://github.com/roflmuffin) ([c4740d1](https://github.com/mrc4tt/CounterStrikeSharp/commit/c4740d1cc9d64fe50932300cfbe66cff24406153))
* feat: add `Slot` to player controller by [@roflmuffin](https://github.com/roflmuffin) ([7e92f17](https://github.com/mrc4tt/CounterStrikeSharp/commit/7e92f178fd4cc051f8037e1cf5afd17f11cbe4dd))
* Merge branch 'main' into feature/entity-handle-overhaul by [@roflmuffin](https://github.com/roflmuffin) ([107ca08](https://github.com/mrc4tt/CounterStrikeSharp/commit/107ca081324d4d90752656ae809c7fac06820c9b))
* feat: remove native call from native entity instantiation by [@roflmuffin](https://github.com/roflmuffin) ([3d59a05](https://github.com/mrc4tt/CounterStrikeSharp/commit/3d59a05de831b07c1ef753f1d3ffd7442371313a))
* feat: add `GetAllEntities` method, update implementation by [@roflmuffin](https://github.com/roflmuffin) ([77b7040](https://github.com/mrc4tt/CounterStrikeSharp/commit/77b7040d6c35b97c5c9b678a88f366bf4259c140))
* feat: move entity system into managed code for perf by [@roflmuffin](https://github.com/roflmuffin) ([75de973](https://github.com/mrc4tt/CounterStrikeSharp/commit/75de9732ef9b8852ef418fbe2a2597e448f0b8cb))
* feat: update test plugin by [@roflmuffin](https://github.com/roflmuffin) ([7c7f52a](https://github.com/mrc4tt/CounterStrikeSharp/commit/7c7f52a2196f5856362602c345b58c711c679a1e))
* feat: add `EntityIndex` back to api compat, mark as obsolete by [@roflmuffin](https://github.com/roflmuffin) ([cd593fb](https://github.com/mrc4tt/CounterStrikeSharp/commit/cd593fb238030178dad895e550a685052b290876))
* fix: remove expensive calls in bullet impact event by [@roflmuffin](https://github.com/roflmuffin) ([c5cc65b](https://github.com/mrc4tt/CounterStrikeSharp/commit/c5cc65be481a69d22f953d5ee0d0f5262366a45e))
* feat: add `NativeEntity` class by [@roflmuffin](https://github.com/roflmuffin) ([59928bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/59928bbcc55f4a71ec080636613e14ab58539f45))

## What's Changed in v1.0.81
* Entity Handle Overhaul by [@roflmuffin](https://github.com/roflmuffin) ([9bcd0f7](https://github.com/mrc4tt/CounterStrikeSharp/commit/9bcd0f7e9214dc71fe93d86fc847c559906875d3))

## What's Changed in v1.0.80
* feat: wrap `ExecuteClientCommand` and add sound example by [@roflmuffin](https://github.com/roflmuffin) ([8cda8d9](https://github.com/mrc4tt/CounterStrikeSharp/commit/8cda8d9a500692a9656846aef58449c3e0ceb1a5))

## What's Changed in v1.0.79
* fix: add brute force fallback for enum member attribute, fixes #150 by [@roflmuffin](https://github.com/roflmuffin) ([575c859](https://github.com/mrc4tt/CounterStrikeSharp/commit/575c859ddb6d8a842f76891014c7ce762ff5349c))

## What's Changed in v1.0.78
* fix: wildcard bytes for signatures (resolves #123 and related issues) by [@KillStr3aK](https://github.com/KillStr3aK) ([e12a7cb](https://github.com/mrc4tt/CounterStrikeSharp/commit/e12a7cb17ad610e7611c3ab10f52c451eabbdbef))

## What's Changed in v1.0.77
* fix: bugs in config manager & plugin load, fixes #138 by [@roflmuffin](https://github.com/roflmuffin) ([319b116](https://github.com/mrc4tt/CounterStrikeSharp/commit/319b116c5fcc364305c1db60c9a3d73fcf02985d))

## What's Changed in v1.0.76
* Config Example Parsing by [@roflmuffin](https://github.com/roflmuffin) ([e0dc053](https://github.com/mrc4tt/CounterStrikeSharp/commit/e0dc053d22d2df135ed735aee6f96055222ed0c5))

## What's Changed in v1.0.75
* Feature: ProcessTargetString() & GetPlayerFromSteamId() by [@CharlesBarone](https://github.com/CharlesBarone) ([f2e0dac](https://github.com/mrc4tt/CounterStrikeSharp/commit/f2e0dac32de47b7978c817ae5bdb59bce475fbcc))

## New Contributors
* [@CharlesBarone](https://github.com/CharlesBarone) made their first contribution

## What's Changed in v1.0.74
* Implement Core & Plugin Service Collection by [@roflmuffin](https://github.com/roflmuffin) ([4e8c18a](https://github.com/mrc4tt/CounterStrikeSharp/commit/4e8c18abc7fd0ba55647977c2001bcbef1c32418))

## What's Changed in v1.0.73
* Merge branch 'main' of github.com:roflmuffin/CounterStrikeSharp by [@roflmuffin](https://github.com/roflmuffin) ([8d1891a](https://github.com/mrc4tt/CounterStrikeSharp/commit/8d1891a3a8b6c896f32ad42f8fce98ab0cf9b746))
* Check if userid is valid before accessing its fields, and explain why by [@miguno](https://github.com/miguno) ([f0c7869](https://github.com/mrc4tt/CounterStrikeSharp/commit/f0c7869f4ac3c0fa0c1fd4d652392c0ed5d48af6))
* feat: add trigger touch start and end hooks by [@roflmuffin](https://github.com/roflmuffin) ([6bc4344](https://github.com/mrc4tt/CounterStrikeSharp/commit/6bc43444f7c5359e61e1fd910272e11f150add86))

## New Contributors
* [@miguno](https://github.com/miguno) made their first contribution

## What's Changed in v1.0.72
* feat: Added ability to GiveNamedItem using the new CsItem Enum by [@LordFetznschaedl](https://github.com/LordFetznschaedl) ([3e38ed3](https://github.com/mrc4tt/CounterStrikeSharp/commit/3e38ed3c77c7b2094e87752757c1a9e6434b50b8))

## New Contributors
* [@LordFetznschaedl](https://github.com/LordFetznschaedl) made their first contribution

## What's Changed in v1.0.71
* fix: wrong chat colors by [@roflmuffin](https://github.com/roflmuffin) ([7e9e7c6](https://github.com/mrc4tt/CounterStrikeSharp/commit/7e9e7c666566b77f1de62366c75ecda27b42f903))

## What's Changed in v1.0.70
* feat: add player pawn post think signature by [@roflmuffin](https://github.com/roflmuffin) ([9a018f2](https://github.com/mrc4tt/CounterStrikeSharp/commit/9a018f295b18130d0d8532e2d390256612c53496))

## What's Changed in v1.0.69
* Dynamic Hooks by [@roflmuffin](https://github.com/roflmuffin) ([8b725d4](https://github.com/mrc4tt/CounterStrikeSharp/commit/8b725d435f472b85ad3c08e0842494cd0804e921))

## What's Changed in v1.0.68
* Add methods to respawn players by [@KillStr3aK](https://github.com/KillStr3aK) ([ea35964](https://github.com/mrc4tt/CounterStrikeSharp/commit/ea3596417a14b61da075e2a98c6a334d20aae535))
* docs: Additional info admin module documentation by [@abnerfs](https://github.com/abnerfs) ([123f419](https://github.com/mrc4tt/CounterStrikeSharp/commit/123f41914ee729576ac4dbe56c699147edce7302))

## New Contributors
* [@abnerfs](https://github.com/abnerfs) made their first contribution

## What's Changed in v1.0.67
* Update TestPlugin.cs, by [@Hackmastr](https://github.com/Hackmastr) ([8f69076](https://github.com/mrc4tt/CounterStrikeSharp/commit/8f69076405a6d789c83efca2b967881e3064e446))

## New Contributors
* [@Hackmastr](https://github.com/Hackmastr) made their first contribution

## What's Changed in v1.0.66
* chore: upgrade hl2sdk, add protoc generation by [@roflmuffin](https://github.com/roflmuffin) ([44a85d1](https://github.com/mrc4tt/CounterStrikeSharp/commit/44a85d1201a66a13a48b69cbd4422b24d4d3d020))

## What's Changed in v1.0.65
* docs: update docs to use `ILogger` by [@roflmuffin](https://github.com/roflmuffin) ([20f5028](https://github.com/mrc4tt/CounterStrikeSharp/commit/20f50289ee94728cc410f3db30f61e3c7e669016))

## What's Changed in v1.0.64
* Managed Core Logging & Plugin Logging by [@roflmuffin](https://github.com/roflmuffin) ([bb5fb5d](https://github.com/mrc4tt/CounterStrikeSharp/commit/bb5fb5de729d6050edb8b5388f4e1fbeefe1c2eb))

## What's Changed in v1.0.63
* hotfix: new signatures by [@KillStr3aK](https://github.com/KillStr3aK) ([6147739](https://github.com/mrc4tt/CounterStrikeSharp/commit/6147739cfaf00f187555e64702637c4ba70e29dc))

## What's Changed in v1.0.62
* Remove required from flags in AdminData by [@zonical](https://github.com/zonical) ([3ab5893](https://github.com/mrc4tt/CounterStrikeSharp/commit/3ab5893f22e287d4418f903d1cc180006fca4664))

## What's Changed in v1.0.61
* feat: new virtual functions with wrapper methods by [@KillStr3aK](https://github.com/KillStr3aK) ([50ce09a](https://github.com/mrc4tt/CounterStrikeSharp/commit/50ce09a7b3f5a5e85a3a8985425c14a7d145aa10))

## What's Changed in v1.0.60
* Merge branch 'main' of github.com:roflmuffin/CounterStrikeSharp by [@roflmuffin](https://github.com/roflmuffin) ([9c7944e](https://github.com/mrc4tt/CounterStrikeSharp/commit/9c7944e6f18533ac6cedec56e03c81b2b5d8ef6d))
* docs: use nuget instead by [@snorux](https://github.com/snorux) ([16a1efc](https://github.com/mrc4tt/CounterStrikeSharp/commit/16a1efc0cbfd600b50ed5adef877eb9c8ff4295e))
* feat: add `FireEventToClient` native by [@roflmuffin](https://github.com/roflmuffin) ([bc71aa7](https://github.com/mrc4tt/CounterStrikeSharp/commit/bc71aa7739bd383cce9f1d7f581c00361ab6c38d))
* docs: add Admin Framework docs category by [@roflmuffin](https://github.com/roflmuffin) ([8ae85ce](https://github.com/mrc4tt/CounterStrikeSharp/commit/8ae85cedf4787b9b1359e3c104ff29ba5ca74943))

## New Contributors
* [@snorux](https://github.com/snorux) made their first contribution

## What's Changed in v1.0.59
* Admin Manager improvements by [@zonical](https://github.com/zonical) ([8e2234f](https://github.com/mrc4tt/CounterStrikeSharp/commit/8e2234ff2535abd9a68a443c6c4938cf91c9c3f0))

## What's Changed in v1.0.58
* fix: add command listener pre handlers by [@roflmuffin](https://github.com/roflmuffin) ([04e7ed6](https://github.com/mrc4tt/CounterStrikeSharp/commit/04e7ed682acb8827382103a4c991ea6ce25faf3e))

## What's Changed in v1.0.57
* feat: update schema from 17.11.23 update by [@roflmuffin](https://github.com/roflmuffin) ([15e1260](https://github.com/mrc4tt/CounterStrikeSharp/commit/15e12601462cc9a3685f1217e7deb518ac07324c))

## What's Changed in v1.0.56
* fix: chat command config prefixes by [@roflmuffin](https://github.com/roflmuffin) ([517607d](https://github.com/mrc4tt/CounterStrikeSharp/commit/517607d96242a923a15bb2768191ef0844742ad9))

## What's Changed in v1.0.55
* Update CommitSuicide offset for 17-11-2023 update by [@b0ink](https://github.com/b0ink) ([0f72631](https://github.com/mrc4tt/CounterStrikeSharp/commit/0f72631eb0966c6402a0f8fd9b6a67376c962cc3))

## New Contributors
* [@b0ink](https://github.com/b0ink) made their first contribution

## What's Changed in v1.0.54
* feat: managed coreconfig implementation by [@KillStr3aK](https://github.com/KillStr3aK) ([75fcf21](https://github.com/mrc4tt/CounterStrikeSharp/commit/75fcf21fb742c68456053b26f668ad8ceeeea059))

## What's Changed in v1.0.53
* fix: new signature for `CBaseModelEntity_SetModel` by [@KillStr3aK](https://github.com/KillStr3aK) ([0ddf6bc](https://github.com/mrc4tt/CounterStrikeSharp/commit/0ddf6bcdfaef3b5b46ff05f869020f1a22e9b336))

## What's Changed in v1.0.52
* fix: public and silent triggers (finally) by [@roflmuffin](https://github.com/roflmuffin) ([98661cd](https://github.com/mrc4tt/CounterStrikeSharp/commit/98661cd0693f70af3d8f2c81495af8f42a6d584a))

## What's Changed in v1.0.51
* feat: re-add global command listener by [@roflmuffin](https://github.com/roflmuffin) ([86a5699](https://github.com/mrc4tt/CounterStrikeSharp/commit/86a5699b40f7740f5aa075296522fbec41d53286))

## What's Changed in v1.0.50
* hotfix: wrap vfunc creation in try catch to prevent all vfuncs from erroring by [@roflmuffin](https://github.com/roflmuffin) ([414710d](https://github.com/mrc4tt/CounterStrikeSharp/commit/414710d05cedf7e7a9de44f36067bac71aca4b2d))

## What's Changed in v1.0.49
* Improved Command Handling by [@roflmuffin](https://github.com/roflmuffin) ([b09c2b6](https://github.com/mrc4tt/CounterStrikeSharp/commit/b09c2b62c840cf763951682cf07f257423743461))

## What's Changed in v1.0.48
* ci: fighting with the machines by [@roflmuffin](https://github.com/roflmuffin) ([3176051](https://github.com/mrc4tt/CounterStrikeSharp/commit/31760518edd462fb9e9b109924cd0cb833ea2f37))
* ci: remove build number from PR checks by [@roflmuffin](https://github.com/roflmuffin) ([6a160bc](https://github.com/mrc4tt/CounterStrikeSharp/commit/6a160bcc3df6c455a47f6f73934592b7589783be))

## What's Changed in v1.0.45
* ci: set fallback build number for PRs by [@roflmuffin](https://github.com/roflmuffin) ([9c8e9db](https://github.com/mrc4tt/CounterStrikeSharp/commit/9c8e9db56e1564a11b391f3c65b8953e99b24f99))
* ci: run main pipeline skipping publish on PR by [@roflmuffin](https://github.com/roflmuffin) ([e2e0eab](https://github.com/mrc4tt/CounterStrikeSharp/commit/e2e0eab87d3a5aabeeab124e495511678c9fe58d))

## What's Changed in v1.0.44
* feat: `CBaseModelEntity_SetModel` by [@KillStr3aK](https://github.com/KillStr3aK) ([43292bb](https://github.com/mrc4tt/CounterStrikeSharp/commit/43292bb1d22fda20a71cceb0f92ac0a848d4f426))

## What's Changed in v1.0.43
* hotfix: deserializer couldn't call setter by [@KillStr3aK](https://github.com/KillStr3aK) ([12c54cd](https://github.com/mrc4tt/CounterStrikeSharp/commit/12c54cd4fc01dcaf9273568d54319ba89b7fab1f))

## What's Changed in v1.0.42
* Cross platform builds by [@roflmuffin](https://github.com/roflmuffin) ([e155a70](https://github.com/mrc4tt/CounterStrikeSharp/commit/e155a70873f72521780b3ed8c4f8e5e2ba2d2d82))

## What's Changed in v1.0.41
* feat: Provide configuration standard for plugins by [@KillStr3aK](https://github.com/KillStr3aK) ([69d9b5d](https://github.com/mrc4tt/CounterStrikeSharp/commit/69d9b5d2c8297dca50a127dfecab40bc6ea56131))

## What's Changed in v1.0.32
* [Windows] feat: Windows support by [@laper32](https://github.com/laper32) ([933fdf9](https://github.com/mrc4tt/CounterStrikeSharp/commit/933fdf9d81e76199eabaf8419d7c4c5ab8f151cd))

## New Contributors
* [@laper32](https://github.com/laper32) made their first contribution

## What's Changed in v1.0.31
* `CoreConfig` implementation on the managed side by [@KillStr3aK](https://github.com/KillStr3aK) ([18e9e37](https://github.com/mrc4tt/CounterStrikeSharp/commit/18e9e37a98def699b97d6b5f1fca40b23cad0571))

## What's Changed in v1.0.30
* hotfix: con command hot reload by [@roflmuffin](https://github.com/roflmuffin) ([fe23680](https://github.com/mrc4tt/CounterStrikeSharp/commit/fe236806e1ca35f8efcbd4697aa7fdea70a3c80c))

## What's Changed in v1.0.29
* Small adjustments by [@KillStr3aK](https://github.com/KillStr3aK) ([2c4e9bc](https://github.com/mrc4tt/CounterStrikeSharp/commit/2c4e9bca42094cd6f32a11356a7bc0996387f49b))

## What's Changed in v1.0.28
* docs: add information about flags and standard flags by [@roflmuffin](https://github.com/roflmuffin) ([8f3e0c2](https://github.com/mrc4tt/CounterStrikeSharp/commit/8f3e0c226b469d57cabdb304beb57920cc64a8d8))

## What's Changed in v1.0.27
* feat: change color marshalling to ABGR (tested against render color) by [@roflmuffin](https://github.com/roflmuffin) ([5f6ccf2](https://github.com/mrc4tt/CounterStrikeSharp/commit/5f6ccf28391b88a12f7756274223b62ff843e645))
* hotfix: con command hot reload failing by [@roflmuffin](https://github.com/roflmuffin) ([6c2f567](https://github.com/mrc4tt/CounterStrikeSharp/commit/6c2f56793b9431ea556e46f7f3b60b27ad01e745))

## What's Changed in v1.0.26
* ci: I have the utmost confidence by [@roflmuffin](https://github.com/roflmuffin) ([cc7dd5c](https://github.com/mrc4tt/CounterStrikeSharp/commit/cc7dd5ca966b7a7e01a7c1ed354a9ebacefeaba6))

## What's Changed in v1.0.25
* ci: publish to api.nuget.org by [@roflmuffin](https://github.com/roflmuffin) ([ebc361b](https://github.com/mrc4tt/CounterStrikeSharp/commit/ebc361b2f84a55660afebe94ab2cfc77395aa898))

## What's Changed in v1.0.24
* ci: fix nuget source by [@roflmuffin](https://github.com/roflmuffin) ([c72eff2](https://github.com/mrc4tt/CounterStrikeSharp/commit/c72eff2546ef6b68bccf0e5ea55ce46111b277b1))

## What's Changed in v1.0.23
* ci: add package write permission by [@roflmuffin](https://github.com/roflmuffin) ([4b432e9](https://github.com/mrc4tt/CounterStrikeSharp/commit/4b432e9efc058c3f9ed8b38b3e0f7c8561190732))
* Merge remote-tracking branch 'origin/main' into main by [@roflmuffin](https://github.com/roflmuffin) ([22bbf83](https://github.com/mrc4tt/CounterStrikeSharp/commit/22bbf835c7ae019cfa5a5d8fd66796dd08c2e42e))
* ci: try publishing nuget package by [@roflmuffin](https://github.com/roflmuffin) ([092a607](https://github.com/mrc4tt/CounterStrikeSharp/commit/092a6077c3e6d8424cdefd0467a9d273e0df0a97))

## What's Changed in v1.0.22
* Update README.md by [@pedrotski](https://github.com/pedrotski) ([4430060](https://github.com/mrc4tt/CounterStrikeSharp/commit/4430060efdf4c59aee36e2ece0b4e0ce247a7c04))
* fix: prevent server crash on duplicate command registration, fixes #51 by [@roflmuffin](https://github.com/roflmuffin) ([77ea6fd](https://github.com/mrc4tt/CounterStrikeSharp/commit/77ea6fd80d11033343d981cfad7f27dffd50e8ad))

## New Contributors
* [@pedrotski](https://github.com/pedrotski) made their first contribution

## What's Changed in v1.0.20
* docs: update console command expected usage docs by [@roflmuffin](https://github.com/roflmuffin) ([f18df3d](https://github.com/mrc4tt/CounterStrikeSharp/commit/f18df3df2b1f9ec4f0555af9b435bc82316fa2aa))

## What's Changed in v1.0.19
* feat: add disabled plugins folder, and source folder for source code by [@roflmuffin](https://github.com/roflmuffin) ([4ce1ec2](https://github.com/mrc4tt/CounterStrikeSharp/commit/4ce1ec2cf5a96a0a5e3a237390c1fa763b9f90f5))
* fix: my bad merging skills by [@roflmuffin](https://github.com/roflmuffin) ([9005f3c](https://github.com/mrc4tt/CounterStrikeSharp/commit/9005f3c29cf031084eade36b61d1ba27a2797173))
* feat: change permission helper attribute to `RequiresPermissions` by [@roflmuffin](https://github.com/roflmuffin) ([b7ace42](https://github.com/mrc4tt/CounterStrikeSharp/commit/b7ace4256abc39bc7771f87bd0ccb4573b4f195a))

## What's Changed in v1.0.18
* Basic admin system framework (plus some cleanup) by [@roflmuffin](https://github.com/roflmuffin) ([b725f7f](https://github.com/mrc4tt/CounterStrikeSharp/commit/b725f7f79aa1a7d3b74429b83f13b724cd847c35))

## What's Changed in v1.0.17
* feat: implement `IEquatable<T>` for `SteamID` by [@roflmuffin](https://github.com/roflmuffin) ([cb6d86a](https://github.com/mrc4tt/CounterStrikeSharp/commit/cb6d86a54dbf75b4b170830ff66d946a272437e4))

## What's Changed in v1.0.16
* Merge branch 'main' of github.com:roflmuffin/CounterStrikeSharp into main by [@roflmuffin](https://github.com/roflmuffin) ([d4a2ae6](https://github.com/mrc4tt/CounterStrikeSharp/commit/d4a2ae68e10b27286d926a9a9edfa9f8780dcf1c))
* chore: simplify auto-copy `configs` folder by [@roflmuffin](https://github.com/roflmuffin) ([82c92f5](https://github.com/mrc4tt/CounterStrikeSharp/commit/82c92f555b0f5afaf65d05ea7bbd438d633c1e58))

## What's Changed in v1.0.15
* feat: Add Current API Version to css console command by [@switz](https://github.com/switz) ([19a0923](https://github.com/mrc4tt/CounterStrikeSharp/commit/19a0923559189ff5114f49c90e96355001b4e43c))

## New Contributors
* [@switz](https://github.com/switz) made their first contribution

## What's Changed in v1.0.14
* fix: ignore `-1` in get players, fixes, #46 by [@roflmuffin](https://github.com/roflmuffin) ([cef9758](https://github.com/mrc4tt/CounterStrikeSharp/commit/cef9758c12b995a1d06816faa0f86f1fbb178b60))

## What's Changed in v1.0.13
* hotfix: native string memory leak by [@roflmuffin](https://github.com/roflmuffin) ([0dc3581](https://github.com/mrc4tt/CounterStrikeSharp/commit/0dc35818dd6a334b8fee85e8359722cde90aaf31))

## What's Changed in v1.0.12
* feat: add `PrintToCenterHtml` to player class by [@roflmuffin](https://github.com/roflmuffin) ([a0f9d30](https://github.com/mrc4tt/CounterStrikeSharp/commit/a0f9d30753b41c0bf6e896964f299f86bc4abb74))

## What's Changed in v1.0.11
* Generate all missing schema properties by [@roflmuffin](https://github.com/roflmuffin) ([d6fe9e1](https://github.com/mrc4tt/CounterStrikeSharp/commit/d6fe9e10e183814e7d042ee1da0c1313f32a2975))

## What's Changed in v1.0.10
* Added enum for ItemDefinitionIndex by [@KillStr3aK](https://github.com/KillStr3aK) ([e1246af](https://github.com/mrc4tt/CounterStrikeSharp/commit/e1246af66a02efb4420aeba46b0a3cae044c9a63))

## What's Changed in v1.0.9
* feat: add custom schema marshalers, provide `Color` schema get/set by [@roflmuffin](https://github.com/roflmuffin) ([6b4205a](https://github.com/mrc4tt/CounterStrikeSharp/commit/6b4205a0d2af8ab8cdc293487c6ade15b7320af0))

## What's Changed in v1.0.8
* chore: retarget release zip from build/output folder by [@roflmuffin](https://github.com/roflmuffin) ([f1efc61](https://github.com/mrc4tt/CounterStrikeSharp/commit/f1efc6103d1c4ed601d69402d5e26406ae4af469))

## What's Changed in v1.0.7
* fix: cast long event params properly, fixes #35 by [@roflmuffin](https://github.com/roflmuffin) ([f6935cc](https://github.com/mrc4tt/CounterStrikeSharp/commit/f6935cc9d2b51a670b57024363d06895b29fde45))

## What's Changed in v1.0.6
* chore: zip and create releases from build artifacts (hopefully) by [@roflmuffin](https://github.com/roflmuffin) ([c492e9a](https://github.com/mrc4tt/CounterStrikeSharp/commit/c492e9abe1f6ac7a4366a41da196b8bc0604f5a7))
* feat: add `MinimumApiVersion` attribute by [@roflmuffin](https://github.com/roflmuffin) ([12a654f](https://github.com/mrc4tt/CounterStrikeSharp/commit/12a654f70a7f866137eeed5bee4c8c4270b6ef94))
* fix: bad commit by [@roflmuffin](https://github.com/roflmuffin) ([36b1d13](https://github.com/mrc4tt/CounterStrikeSharp/commit/36b1d13ec56b6c7d0317249ff30615d6a5a8fe20))
* feat: add `Utilities.GetPlayers` method which returns valid players by [@roflmuffin](https://github.com/roflmuffin) ([a029e9d](https://github.com/mrc4tt/CounterStrikeSharp/commit/a029e9df909183a8bf21bd3a6077f9b2784d7dc3))
* chore: improve build artifact naming convention by [@roflmuffin](https://github.com/roflmuffin) ([107f44a](https://github.com/mrc4tt/CounterStrikeSharp/commit/107f44a3c638e645b181377e3ac313459cf91019))
* fix: workflow permissions by [@roflmuffin](https://github.com/roflmuffin) ([503ff7e](https://github.com/mrc4tt/CounterStrikeSharp/commit/503ff7e8e68504482b5e91ba681f2ac6ec9cd418))
* Merge branch 'main' of github.com:roflmuffin/CounterStrikeSharp into main by [@roflmuffin](https://github.com/roflmuffin) ([53dafcd](https://github.com/mrc4tt/CounterStrikeSharp/commit/53dafcdbcd7f210cfdbc7507e739bd97133242e2))
* update docs about libicu / Invariant globalization by [@Apfelwurm](https://github.com/Apfelwurm) ([0fcc5ed](https://github.com/mrc4tt/CounterStrikeSharp/commit/0fcc5ed88a8cc240078b13eba0d41e8788129c9b))
* Added `HudDestination.Alert` and `CGlowProperty::m_bGlowing` by [@KillStr3aK](https://github.com/KillStr3aK) ([189d962](https://github.com/mrc4tt/CounterStrikeSharp/commit/189d9626c222d7fb115f522f7537230ce1f12a9c))
* feat: tag assembly with build number (if github actions plays nice) by [@roflmuffin](https://github.com/roflmuffin) ([9c05f68](https://github.com/mrc4tt/CounterStrikeSharp/commit/9c05f68c1d81cf3a60229fe88952ce3b128e4c5c))
* feat: add `AbsRotation` shorthand accessor property by [@roflmuffin](https://github.com/roflmuffin) ([901c26f](https://github.com/mrc4tt/CounterStrikeSharp/commit/901c26f58d7d7ebf62e823ad80f4ff5f393d2c97))
* feat: add `AbsOrigin` shorthand accessor property by [@roflmuffin](https://github.com/roflmuffin) ([ab9242c](https://github.com/mrc4tt/CounterStrikeSharp/commit/ab9242ca4c47b968d02b2dea444734fb8ac2bc72))
* Merge branch 'main' of github.com:roflmuffin/CounterStrikeSharp into main by [@roflmuffin](https://github.com/roflmuffin) ([fd1040f](https://github.com/mrc4tt/CounterStrikeSharp/commit/fd1040f77cffd200974d91592ea8d49f16f557b1))
* Change access level of BasePlugin RegisterListener / RemoveListener. Add SteamId32 property in SteamId class. by [@IKiwky](https://github.com/IKiwky) ([04c36ab](https://github.com/mrc4tt/CounterStrikeSharp/commit/04c36ababa034dc52f12a8d7e26f50d2df92a37e))
* fix: prevent crash when accessing StringValue of a non string ConVar by [@roflmuffin](https://github.com/roflmuffin) ([16c4ee2](https://github.com/mrc4tt/CounterStrikeSharp/commit/16c4ee2b3438af6cad97ae113cd4726c48628810))
* feat: handle string schema setting by [@roflmuffin](https://github.com/roflmuffin) ([43f0613](https://github.com/mrc4tt/CounterStrikeSharp/commit/43f06138616f497dffd683c97949d9a345c285d8))
* chore: remove sample command by [@roflmuffin](https://github.com/roflmuffin) ([0aaad35](https://github.com/mrc4tt/CounterStrikeSharp/commit/0aaad356e9e5659674187c72ac74ae608fa0edf5))
* fix: fixes game event creation, and setting of player indexes, fixes #19 and #20 by [@roflmuffin](https://github.com/roflmuffin) ([acea60d](https://github.com/mrc4tt/CounterStrikeSharp/commit/acea60d87ca6b0e76140749986a382b987a83955))
* feat: add `PrintToServerConsole` native that uses `ConPrint` by [@roflmuffin](https://github.com/roflmuffin) ([9ed89b4](https://github.com/mrc4tt/CounterStrikeSharp/commit/9ed89b4c0f4d8b8254fcb0bbe6a9ce61ccfca209))
* fix: add gamedata for changeteam by [@roflmuffin](https://github.com/roflmuffin) ([7efbbc6](https://github.com/mrc4tt/CounterStrikeSharp/commit/7efbbc649d3a42015082ade2df6cfa5ef02e2425))
* feat: add `ChangeTeam` offset by [@roflmuffin](https://github.com/roflmuffin) ([822115e](https://github.com/mrc4tt/CounterStrikeSharp/commit/822115eddb4dca6c482ff68726506b5e397c7902))
* feat: add CollisionGroup enum by [@roflmuffin](https://github.com/roflmuffin) ([7b9e237](https://github.com/mrc4tt/CounterStrikeSharp/commit/7b9e237feaa6e71a2646a518902eca4fc970534c))
* feat: add reading & writing of ConVars by [@roflmuffin](https://github.com/roflmuffin) ([c72fbdc](https://github.com/mrc4tt/CounterStrikeSharp/commit/c72fbdc73bebf6b31d7c5c01dfbf1538b93323c1))
* fix: update test plugin after GiveNamedItem change by [@roflmuffin](https://github.com/roflmuffin) ([3e87c16](https://github.com/mrc4tt/CounterStrikeSharp/commit/3e87c16e33153eee937ad704f1b9bfbbb04deb90))
* Modified GiveNamedItem to return created entity pointer by [@Muinez](https://github.com/Muinez) ([ddaa0b3](https://github.com/mrc4tt/CounterStrikeSharp/commit/ddaa0b3905cb7910d5e7623098f235e4534ebd90))
* Add ReplyToCommand for AddCommand / AddCommandListener by [@IKiwky](https://github.com/IKiwky) ([6df3919](https://github.com/mrc4tt/CounterStrikeSharp/commit/6df39196cfb63275b8b0a546a8bc7972344a67fe))
* 2/11 Gamedata Update by [@zonical](https://github.com/zonical) ([c01357e](https://github.com/mrc4tt/CounterStrikeSharp/commit/c01357e8006851f1f43dbf656d59e40013b92d1d))
* Implementation of 'ISource2Server hooks & functions' feature request by [@KillStr3aK](https://github.com/KillStr3aK) ([72cf5ce](https://github.com/mrc4tt/CounterStrikeSharp/commit/72cf5ce7d9255581a7b4285d87df1b2c4d7797c9))
* feat: allow multiple console command attributes for one handler by [@roflmuffin](https://github.com/roflmuffin) ([f87cfb5](https://github.com/mrc4tt/CounterStrikeSharp/commit/f87cfb5965d01089b0ee03ca2c38cf109dc52191))
* feat: generate additional unused enums by [@roflmuffin](https://github.com/roflmuffin) ([214264e](https://github.com/mrc4tt/CounterStrikeSharp/commit/214264ea1b86501e8a5043441027cbdd52245d53))
* feat: adds new optional `ModuleAuthor` and `ModuleDescription` properties for plugin authors by [@roflmuffin](https://github.com/roflmuffin) ([a223151](https://github.com/mrc4tt/CounterStrikeSharp/commit/a2231514db0299b9378d6cb0eec98db132fb4efe))
* feat: add `GetPlayerFrom` utility methods by [@roflmuffin](https://github.com/roflmuffin) ([c54eda1](https://github.com/mrc4tt/CounterStrikeSharp/commit/c54eda19679aa2db23db62881af9c7be47e1cf6f))
* feat: add ref enum support to schema, update `GameTime_t` to use float by [@roflmuffin](https://github.com/roflmuffin) ([7655c27](https://github.com/mrc4tt/CounterStrikeSharp/commit/7655c276e0abf3b3e0ecf7e57c27d26183fd12a6))
* docs: update README.md by [@roflmuffin](https://github.com/roflmuffin) ([c17d40a](https://github.com/mrc4tt/CounterStrikeSharp/commit/c17d40a82c5784587c404cbecab33e2f3f7d4f6b))
* docs: add some basic xml docs by [@roflmuffin](https://github.com/roflmuffin) ([0489bf7](https://github.com/mrc4tt/CounterStrikeSharp/commit/0489bf7baf8e1d93dc7b7b41efba4100ba546651))
* docs: fix light mode theming by [@roflmuffin](https://github.com/roflmuffin) ([b35da90](https://github.com/mrc4tt/CounterStrikeSharp/commit/b35da90b7c99181696b4647b7d7d090cea41f0aa))
* docs: add new "Referencing Players" documentation by [@roflmuffin](https://github.com/roflmuffin) ([421572b](https://github.com/mrc4tt/CounterStrikeSharp/commit/421572b8651c540f502e2e7d4008ec9d5edee371))
* fix: bad commit by [@roflmuffin](https://github.com/roflmuffin) ([5eb1c22](https://github.com/mrc4tt/CounterStrikeSharp/commit/5eb1c229d0d172745476e99a1cc32bc643701895))
* feat: adds client command listeners by [@roflmuffin](https://github.com/roflmuffin) ([c49ed8e](https://github.com/mrc4tt/CounterStrikeSharp/commit/c49ed8eafb1c1e7599da05779f515402ff1ef7e3))
* fix: only allow `css_plugins` from server console by [@roflmuffin](https://github.com/roflmuffin) ([739dcf4](https://github.com/mrc4tt/CounterStrikeSharp/commit/739dcf4da98dbf16291ef466536d2b27cfd56cdb))
* feat: add QAngle constructor by [@roflmuffin](https://github.com/roflmuffin) ([1f1ce1d](https://github.com/mrc4tt/CounterStrikeSharp/commit/1f1ce1dd3f04abc58806463f89b4d2eba973805b))
* refactor: allow reload/unload by number by [@roflmuffin](https://github.com/roflmuffin) ([0350e9b](https://github.com/mrc4tt/CounterStrikeSharp/commit/0350e9b36cde005f861c4bc071ba3d1426b44624))
* Add css, css_plugins commands. by [@zonical](https://github.com/zonical) ([1e9e7e4](https://github.com/mrc4tt/CounterStrikeSharp/commit/1e9e7e4e4bbdb5556a3340ec155f8258d2d56121))
* chore: reduce console spam, default log level to `info` by [@roflmuffin](https://github.com/roflmuffin) ([c696481](https://github.com/mrc4tt/CounterStrikeSharp/commit/c696481ea392069c276b069148990f14ed35bc51))
* feat; add teleport function by [@roflmuffin](https://github.com/roflmuffin) ([6798244](https://github.com/mrc4tt/CounterStrikeSharp/commit/6798244684dc648b6c066bcfeebb1c2a09e83417))
* feat: add `CInButtonState` to allow fetching of button status (this should really be generated) by [@roflmuffin](https://github.com/roflmuffin) ([9c9415a](https://github.com/mrc4tt/CounterStrikeSharp/commit/9c9415a6d64a90f7968edbfd8e7079716964778e))
* feat: add `AbsVelocity` to `CBaseEntity` by [@roflmuffin](https://github.com/roflmuffin) ([1a1332e](https://github.com/mrc4tt/CounterStrikeSharp/commit/1a1332e84c653c59168522473404e7cfe2586bf7))
* feat: add warcraft plugin example by [@roflmuffin](https://github.com/roflmuffin) ([78778c8](https://github.com/mrc4tt/CounterStrikeSharp/commit/78778c870e92093e75ae195dae42b8d19e8d9c05))
* chore: remove traces by [@roflmuffin](https://github.com/roflmuffin) ([7e8b329](https://github.com/mrc4tt/CounterStrikeSharp/commit/7e8b329333b6073875d63013c7f7ebb90aaa7521))
* fix: store prefixed phrase by [@roflmuffin](https://github.com/roflmuffin) ([b87abdc](https://github.com/mrc4tt/CounterStrikeSharp/commit/b87abdc50c797c8f48a07d6e66e4bd2f2c3289cb))
* chore: add chat manager tracing by [@roflmuffin](https://github.com/roflmuffin) ([3253d61](https://github.com/mrc4tt/CounterStrikeSharp/commit/3253d6104a0149159696e7fc408ed84aacf559cb))
* fix: bad references, add gun menu example by [@roflmuffin](https://github.com/roflmuffin) ([c703887](https://github.com/mrc4tt/CounterStrikeSharp/commit/c703887c3d5f5dbb0f113d53e76088118e9e183d))
* feat: add basic `ChatMenu` functionality by [@roflmuffin](https://github.com/roflmuffin) ([7794fcf](https://github.com/mrc4tt/CounterStrikeSharp/commit/7794fcf5bf07f2e69a80b4afc76cc80ac3d82ef8))
* fix: force `player_chat` event to fire by [@roflmuffin](https://github.com/roflmuffin) ([5985cc0](https://github.com/mrc4tt/CounterStrikeSharp/commit/5985cc0dcb974d9ec337707102b865a5cfa63915))
* feat: add `Post` event handler hook mode, default event handlers to post by [@roflmuffin](https://github.com/roflmuffin) ([bff8a80](https://github.com/mrc4tt/CounterStrikeSharp/commit/bff8a80bfa4a1abcf2544a595ac45c8245684099))
* feat: load offsets from gamedata.json by [@roflmuffin](https://github.com/roflmuffin) ([ac69cc5](https://github.com/mrc4tt/CounterStrikeSharp/commit/ac69cc573b21153b72f6020d82c402a1aebbf5d1))
* feat: add `UTIL_Remove` and `Remove()` on `CEntityInstance` by [@roflmuffin](https://github.com/roflmuffin) ([69c7db8](https://github.com/mrc4tt/CounterStrikeSharp/commit/69c7db83b8c4a8d3f7a3e5920da823f508278950))
* feat: add `GiveNamedItem` helper to `CCSPlayerController` by [@roflmuffin](https://github.com/roflmuffin) ([04d79c1](https://github.com/mrc4tt/CounterStrikeSharp/commit/04d79c1ae0048e763ea144ff1873172c42ae9f9c))
* feat: add SwitchTeam method to CCSPlayerController by [@roflmuffin](https://github.com/roflmuffin) ([6ae0033](https://github.com/mrc4tt/CounterStrikeSharp/commit/6ae0033018d146d8fd4b51ef9b0a927c37db2af7))
* feat: add checks for `css_` prefixed chat commands by [@roflmuffin](https://github.com/roflmuffin) ([2c50722](https://github.com/mrc4tt/CounterStrikeSharp/commit/2c50722c02cfb816297feffeadf9186191a5a4a5))
* fix: OnAuthorized hook not firing for first player by [@roflmuffin](https://github.com/roflmuffin) ([c9e4948](https://github.com/mrc4tt/CounterStrikeSharp/commit/c9e4948aa30ce91fdbfb3681fba3739035722e26))
* Merge branch 'main' of github.com:roflmuffin/CounterStrikeSharp into main by [@roflmuffin](https://github.com/roflmuffin) ([89dd15d](https://github.com/mrc4tt/CounterStrikeSharp/commit/89dd15dcceb0df0da5a395dedab75aff802e0630))
* feat: Adds Chat Triggers for Console Commands by [@roflmuffin](https://github.com/roflmuffin) ([e8903e5](https://github.com/mrc4tt/CounterStrikeSharp/commit/e8903e5590370342d984636a7f3a457a93de32bc))
* add libicu readme hint by [@Apfelwurm](https://github.com/Apfelwurm) ([cb10d9b](https://github.com/mrc4tt/CounterStrikeSharp/commit/cb10d9b45795a0365e6b8db86f1251a968049a43))
* Add license preamble by [@roflmuffin](https://github.com/roflmuffin) ([9b1a14b](https://github.com/mrc4tt/CounterStrikeSharp/commit/9b1a14bfbd893d691d44dd8e206abfa959cc3e85))
* Create ACKNOWLEDGEMENTS by [@roflmuffin](https://github.com/roflmuffin) ([adde012](https://github.com/mrc4tt/CounterStrikeSharp/commit/adde0128c6838fda5841a5544dd470fa8ba81b7e))
* fix: remove trace logs by [@roflmuffin](https://github.com/roflmuffin) ([0bee31f](https://github.com/mrc4tt/CounterStrikeSharp/commit/0bee31f7260bcf5aaf91ae020af18a5491906c49))
* Update README.md by [@roflmuffin](https://github.com/roflmuffin) ([2d97845](https://github.com/mrc4tt/CounterStrikeSharp/commit/2d978453118c08729ff1b919183872233242a69f))
* fix: `OnMapEnd` listener now fires correctly on `changelevel` by [@roflmuffin](https://github.com/roflmuffin) ([90ea024](https://github.com/mrc4tt/CounterStrikeSharp/commit/90ea02465e4506577458d454ba1600fb47471848))
* feat: add `CommitSuicide` vfunc method by [@roflmuffin](https://github.com/roflmuffin) ([369e7c6](https://github.com/mrc4tt/CounterStrikeSharp/commit/369e7c6aa9905dce03e87719ba47754a75fc2d0a))
* feat: add `Server.MaxPlayers` utility by [@roflmuffin](https://github.com/roflmuffin) ([813ed21](https://github.com/mrc4tt/CounterStrikeSharp/commit/813ed21fe141892b5bcb951f31c58edc5fbcf13c))
* Game Event Broadcast Manipulation & Cancellation by [@roflmuffin](https://github.com/roflmuffin) ([65bdd0b](https://github.com/mrc4tt/CounterStrikeSharp/commit/65bdd0b5ffd65e44be107033834bc21316a49759))
* feat: add network vector support by [@roflmuffin](https://github.com/roflmuffin) ([37b085a](https://github.com/mrc4tt/CounterStrikeSharp/commit/37b085a9f57d6a0c28966a876a979f12ce2ce0fd))
* feat: add FixedArray schema types by [@roflmuffin](https://github.com/roflmuffin) ([1e66351](https://github.com/mrc4tt/CounterStrikeSharp/commit/1e663514f65ef4bea05140e1cdea8d98c0caa8d4))
* Merge remote-tracking branch 'origin/main' into main by [@roflmuffin](https://github.com/roflmuffin) ([b22e90d](https://github.com/mrc4tt/CounterStrikeSharp/commit/b22e90d9d3393d6f654d94af49f98fb83749f221))
* Merge branch 'main' of github.com:roflmuffin/CounterStrikeSharp into main by [@roflmuffin](https://github.com/roflmuffin) ([2c9da17](https://github.com/mrc4tt/CounterStrikeSharp/commit/2c9da1711ccb1b52a7746f3d4947e7527a6f5852))
* docs: add gamedata to example folder structure by [@roflmuffin](https://github.com/roflmuffin) ([d661283](https://github.com/mrc4tt/CounterStrikeSharp/commit/d661283235db44add9d8c76868875dd95bfd354e))
* docs: fix wrong code by [@roflmuffin](https://github.com/roflmuffin) ([1dabb1d](https://github.com/mrc4tt/CounterStrikeSharp/commit/1dabb1de2d19c75dba914f8bd6e9414b4b5ed499))
* feat: add GiveNamedItem function by [@roflmuffin](https://github.com/roflmuffin) ([80ebbe7](https://github.com/mrc4tt/CounterStrikeSharp/commit/80ebbe747796f5d34b8b89686803758dca0a19cd))
* feat: add print methods by [@roflmuffin](https://github.com/roflmuffin) ([4aaadfd](https://github.com/mrc4tt/CounterStrikeSharp/commit/4aaadfd9d7f4dfce4e2ca22aca1c9a6f4f3b3af5))
* feat: add sig and offset virtual funcs up to 10 args by [@roflmuffin](https://github.com/roflmuffin) ([8b9e62a](https://github.com/mrc4tt/CounterStrikeSharp/commit/8b9e62aac127d553f62795422eba02461834afc3))
* docs: update home page by [@roflmuffin](https://github.com/roflmuffin) ([dedd69d](https://github.com/mrc4tt/CounterStrikeSharp/commit/dedd69d9234938e2beb55b33ad034f6130529042))
* docs: add basic command, game event & listener docs by [@roflmuffin](https://github.com/roflmuffin) ([fd001a8](https://github.com/mrc4tt/CounterStrikeSharp/commit/fd001a8a8b094b537d8b28aa0e0b12207f309d6d))
* chore: apply prettier to docs by [@roflmuffin](https://github.com/roflmuffin) ([bd8faec](https://github.com/mrc4tt/CounterStrikeSharp/commit/bd8faec9b098352e5803f00841c21c3eb7457d21))
* feat: update console commands to pass a nullable player controller by [@roflmuffin](https://github.com/roflmuffin) ([726c7c1](https://github.com/mrc4tt/CounterStrikeSharp/commit/726c7c15c938e34f6aa9c38104c4603081649961))
* SDK Generation Overhaul by [@roflmuffin](https://github.com/roflmuffin) ([010b0b7](https://github.com/mrc4tt/CounterStrikeSharp/commit/010b0b76db999dbb01402ac63c8a70da0913d5bf))
* Add helper function FindAllEntitiesByDesignerName by [@zonical](https://github.com/zonical) ([e345602](https://github.com/mrc4tt/CounterStrikeSharp/commit/e345602e5f66bec6ec555ed9f0ec6a2d5420f91d))
* feat: add `DesignerName` directly to `CEntityInstance` by [@roflmuffin](https://github.com/roflmuffin) ([56b120c](https://github.com/mrc4tt/CounterStrikeSharp/commit/56b120c98aee159c7c5b144f39c21f3f549a87c6))
* feat: add gamedata support, print to all example by [@roflmuffin](https://github.com/roflmuffin) ([6548894](https://github.com/mrc4tt/CounterStrikeSharp/commit/65488944f7488b6158494ebdc5223fc1699cc59d))
* feat: add `PrintToConsole` native by [@roflmuffin](https://github.com/roflmuffin) ([12aff1d](https://github.com/mrc4tt/CounterStrikeSharp/commit/12aff1d71f3eb71fc7a3ecba13f35754f6d60fd6))
* feat: improve `CHandle` type, return player from game events by [@roflmuffin](https://github.com/roflmuffin) ([7446673](https://github.com/mrc4tt/CounterStrikeSharp/commit/7446673b0fdb1ff2f11ae846d9b32f417ffd1c27))
* fix: con command crash by [@roflmuffin](https://github.com/roflmuffin) ([a2142fe](https://github.com/mrc4tt/CounterStrikeSharp/commit/a2142feedaec0f61c99d4a5ca495705284ff594c))
* fix: attempted concommand fix by [@roflmuffin](https://github.com/roflmuffin) ([6f88970](https://github.com/mrc4tt/CounterStrikeSharp/commit/6f889707616cf23acb7005bb37004da9ca44d89a))
* Merge remote-tracking branch 'origin/main' into main by [@roflmuffin](https://github.com/roflmuffin) ([67da276](https://github.com/mrc4tt/CounterStrikeSharp/commit/67da27613df86ca3d10e39d60dc978b59704d610))
* feat: add gc by [@roflmuffin](https://github.com/roflmuffin) ([f7909e5](https://github.com/mrc4tt/CounterStrikeSharp/commit/f7909e517924b83dd9d8c6f07a475c48d34959f1))
* chore: add trace logging to concommand by [@roflmuffin](https://github.com/roflmuffin) ([490f84e](https://github.com/mrc4tt/CounterStrikeSharp/commit/490f84e90bce260b7b063499e762f244fdeaf6e2))
* fix: add `FCVAR_LINKED_CONCOMMAND` flag to new commands by [@roflmuffin](https://github.com/roflmuffin) ([35dc33b](https://github.com/mrc4tt/CounterStrikeSharp/commit/35dc33b6711d24b7a4516b12ed331433786664ed))
* fix: simplify cache logic by [@roflmuffin](https://github.com/roflmuffin) ([989d768](https://github.com/mrc4tt/CounterStrikeSharp/commit/989d768504bef28d95fcfa0edfdad06c14dc0300))
* feat: add `GetSchemaOffset` method by [@roflmuffin](https://github.com/roflmuffin) ([ed0fdbb](https://github.com/mrc4tt/CounterStrikeSharp/commit/ed0fdbb490f9ff3efab87e5963756763c5a238a1))
* chore: update dependencies by [@roflmuffin](https://github.com/roflmuffin) ([76a78c6](https://github.com/mrc4tt/CounterStrikeSharp/commit/76a78c609508208147feefd066d7ab903db4be19))
* feat: add long & short support to events by [@roflmuffin](https://github.com/roflmuffin) ([d80d212](https://github.com/mrc4tt/CounterStrikeSharp/commit/d80d2128853667b626d9df52b9ee496b723e153b))
* feat: add `PointerTo` class to handle pointers by [@roflmuffin](https://github.com/roflmuffin) ([b52a58a](https://github.com/mrc4tt/CounterStrikeSharp/commit/b52a58a5454149ab8a579b84689e6507167dd905))
* chore: only build docs on doc change, only build release on code change by [@roflmuffin](https://github.com/roflmuffin) ([227ae14](https://github.com/mrc4tt/CounterStrikeSharp/commit/227ae14cb4a4d2ccdb600bfdeb0c98ea77363a13))
* Update README.md by [@roflmuffin](https://github.com/roflmuffin) ([f96edb0](https://github.com/mrc4tt/CounterStrikeSharp/commit/f96edb09efbae6cea8fb1eabd2d693c02067fe73))
* chore: update download link location by [@roflmuffin](https://github.com/roflmuffin) ([5a0bd4c](https://github.com/mrc4tt/CounterStrikeSharp/commit/5a0bd4caae2a86284366bffaccf7dd9b1682499a))
* feat: add home page by [@roflmuffin](https://github.com/roflmuffin) ([14bbc9d](https://github.com/mrc4tt/CounterStrikeSharp/commit/14bbc9d8693f18d4027002d1018bbc5961bfa820))
* fix: redirects by [@roflmuffin](https://github.com/roflmuffin) ([7bd7baf](https://github.com/mrc4tt/CounterStrikeSharp/commit/7bd7baf392f60d84e73071b0f03db0a204fab6ea))
* chore: remove feature/docs by [@roflmuffin](https://github.com/roflmuffin) ([f4bd58a](https://github.com/mrc4tt/CounterStrikeSharp/commit/f4bd58a26d84aadb4820afb546ff57f0677f31f6))
* Merge branch 'feature/docs' into main by [@roflmuffin](https://github.com/roflmuffin) ([698fed7](https://github.com/mrc4tt/CounterStrikeSharp/commit/698fed7c82525e924c4b3f28baf2264c96444def))
* feat: add docs by [@roflmuffin](https://github.com/roflmuffin) ([855ab39](https://github.com/mrc4tt/CounterStrikeSharp/commit/855ab39bff23f8b9af09d6b2288aa41b187d807b))
* feat: generate native objects as partials by [@roflmuffin](https://github.com/roflmuffin) ([d30a78a](https://github.com/mrc4tt/CounterStrikeSharp/commit/d30a78ac5b45a2826fe509a91b19afb685c4d503))
* feat: add CHandle<T> support by [@roflmuffin](https://github.com/roflmuffin) ([079c4f6](https://github.com/mrc4tt/CounterStrikeSharp/commit/079c4f68e8fbfd8c604539699a0fe94be8002a03))
* feat: add `GET_ENTITY_POINTER_FROM_HANDLE` native by [@roflmuffin](https://github.com/roflmuffin) ([46bff5a](https://github.com/mrc4tt/CounterStrikeSharp/commit/46bff5ad804ba1f16414a0f0425cf639e6e69c82))
* test: include generated files in git by [@roflmuffin](https://github.com/roflmuffin) ([6968b06](https://github.com/mrc4tt/CounterStrikeSharp/commit/6968b065b2ba625724d66f1c5812a457d2a47d52))
* feat: add uint datamapper by [@roflmuffin](https://github.com/roflmuffin) ([41b667f](https://github.com/mrc4tt/CounterStrikeSharp/commit/41b667fc60cdd23015ed61958450c68f3bde2006))
* fix: native object mapper by [@roflmuffin](https://github.com/roflmuffin) ([8b96bd1](https://github.com/mrc4tt/CounterStrikeSharp/commit/8b96bd1622ca3576f3609b9d9d0ccc2b8768e1c8))
* fix: generate native objects into core folder by [@roflmuffin](https://github.com/roflmuffin) ([ffe0de4](https://github.com/mrc4tt/CounterStrikeSharp/commit/ffe0de428dcba871274523e3b345b92a5531d8ce))
* chore: rename index to playerslot by [@roflmuffin](https://github.com/roflmuffin) ([db02241](https://github.com/mrc4tt/CounterStrikeSharp/commit/db022410be2f8798997bb962ca0dce640e0d016c))
* fix: use dotnet publish by [@roflmuffin](https://github.com/roflmuffin) ([70795bd](https://github.com/mrc4tt/CounterStrikeSharp/commit/70795bd7f463769b243e0d82be82b7ef0fe79225))
* fix: add uchar/uint8 & enum data mapper by [@roflmuffin](https://github.com/roflmuffin) ([9f554c4](https://github.com/mrc4tt/CounterStrikeSharp/commit/9f554c4584c46fd994eef5f9ac4dc566b68bff95))
* Merge remote-tracking branch 'origin/main' into main by [@roflmuffin](https://github.com/roflmuffin) ([4968722](https://github.com/mrc4tt/CounterStrikeSharp/commit/4968722d21adb373400da142069cc3dbb301de46))
* Adds Code Generated Native Objects by [@roflmuffin](https://github.com/roflmuffin) ([fbdcda1](https://github.com/mrc4tt/CounterStrikeSharp/commit/fbdcda171c26ac1fcc82500587b35d557bf86cdf))
* fix: add long support to schema retriever by [@roflmuffin](https://github.com/roflmuffin) ([7e50d81](https://github.com/mrc4tt/CounterStrikeSharp/commit/7e50d81d547f06ad47bd93f44f0408f7a7a4f664))
* Merge branch 'feature/code-generated-native-objects' into main by [@roflmuffin](https://github.com/roflmuffin) ([3876e13](https://github.com/mrc4tt/CounterStrikeSharp/commit/3876e13fb745a2f6da5feecf13bb1e0651bec9f1))
* feat: add vector support by [@roflmuffin](https://github.com/roflmuffin) ([c68e234](https://github.com/mrc4tt/CounterStrikeSharp/commit/c68e234f80de5a60627ce8695f3e30cc7b7737fe))
* feat: generate native objects from schema json file by [@roflmuffin](https://github.com/roflmuffin) ([073c269](https://github.com/mrc4tt/CounterStrikeSharp/commit/073c269271b285a7bd1448c5329fbc7eee295dab))
* feat: Add `OnEntityCreated`, `OnEntityDeleted` and `OnEntityParentChanged` listeners by [@roflmuffin](https://github.com/roflmuffin) ([dad64bf](https://github.com/mrc4tt/CounterStrikeSharp/commit/dad64bf0e577445a47edc0ff1cd398104c9dcc01))
* feat: add userid from index native by [@roflmuffin](https://github.com/roflmuffin) ([64283bf](https://github.com/mrc4tt/CounterStrikeSharp/commit/64283bf33ddccb1edc5dc47394218aea7bcccd77))
* feat: add get designer name native by [@roflmuffin](https://github.com/roflmuffin) ([3b0e0a1](https://github.com/mrc4tt/CounterStrikeSharp/commit/3b0e0a194468eec79e9b7caab6f10f95bf145780))
* feat: add `OnEntitySpawned` listener by [@roflmuffin](https://github.com/roflmuffin) ([a0a8bfe](https://github.com/mrc4tt/CounterStrikeSharp/commit/a0a8bfe5617c807ea79095e8d84a89d5925fad37))
* feat: add entity from index native by [@roflmuffin](https://github.com/roflmuffin) ([96830e0](https://github.com/mrc4tt/CounterStrikeSharp/commit/96830e023917e322454ae6055cbda4a2b461ad7c))
* Entity Manipulation/Schema System by [@roflmuffin](https://github.com/roflmuffin) ([7fffc96](https://github.com/mrc4tt/CounterStrikeSharp/commit/7fffc96412018a5740effcaa2c3a4ad54a163870))
* feat: add `OnClientAuthorized` listener & steamid class by [@roflmuffin](https://github.com/roflmuffin) ([4ccb091](https://github.com/mrc4tt/CounterStrikeSharp/commit/4ccb09148b694d0c60d5f30528dc407a7bfd4a32))
* fix: handle plugin deletion hot reload by [@roflmuffin](https://github.com/roflmuffin) ([54f3f9a](https://github.com/mrc4tt/CounterStrikeSharp/commit/54f3f9a834ae38a6071984585f2efcaee464ac50))
* feat: simplify listeners code by [@roflmuffin](https://github.com/roflmuffin) ([82495fa](https://github.com/mrc4tt/CounterStrikeSharp/commit/82495fa216fdd53239987faa75117ba26a5fb2ba))
* feat: add support for player entities in game events by [@roflmuffin](https://github.com/roflmuffin) ([c99845d](https://github.com/mrc4tt/CounterStrikeSharp/commit/c99845d5768c4340eb96ed1626aebc26206efec3))
* fix: console command player slot & case sensitivity by [@roflmuffin](https://github.com/roflmuffin) ([8164c7f](https://github.com/mrc4tt/CounterStrikeSharp/commit/8164c7fef68b23d0d1ea88d2535732efe920cb4b))
* feat: add module path/directory, cleanup example by [@roflmuffin](https://github.com/roflmuffin) ([30c6c0f](https://github.com/mrc4tt/CounterStrikeSharp/commit/30c6c0f1e1314fd042cb2f446dd07eea4c26f8e7))
* feat: add virtual function invocation via pointer or signature by [@roflmuffin](https://github.com/roflmuffin) ([1b9053f](https://github.com/mrc4tt/CounterStrikeSharp/commit/1b9053f770045563f7dae05063c1162c5f8e4ec0))
* chore: update hl2sdk, add c++17 by [@roflmuffin](https://github.com/roflmuffin) ([238408e](https://github.com/mrc4tt/CounterStrikeSharp/commit/238408e554676a0e263107766dc335fbd7e12786))
* cleanup: more .net warnings by [@roflmuffin](https://github.com/roflmuffin) ([0fe5c5c](https://github.com/mrc4tt/CounterStrikeSharp/commit/0fe5c5cb023eb6fa5f0558d616f1cfef085d0c7c))
* fix: those pesky warnings once and for all by [@roflmuffin](https://github.com/roflmuffin) ([55bc777](https://github.com/mrc4tt/CounterStrikeSharp/commit/55bc7773fcc1ad69ce3923ef7eb0b35d427110b6))
* feat: add console command attributes by [@roflmuffin](https://github.com/roflmuffin) ([0f7d11f](https://github.com/mrc4tt/CounterStrikeSharp/commit/0f7d11f4d2c6edf17e1b397434c10a132f75fdb6))
* feat: add console commands by [@roflmuffin](https://github.com/roflmuffin) ([c25c4f0](https://github.com/mrc4tt/CounterStrikeSharp/commit/c25c4f068b04efee71a9ad49bd8e76e6a85357b9))
* feat: add protobuf generation to build pipeline by [@roflmuffin](https://github.com/roflmuffin) ([849e815](https://github.com/mrc4tt/CounterStrikeSharp/commit/849e815080a1e5940510c7231e2f6cda8d99a8d0))
* chore: add protobuf compilation to build by [@roflmuffin](https://github.com/roflmuffin) ([ea2cfb9](https://github.com/mrc4tt/CounterStrikeSharp/commit/ea2cfb96a49b183c1f452884452f67fb9b17e94f))
* feat: add protobufs from GameTracking-CS2 by [@roflmuffin](https://github.com/roflmuffin) ([305fe82](https://github.com/mrc4tt/CounterStrikeSharp/commit/305fe82cc3611f10d6e5af8ae6d356b8e7869eb6))
* feat: add event support for `uint64` and `player_controller` (kind of) by [@roflmuffin](https://github.com/roflmuffin) ([1e3e72e](https://github.com/mrc4tt/CounterStrikeSharp/commit/1e3e72ed64292be28c9795345104d36cd2995c41))
* feat: fix `OnMapStart` hook by [@roflmuffin](https://github.com/roflmuffin) ([5db9c39](https://github.com/mrc4tt/CounterStrikeSharp/commit/5db9c391c84f4dc98388f098341bcdbedf3f539e))
* core: run clang-format over all files by [@roflmuffin](https://github.com/roflmuffin) ([2f4ab6e](https://github.com/mrc4tt/CounterStrikeSharp/commit/2f4ab6e0f36be01d827ded7c2e9d81415eae01f9))
* chore: update clang-tidy and clang-format by [@roflmuffin](https://github.com/roflmuffin) ([71b0961](https://github.com/mrc4tt/CounterStrikeSharp/commit/71b0961fb2c69b74bd9b35b78a4b25ae85e341fa))
* feat: add basic sig scanning native by [@roflmuffin](https://github.com/roflmuffin) ([82793c7](https://github.com/mrc4tt/CounterStrikeSharp/commit/82793c7804247b691fb34f9c587e0bae16dfe871))
* fix: improve valve interface toString by [@roflmuffin](https://github.com/roflmuffin) ([ba740e1](https://github.com/mrc4tt/CounterStrikeSharp/commit/ba740e169a7dd3acb10c08f16368d73f8b31c615))
* feat: add basic valve interfaces by [@roflmuffin](https://github.com/roflmuffin) ([ce9b07b](https://github.com/mrc4tt/CounterStrikeSharp/commit/ce9b07b185dc874b3cbcd906042f4f642ef4a023))
* fix: server command native by [@roflmuffin](https://github.com/roflmuffin) ([aeae59e](https://github.com/mrc4tt/CounterStrikeSharp/commit/aeae59e77fb7b391b82c269b1012a4b62012576e))
* feat: add initial `GetValveInterface` native by [@roflmuffin](https://github.com/roflmuffin) ([e253397](https://github.com/mrc4tt/CounterStrikeSharp/commit/e253397957772b5c8d954be1731b84832b052b8b))
* Automatic event registration refactoring by [@Muinez](https://github.com/Muinez) ([7480abc](https://github.com/mrc4tt/CounterStrikeSharp/commit/7480abc929bf6779863bc7ed93a313160420b5ab))
* feat: update game directory native, add constants/addresses namespace by [@roflmuffin](https://github.com/roflmuffin) ([312ae55](https://github.com/mrc4tt/CounterStrikeSharp/commit/312ae550c8a265f1740c51852c2d0e733b18af78))
* fix: remove boxing for set methods (thanks Muinez) by [@roflmuffin](https://github.com/roflmuffin) ([f7a1c55](https://github.com/mrc4tt/CounterStrikeSharp/commit/f7a1c5552dde15e1fc05b99e1ccb4fc4c4d9dddd))
* feat: more game event improvements, automatic registration by [@roflmuffin](https://github.com/roflmuffin) ([c1c2ec6](https://github.com/mrc4tt/CounterStrikeSharp/commit/c1c2ec6994c514029acd4997719b03e4b7a8cf7e))
* feat: add `EventNameAttribute` for enriching GameEvent types by [@roflmuffin](https://github.com/roflmuffin) ([e33330c](https://github.com/mrc4tt/CounterStrikeSharp/commit/e33330ccb58abb80c5e4b87c1ebc4056e07d2e8e))
* fix: pr-check workflow by [@roflmuffin](https://github.com/roflmuffin) ([11b074d](https://github.com/mrc4tt/CounterStrikeSharp/commit/11b074dbab1b483d6b0738f3ae917dc66d87905c))
* Merge remote-tracking branch 'origin/main' into main by [@roflmuffin](https://github.com/roflmuffin) ([a2049c0](https://github.com/mrc4tt/CounterStrikeSharp/commit/a2049c0717f93ee2abea46ed5ac5384b13e9b4e9))
* feat: improve generic typing of GameEvent by [@roflmuffin](https://github.com/roflmuffin) ([ca349d4](https://github.com/mrc4tt/CounterStrikeSharp/commit/ca349d45e76ba6eef2ce42a60aa7e0937fe162e0))
* chore: add conditional builds based on changing managed/cpp code by [@roflmuffin](https://github.com/roflmuffin) ([dac9f8d](https://github.com/mrc4tt/CounterStrikeSharp/commit/dac9f8d02206a2676957b345a3f9f7c47ba0d3ae))
* fix: order codegen items by filename by [@roflmuffin](https://github.com/roflmuffin) ([b8b2b02](https://github.com/mrc4tt/CounterStrikeSharp/commit/b8b2b02ba7694cce7f98b5bb78f36ebcd286e05e))
* Improve generated event classes by [@Muinez](https://github.com/Muinez) ([5b2855e](https://github.com/mrc4tt/CounterStrikeSharp/commit/5b2855efd1cd5b0377714436bb5547530168fdbb))
* feat: update buildkite pipeline for pull request checks by [@roflmuffin](https://github.com/roflmuffin) ([811df8e](https://github.com/mrc4tt/CounterStrikeSharp/commit/811df8ee8b22509f90374b4cde0a9385f569a67b))
* Merge remote-tracking branch 'origin/main' into main by [@roflmuffin](https://github.com/roflmuffin) ([8e3f1d1](https://github.com/mrc4tt/CounterStrikeSharp/commit/8e3f1d12108e80c2ed53ee1d7c7a94daedf9ab81))
* chore: update README.md by [@roflmuffin](https://github.com/roflmuffin) ([8ace472](https://github.com/mrc4tt/CounterStrikeSharp/commit/8ace4725feaaff7cde83085cff50a96902a264d3))
* chore: update README by [@roflmuffin](https://github.com/roflmuffin) ([427b7cd](https://github.com/mrc4tt/CounterStrikeSharp/commit/427b7cd6c94b61d85d11f61dbf9895443cd9efc3))
* fix: prioritise csgo/game events over core ones by [@roflmuffin](https://github.com/roflmuffin) ([b4cdc18](https://github.com/mrc4tt/CounterStrikeSharp/commit/b4cdc18d39ecb3bf5c161b73c758957815c12504))
* fix: name overlap of some properties by [@roflmuffin](https://github.com/roflmuffin) ([12f7959](https://github.com/mrc4tt/CounterStrikeSharp/commit/12f795948fddbe6ad386e66bbbaadd6a8a5528c7))
* chore: cleanup ci config by [@roflmuffin](https://github.com/roflmuffin) ([5be841e](https://github.com/mrc4tt/CounterStrikeSharp/commit/5be841ebfa26833f20d02e62e3580f6d25303461))
* chore: update build path for CI by [@roflmuffin](https://github.com/roflmuffin) ([895baa8](https://github.com/mrc4tt/CounterStrikeSharp/commit/895baa85e5f3cbcd940b8e010b2b3c582ab33802))
* chore: more debugging by [@roflmuffin](https://github.com/roflmuffin) ([943e47b](https://github.com/mrc4tt/CounterStrikeSharp/commit/943e47b9fd8ae39bdec22cc868490b15d7a03198))
* chore: debug gh actions by [@roflmuffin](https://github.com/roflmuffin) ([8b13ed7](https://github.com/mrc4tt/CounterStrikeSharp/commit/8b13ed781b7f80233370fdb713f3c374b98fa043))
* fix: shell command by [@roflmuffin](https://github.com/roflmuffin) ([8a5861a](https://github.com/mrc4tt/CounterStrikeSharp/commit/8a5861a25fc30635d986ad3531686d5e11976777))
* feat: try compile against steamrt sniper docker image by [@roflmuffin](https://github.com/roflmuffin) ([8a93341](https://github.com/mrc4tt/CounterStrikeSharp/commit/8a93341cae8706b3e6ed832b1391cac9d104d625))
* fix: event deregister on hot reload, add more events to sample plugin by [@roflmuffin](https://github.com/roflmuffin) ([998dbff](https://github.com/mrc4tt/CounterStrikeSharp/commit/998dbff2fb16fe01786cfff48e6ff3f331e992ef))
* feat: add initial c# game event ergonomics, jank code gen script by [@roflmuffin](https://github.com/roflmuffin) ([1ae0d21](https://github.com/mrc4tt/CounterStrikeSharp/commit/1ae0d21a3b49e73022f17f9e8ace9ac03da2882e))
* feat: make code gen more generic for future scripts by [@roflmuffin](https://github.com/roflmuffin) ([e1f4046](https://github.com/mrc4tt/CounterStrikeSharp/commit/e1f40467275c1dbbf1e57e1eb1dfcb7808b54471))
* fix: move runtime init back to plugin load by [@roflmuffin](https://github.com/roflmuffin) ([731d78b](https://github.com/mrc4tt/CounterStrikeSharp/commit/731d78bba7b90ea5ab87531d49a5022a6ea068da))
* Merge remote-tracking branch 'origin/main' into main by [@roflmuffin](https://github.com/roflmuffin) ([0988707](https://github.com/mrc4tt/CounterStrikeSharp/commit/0988707a89b01118a9a999408516cc4a48e7ba8d))
* chore: update README by [@roflmuffin](https://github.com/roflmuffin) ([f44ed9f](https://github.com/mrc4tt/CounterStrikeSharp/commit/f44ed9f36dd6e2426ca3acc8d6a231d605dfc1a6))
* chore: update roadmap on README by [@roflmuffin](https://github.com/roflmuffin) ([491d43e](https://github.com/mrc4tt/CounterStrikeSharp/commit/491d43e548b9a99a8a900237dc98522cee2982ad))
* feat: add event handler to test plugin by [@roflmuffin](https://github.com/roflmuffin) ([1a20557](https://github.com/mrc4tt/CounterStrikeSharp/commit/1a205570541f9f4d6a6bf8eaeeeaa0805eeb2ae7))
* fix: event handler deregistering by [@roflmuffin](https://github.com/roflmuffin) ([d150d68](https://github.com/mrc4tt/CounterStrikeSharp/commit/d150d6810c66d2145b3a4ad1dc620b43ae29f84f))
* feat: hook server startup, move .net initialisation to startup by [@roflmuffin](https://github.com/roflmuffin) ([6fab9d3](https://github.com/mrc4tt/CounterStrikeSharp/commit/6fab9d3fc7822ed6c4c8d4e2b49351c77fbc5497))
* feat: re-enable c# event management by [@roflmuffin](https://github.com/roflmuffin) ([3d2796d](https://github.com/mrc4tt/CounterStrikeSharp/commit/3d2796d2e0042950ddcd733db7f482dd5007cd23))
* feat: update event listener (thanks to CS2Fixes) by [@roflmuffin](https://github.com/roflmuffin) ([b677142](https://github.com/mrc4tt/CounterStrikeSharp/commit/b6771425618587ca7575e8630f00ad1413ebd6e7))
* feat: add dyncall by [@roflmuffin](https://github.com/roflmuffin) ([6a95633](https://github.com/mrc4tt/CounterStrikeSharp/commit/6a956331bf67cae0b91c07edc1f655b76fc039e7))
* feat: add funchook by [@roflmuffin](https://github.com/roflmuffin) ([0a7a85a](https://github.com/mrc4tt/CounterStrikeSharp/commit/0a7a85a9baca2d3e1d04ab753b6dbf92a29e753e))
* chore: bump hl2sdk-cs by [@roflmuffin](https://github.com/roflmuffin) ([9ce2be0](https://github.com/mrc4tt/CounterStrikeSharp/commit/9ce2be0ad460982642b8ba5b535d8c7a3c1a9ec4))
* Merge remote-tracking branch 'origin/main' into main by [@roflmuffin](https://github.com/roflmuffin) ([38f9e0f](https://github.com/mrc4tt/CounterStrikeSharp/commit/38f9e0f36689765f0904ce936bd1d6d01c3c439b))
* chore: update readme with progress by [@roflmuffin](https://github.com/roflmuffin) ([5c41923](https://github.com/mrc4tt/CounterStrikeSharp/commit/5c41923b5ea1e2709c98c1f396adc5d1ac39fd7c))
* chore: cleanup dotnet errors by [@roflmuffin](https://github.com/roflmuffin) ([1b5572a](https://github.com/mrc4tt/CounterStrikeSharp/commit/1b5572aeb42ef532ec1704d215ef576b14123e6d))
* feat: add codegen prebuild step for API by [@roflmuffin](https://github.com/roflmuffin) ([74a21ee](https://github.com/mrc4tt/CounterStrikeSharp/commit/74a21ee0a1fcdf07124ca3b2a9a5234c2cee85ad))
* cleanup: comment out non-working future code by [@roflmuffin](https://github.com/roflmuffin) ([3ff56b4](https://github.com/mrc4tt/CounterStrikeSharp/commit/3ff56b494854b5e4c1c29fc540c59977f149877e))
* fix: update player_manager events to send int slot by [@roflmuffin](https://github.com/roflmuffin) ([8291784](https://github.com/mrc4tt/CounterStrikeSharp/commit/829178471b55834c0040985a3069b8daeb496ecf))
* feat: add timer natives by [@roflmuffin](https://github.com/roflmuffin) ([397af03](https://github.com/mrc4tt/CounterStrikeSharp/commit/397af036803f846e9903db76156425facc7c1051))
* feat: add vector natives by [@roflmuffin](https://github.com/roflmuffin) ([f5db64a](https://github.com/mrc4tt/CounterStrikeSharp/commit/f5db64a433cf5b6b754665a2679032621b09d1ef))
* cleanup: disable non-working modules, delete menu code by [@roflmuffin](https://github.com/roflmuffin) ([67138a8](https://github.com/mrc4tt/CounterStrikeSharp/commit/67138a88e0bfd34fcaf6cbcd33767061ec2e4200))
* feat: add next frame task queueing, cleanup mm plugin by [@roflmuffin](https://github.com/roflmuffin) ([c3e7122](https://github.com/mrc4tt/CounterStrikeSharp/commit/c3e7122cbd7c8f1e3a1060b288ac6f0021168a8a))
* feat: add callback natives yaml by [@roflmuffin](https://github.com/roflmuffin) ([9428326](https://github.com/mrc4tt/CounterStrikeSharp/commit/9428326da88d302695c0c41f1f2b6ebbabeceb4f))
* feat: add basic native code-gen script by [@roflmuffin](https://github.com/roflmuffin) ([3455c69](https://github.com/mrc4tt/CounterStrikeSharp/commit/3455c699fa57d6ff7bd0ae9b2f63127b0b923976))
* feat: add GetArguments tuple helper by [@roflmuffin](https://github.com/roflmuffin) ([b102cea](https://github.com/mrc4tt/CounterStrikeSharp/commit/b102cea0509753d83a51fec8831b8444374ed5d3))
* fix: re-add game frame hook by [@roflmuffin](https://github.com/roflmuffin) ([f4ea4c7](https://github.com/mrc4tt/CounterStrikeSharp/commit/f4ea4c73f3ed26701fbab398fe3626e61a48c1d4))
* fix: remove event cancellation (for now) by [@roflmuffin](https://github.com/roflmuffin) ([2039edb](https://github.com/mrc4tt/CounterStrikeSharp/commit/2039edb8616e0332c29c0da49c9139f63e2f18b3))
* cleanup: remove hooks from main plugin by [@roflmuffin](https://github.com/roflmuffin) ([b4290a6](https://github.com/mrc4tt/CounterStrikeSharp/commit/b4290a631edeb810ba3e6c620336fd53d2c6a956))
* feat: add initial playermanager class by [@roflmuffin](https://github.com/roflmuffin) ([af4a6c3](https://github.com/mrc4tt/CounterStrikeSharp/commit/af4a6c353a5a424a5257bee628b14a4b636a186b))
* feat: add listener natives by [@roflmuffin](https://github.com/roflmuffin) ([05ea03b](https://github.com/mrc4tt/CounterStrikeSharp/commit/05ea03b2bf7e7f0ff09f371e71eedc09ece1ea94))
* chore: fix bad name in docs by [@roflmuffin](https://github.com/roflmuffin) ([f6a0e5f](https://github.com/mrc4tt/CounterStrikeSharp/commit/f6a0e5ffd51eb5cca2f3c65140f45f53ec9299cc))
* chore: update metamod plugin name & description by [@roflmuffin](https://github.com/roflmuffin) ([d3ac651](https://github.com/mrc4tt/CounterStrikeSharp/commit/d3ac651cdb3d01be43c467ea0737f6f8ce764720))
* chore: add example plugin README by [@roflmuffin](https://github.com/roflmuffin) ([ca756cb](https://github.com/mrc4tt/CounterStrikeSharp/commit/ca756cb188d1a953fa23ff4efa8d905e3a9acb4f))
* fix: mapname native error by [@roflmuffin](https://github.com/roflmuffin) ([5dcc841](https://github.com/mrc4tt/CounterStrikeSharp/commit/5dcc84153c62ece475d66622d56874ffa195b2d2))
* fix: update fvisiblity flag, convert to shared library by [@roflmuffin](https://github.com/roflmuffin) ([7de95be](https://github.com/mrc4tt/CounterStrikeSharp/commit/7de95be9e38f4f649f90d40c1145fd0c6d207550))
* feat: add engine natives, add engine trace shim by [@roflmuffin](https://github.com/roflmuffin) ([ca81b20](https://github.com/mrc4tt/CounterStrikeSharp/commit/ca81b20e8fa76775ac07a5dd74f1978cb2b17789))
* chore: reformat autonative.h by [@roflmuffin](https://github.com/roflmuffin) ([317aa6c](https://github.com/mrc4tt/CounterStrikeSharp/commit/317aa6c4764f32d6ad057e067b649430437d04e3))
* feat: add autonative defines by [@roflmuffin](https://github.com/roflmuffin) ([ce1e5d5](https://github.com/mrc4tt/CounterStrikeSharp/commit/ce1e5d5c90d7da9bac268092be6de5c908d7a494))
* chore: add basic install docs by [@roflmuffin](https://github.com/roflmuffin) ([9fd565d](https://github.com/mrc4tt/CounterStrikeSharp/commit/9fd565d490bba852ec15b349179e9522b5871ee6))
* chore: scaffold plugins folder in CI artifacts by [@roflmuffin](https://github.com/roflmuffin) ([5441153](https://github.com/mrc4tt/CounterStrikeSharp/commit/544115331238ffcfc9ccbc1fd964e8839abebc56))
* feat: add timer system, make trace logs visible by [@roflmuffin](https://github.com/roflmuffin) ([69dab34](https://github.com/mrc4tt/CounterStrikeSharp/commit/69dab3488ce82b0632068537187dc92a564724f8))
* chore: update readme to make it more obvious that not much works yet by [@roflmuffin](https://github.com/roflmuffin) ([dd5ec58](https://github.com/mrc4tt/CounterStrikeSharp/commit/dd5ec58d55aeda14c232475170a85b4992fefca4))
* feat: add stub event manager by [@roflmuffin](https://github.com/roflmuffin) ([c9a633e](https://github.com/mrc4tt/CounterStrikeSharp/commit/c9a633e2622c425676ae6740c85b535fa1c25e22))
* chore: use spdlogger for sample logs by [@roflmuffin](https://github.com/roflmuffin) ([caa3386](https://github.com/mrc4tt/CounterStrikeSharp/commit/caa338665e338a52da40c81b778a289face0f8b2))
* feat: add callback manager, global class by [@roflmuffin](https://github.com/roflmuffin) ([e4d4549](https://github.com/mrc4tt/CounterStrikeSharp/commit/e4d454967641ffea5d4e44e7434a6a4915a01ddd))
* feat: update test plugin by [@roflmuffin](https://github.com/roflmuffin) ([9b396ed](https://github.com/mrc4tt/CounterStrikeSharp/commit/9b396ed3c29f2db9b490615aeb657117b071b980))
* feat: add native invoke and script engine context by [@roflmuffin](https://github.com/roflmuffin) ([156fa53](https://github.com/mrc4tt/CounterStrikeSharp/commit/156fa53fae13c15724b08d53f407395ab2af8dfc))
* feat: add sample plugin by [@roflmuffin](https://github.com/roflmuffin) ([ce24058](https://github.com/mrc4tt/CounterStrikeSharp/commit/ce240586b20c166d990c098a149d58929ee16018))
* fix: re-order CI steps by [@roflmuffin](https://github.com/roflmuffin) ([7d9aa32](https://github.com/mrc4tt/CounterStrikeSharp/commit/7d9aa329fe8d43747ead6897b9a735dcbbb879f0))
* feat: add dotnet compilation to CI by [@roflmuffin](https://github.com/roflmuffin) ([25a5e43](https://github.com/mrc4tt/CounterStrikeSharp/commit/25a5e43985e99f8f13cc6b97249946f4498a1791))
* fix: url by [@roflmuffin](https://github.com/roflmuffin) ([61fddb2](https://github.com/mrc4tt/CounterStrikeSharp/commit/61fddb2360b6778373541fbeaee5018a1c5dc1f3))
* feat: add initial .net7 api by [@roflmuffin](https://github.com/roflmuffin) ([21da2b3](https://github.com/mrc4tt/CounterStrikeSharp/commit/21da2b3e26382d7dcdb4de230aabd160e00c4c36))
* feat: use .NET 7 by [@roflmuffin](https://github.com/roflmuffin) ([2fc9fb6](https://github.com/mrc4tt/CounterStrikeSharp/commit/2fc9fb60a923dfd687e55e3e056b87288501db1b))
* chore: update readme by [@roflmuffin](https://github.com/roflmuffin) ([54d1a05](https://github.com/mrc4tt/CounterStrikeSharp/commit/54d1a05108d0bb1d23e0fed35fc844fb87fc52c9))
* chore: update readme by [@roflmuffin](https://github.com/roflmuffin) ([9ccfd97](https://github.com/mrc4tt/CounterStrikeSharp/commit/9ccfd97d134571145d2fb47c4332bb2bc67a116f))
* chore: update readme by [@roflmuffin](https://github.com/roflmuffin) ([6104244](https://github.com/mrc4tt/CounterStrikeSharp/commit/6104244a4fc57b6778cad7c48060ade7534b17f7))
* feat: include additional artifact that does not include runtime by [@roflmuffin](https://github.com/roflmuffin) ([74959b6](https://github.com/mrc4tt/CounterStrikeSharp/commit/74959b6c8deb3e21c79f6679a28fe6acceec1c35))
* fix: bad path in ci by [@roflmuffin](https://github.com/roflmuffin) ([13ccd49](https://github.com/mrc4tt/CounterStrikeSharp/commit/13ccd49c00bce2a7fcbe5c5614cf21e8841ca38c))
* feat: include dotnet runtime in output artifacts by [@roflmuffin](https://github.com/roflmuffin) ([98979a3](https://github.com/mrc4tt/CounterStrikeSharp/commit/98979a35fbb4af8b88f9882d7c3ade22e98d8a33))
* fix: artifacts hash by [@roflmuffin](https://github.com/roflmuffin) ([62e959f](https://github.com/mrc4tt/CounterStrikeSharp/commit/62e959f43b67e271eaffc453b758fef581dd5739))
* fix: artifacts by [@roflmuffin](https://github.com/roflmuffin) ([e08ec35](https://github.com/mrc4tt/CounterStrikeSharp/commit/e08ec35b5a2f73bca5f8f92a1365b9fe32fc2102))
* feat: add vdf and build output directory structure by [@roflmuffin](https://github.com/roflmuffin) ([a9e79e5](https://github.com/mrc4tt/CounterStrikeSharp/commit/a9e79e57da54b035cd48bc2b37f5e476af177b1f))
* chore: remove `lib` prefix from built file by [@roflmuffin](https://github.com/roflmuffin) ([ebb2e89](https://github.com/mrc4tt/CounterStrikeSharp/commit/ebb2e8930608b5d46b521364aebc61920629e6e5))
* feat: enable dotnet host, disable .net entrypoint by [@roflmuffin](https://github.com/roflmuffin) ([0365393](https://github.com/mrc4tt/CounterStrikeSharp/commit/0365393065e4ff175b3205024095f2182ea968ba))
* feat: add spdlog by [@roflmuffin](https://github.com/roflmuffin) ([3cb2d0e](https://github.com/mrc4tt/CounterStrikeSharp/commit/3cb2d0e11253dd047b5506816051870a8bee08ae))
* feat: add initial globals and dotnet host by [@roflmuffin](https://github.com/roflmuffin) ([bdeff3f](https://github.com/mrc4tt/CounterStrikeSharp/commit/bdeff3f12cce70677b0ef4fe8b6eb9cb2a1ea5cb))
* chore: update artifact name by [@roflmuffin](https://github.com/roflmuffin) ([872c59a](https://github.com/mrc4tt/CounterStrikeSharp/commit/872c59a02903c1bc8579b145c4233abafa735f1f))
* chore: update library name by [@roflmuffin](https://github.com/roflmuffin) ([09f90dd](https://github.com/mrc4tt/CounterStrikeSharp/commit/09f90ddef47ef25ae1debaa5e62bbfa83a4e58af))
* chore: fix artifact name by [@roflmuffin](https://github.com/roflmuffin) ([79624c6](https://github.com/mrc4tt/CounterStrikeSharp/commit/79624c6c6e0ff39513eb852cd43ff955fe76a023))
* chore: upload artifacts on build by [@roflmuffin](https://github.com/roflmuffin) ([1821fe4](https://github.com/mrc4tt/CounterStrikeSharp/commit/1821fe4cf3ab1be41d6d4fac5b56c9d2f3943cb9))
* fix: add submodules to build action by [@roflmuffin](https://github.com/roflmuffin) ([fba161b](https://github.com/mrc4tt/CounterStrikeSharp/commit/fba161b5aec82dbbf41a2cb894a85ea08979d2b0))
* chore: add cmake action by [@roflmuffin](https://github.com/roflmuffin) ([82e23a0](https://github.com/mrc4tt/CounterStrikeSharp/commit/82e23a0a8293c36ba28aaf1153a3a59dd0c1164b))
* chore: add license by [@roflmuffin](https://github.com/roflmuffin) ([61993d4](https://github.com/mrc4tt/CounterStrikeSharp/commit/61993d4372bd42413d4ba5a3cdf60e6cde48873a))
* feat: add initial clang format and tidy by [@roflmuffin](https://github.com/roflmuffin) ([0a74133](https://github.com/mrc4tt/CounterStrikeSharp/commit/0a74133419bed4966a5cf8d62d38ad325c9204e4))
* feat: initial sample plugin commit by [@roflmuffin](https://github.com/roflmuffin) ([fbff445](https://github.com/mrc4tt/CounterStrikeSharp/commit/fbff4455047d02fc51a5720f7a82a6b3552902b0))
* feat: initial commit by [@roflmuffin](https://github.com/roflmuffin) ([527bcf6](https://github.com/mrc4tt/CounterStrikeSharp/commit/527bcf61386b3c45f1884b2842fb9b702393298b))

## New Contributors
* [@roflmuffin](https://github.com/roflmuffin) made their first contribution
* [@Apfelwurm](https://github.com/Apfelwurm) made their first contribution
* [@KillStr3aK](https://github.com/KillStr3aK) made their first contribution
* [@IKiwky](https://github.com/IKiwky) made their first contribution
* [@Muinez](https://github.com/Muinez) made their first contribution
* [@zonical](https://github.com/zonical) made their first contribution

<!-- generated by git-cliff -->
