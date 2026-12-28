# Milestone 3 verification

[Milestone #36](https://github.com/SEARATS/sp-sounding/issues/36) · [Implementation plan](../implementation-plan.md#milestone-3--find-a-costly-mod-and-trace-its-methods) · [Test register](planned-tests.md#recording-and-integration)

## 3.1a · Startup catalog

[#38](https://github.com/SEARATS/sp-sounding/issues/38) · [PR #179](https://github.com/SEARATS/sp-sounding/pull/179) · **0.3.1.1** · [Merge 03d83b0](https://github.com/SEARATS/sp-sounding/commit/03d83b0c01aeaf5b5884ab9a89d06606fb9b13c1)

The full verification run used `9520cb5d53b1d7ba6acd61483a6775cc400371cd`. Its tree `28139033f589ff0af2aec6b4f1c8586e5562cd3a` matches [e450a8b](https://github.com/SEARATS/sp-sounding/commit/e450a8bac2e48f18722e50982b9fb51b7bf4dc1d) after the repository history changed. The documentation head `52a9c5a` reproduced the same DLL and passed the focused suite. The final integration head `2ff9ae7` incorporated the repository link changes from #180 with unchanged source and tests.

The [offline fixture](../building.md#check-the-method-catalog) preserved separate modules with the same token, merged duplicate discoveries, and retained both targets of a shared patch. The scan ran once per successful enable and never repeated over 10,000 idle and 1,000 armed frames. The Windows recorder, client, and CLI suites and the Ubuntu client and CLI suites under WSL passed. SDK 10.0.402 built without warnings or errors. Six XML files parsed.

Both retail guests used the same package at the main menu with External Control off, a BepInEx observer, and a patch-only Anchor Chain fixture. Each reported one scan, three registrations, five entry types, four observer callbacks, both generated steps, and one prefix linked to two targets. Neither scan reported errors or reached its limit.

| Guest | Distinct bodies | Keel starter evidence |
|---|---:|---|
| Windows 11 Pro 10.0.26300 x64 | 52 | FindFile and ReadLoadOrder iterators |
| Ubuntu 26.04.1 LTS with GE-Proton11-16-x86_64 | 51 | FindFile iterator |

Both used the Windows x64 player, Sea Power 0.9.3-261116, Unity 6000.0.85.11544624, BepInEx 5.4.23.2, HarmonyX 2.9.0.0, Keel 0.9.0, and Anchor Chain library 1.3.2.0. Scripts SHA-256 was `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`.

The starter modules advertised 1.0.0 with different MVIDs. All other observed rows matched. Both guests logged the existing BepInEx Unity log-writer error. Observer output completed. The running query returned false for a registered observer and an inactive library declaration. [#39](https://github.com/SEARATS/sp-sounding/issues/39) owns the attribution check. This run established discovery only. It did not measure startup latency or frame pacing.

| Package file | SHA-256 |
|---|---|
| Sounding.dll | `6cfa16fe25201271b0f89cf4fd658b7ddd5d4e05b1896effa67e8deb635c1cc1` |
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| CLI/Windows/sounding-cli.exe | `8f12c91bd0568a77cdf3ac4d15c4e518474cef280c1dfa511711b12351c061c6` |
| CLI/Linux/sounding-cli | `eec800be088767d2773adc151ba319c238d938201e3b37c6c6610c50af410d8b` |

## 3.1b · Loader ownership

[#39](https://github.com/SEARATS/sp-sounding/issues/39) · [PR #191](https://github.com/SEARATS/sp-sounding/pull/191) · **0.3.2.1** · [Merge a378f76](https://github.com/SEARATS/sp-sounding/commit/a378f76bccee118c2bd47cf5cabf11f659b27bd8)

Tested `d192f1aab2ec5bd696b47cee29b3ca37b08d849a`. The register-only head `f69b22cb34b140cf0cf2bef634538a82389e3113` rebuilt the same DLL. SDK 10.0.402 produced no warnings or errors. Six XML files parsed. Windows recorder, client, and CLI and native Ubuntu client and CLI under WSL passed. Discovery stayed at one scan per enable over 10,000 idle and 1,000 armed frames.

The first Windows run preserved the locked original and draft, then compressed Save and Finish remained Frozen with a dirty draft and replacement error `0x80070497`. The unchanged binaries passed a full retry. A clean rebuild matched all five hashes and passed. Targeted annotation runs passed 3/3 here and 2/3 on #38, which reproduced the replacement message. Cause unknown. [#63](planned-tests.md) retains the retry and content check.

The [fixture](../building.md#check-the-method-catalog) distinguished dual aliases, conflicting claims, foreign GUIDs, and ambiguous generated bodies. It simulated prepared images with the same published leaf, GUID, version, and token but different effective MVIDs. Only the registered image supported assembly inference. Four source lookups and zero report reads. Neither rig supplied a real prepared image.

Both guests used the same package and the 3.1a player, scripts hash, Unity, BepInEx, HarmonyX, Keel, and Anchor Chain versions above. Each main-menu run with External Control off found three registrations and seven entries in one scan without errors or limits. Both separated a registered BepInEx observer from an inactive declaration despite two false running queries. Both retained two targets, assigned the local helper, and left the conflicting helper shared.

| Guest | Bodies | Keel starter 1.0.0 MVID | Report ms for Sounding and the two fixture entries |
|---|---:|---|---|
| Windows 11 Pro 10.0.26300 x64 | 54 | `d47a0677-503d-4345-aebd-8122bfa2fe6c` | 11, 10, 8 |
| Ubuntu 26.04.1 LTS with GE-Proton11-16-x86_64 | 53 | `05645cf9-e7f9-41cf-92e0-b89daf878a8f` | 19, 17, 10 |

Only the starter and its iterator rows differed. Both observers completed despite the known Unity log-writer error. Keel combines preparation and startup in its human report. Catalog milliseconds remained null. Optional structured diagnostics could bind aliases, loaded modules, prepared sources, and startup state. No private loader reads, report parsing, upstream contact, or pacing measurement.

| Package file | SHA-256 |
|---|---|
| Sounding.dll | `0dd80a7a74898ab735263d2ab9529472fbdfbfe3f1be01c5a9f4f47cf964a42f` |
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| CLI/Windows/sounding-cli.exe | `0ad0009953c78e4a0acd5c61775622e12db01221b8afaea59e93b04ebddeb6a1` |
| CLI/Linux/sounding-cli | `8c15759b25953ee075daffdbdd0ac310eb646ac93a2a2eb31d0c0b5d84b392bc` |

## 3.1c · Catalog and coverage revisions

[#40](https://github.com/SEARATS/sp-sounding/issues/40) · [PR #192](https://github.com/SEARATS/sp-sounding/pull/192) · **0.3.3.1** · [Merge 0b6afcb](https://github.com/SEARATS/sp-sounding/commit/0b6afcb36c1dc843e99ce81813a4188c8793ae63)

Tested `c734acd54c23d26b2b2c8d2cfd77999286aab86e`. The merge preserved its tree. SDK 10.0.402 produced zero warnings or errors, and six XML files parsed. Windows recorder, client, and CLI passed, as did the native Ubuntu client and CLI under WSL. One startup scan, no further scans over 10,000 idle and 1,000 armed frames, and one registry read per explicit refresh.

The [offline fixture](../building.md#check-the-method-catalog) published four scans with coverage 1/2/2/3. Two earlier calls retained 11 ticks under one owner and one target, including a call completed after the rescan. Later rows retained 3 and 5 ticks under shared ownership with both targets. Live, frozen, directory, and ZIP results agreed despite slot reuse and an empty final selection. Invalid revisions, stale bodies, uncovered slots, and writes after seal were rejected.

Both guests used the same package and the 3.1a x64 player, scripts hash, Unity, BepInEx, Keel, and Anchor Chain versions above. The build referenced HarmonyX 2.9.0.0. A main-menu observer added a second patch claim in the loaded module and requested one rescan with External Control off. Each guest had seven entries, no scan errors or limits, and the same helper key before and after refresh. One earlier call retained 11 ticks for Anchor40 on TargetB at coverage 1. One later call retained 3 shared ticks on TargetA and TargetB at coverage 2, both live and sealed.

| Guest | Bodies | Keel starter MVID |
|---|---:|---|
| Windows 11 Pro 10.0.26300 x64 | 55 | `d47a0677-503d-4345-aebd-8122bfa2fe6c` |
| Ubuntu 26.04.1 LTS with GE-Proton11-16-x86_64 | 54 | `05645cf9-e7f9-41cf-92e0-b89daf878a8f` |

Only the starter and its iterator rows differed. Both logged the existing Unity log-writer error once and completed teardown. Both restored the original bytes and Cloud preference. Spans were synthetic. Only the offline fixture reopened recordings. No automatic refresh, rescan latency, or frame pacing result. [#50](https://github.com/SEARATS/sp-sounding/issues/50) repeats the test with real probes.

| Package file | SHA-256 |
|---|---|
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| Sounding.dll | `3cb2ad185f638e989a95d6831d098c89cb90ebfbf84fb0bb22fd5f3bdf0d39d7` |
| CLI/Linux/sounding-cli | `6ecc6187884a5c6369e069833358bcbc6af2773b1d8676cdd2d1c432a3cdf23a` |
| CLI/Windows/sounding-cli.exe | `48cc700b272faac3d10b4496b41678e60db3e001ffd368747e3f428b8d64bda1` |

## 3.2a · Calibrated probe lifecycle

[#42](https://github.com/SEARATS/sp-sounding/issues/42) · [PR #193](https://github.com/SEARATS/sp-sounding/pull/193) · **0.3.4.1** · [Merge 1cb1088](https://github.com/SEARATS/sp-sounding/commit/1cb108802a5d7ebad070d054cdeb9cff45f644e4)

Tested `916b63c7abe4ae547ca434cc854cfba49e34f6c9` on `0b6afcb36c1dc843e99ce81813a4188c8793ae63`. The merge preserved tree `dad29436df81b3837ba86da2b03443eff53a1556`. SDK 10.0.402 built without warnings or errors. Six XML files parsed. Windows recorder, client, and CLI passed with 56, nine, and 12 PASS lines. Ubuntu .NET 10.0.13 under WSL passed the client and CLI with nine and 13.

The [offline dispatcher](../building.md#check-probe-coexistence) simulated registration and exercised the production callbacks. Baseline captures installed no probes. A repeated finalizer counted once. Calibration, partial installation, rollback, and cleanup faults left successful hooks independent and blocked reuse until failed detachment succeeded. A delayed exit added no calls to a new arm. The tail counted 11,000 wrappers with zero managed bytes for 10,000 warmed callback pairs. The offline reader recovered calibration. A separate local .NET Framework experiment could not load Harmony under the file-origin policy.

Both main-menu runs used the same package, Windows x64 player, Sea Power 0.9.3-261116, Unity 6000.0.85.11544624, BepInEx 5.4.23.2, HarmonyX 2.9.0.0, Keel 0.9.0, and Anchor Chain 1.3.2.0. Scripts SHA-256 was `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`. External Control stayed off. Both players ran actual detours. All 12 checks preserved peer order, results 14 and 42 including a skip, and exception identity from the body, prefix, and postfix. Aborted setup returned to Idle. A deliberate rebuild failure left three healthy targets. Each log showed that failure and the known Unity log-writer error only.

| Observation | Windows 11 Pro 10.0.26300 x64 | Ubuntu 26.04.1 LTS with GE-Proton11-16-x86_64 |
|---|---:|---:|
| Natural tail calls / updates / frame intervals | 120 / 120 / 119 | 113 / 113 / 112 |
| First arm median bare, timed, and summed span ticks | 30, 1,427, 512 | 306, 3,803, 1,761 |
| First empty span floor in ns per call | 25.00 | 85.99 |
| Floor range across five arms in ns | 25.00–32.62 | 72.31–87.65 |
| First incremental wall ns per call | 68.21 | 170.75 |
| Separate paired wall delta before / with hooks in ns | −0.21 / 64.99 | −0.21 / 154.49 |
| Calls at or below the first floor out of 66,560 | 46,484 | 21,642 |

The 10 MHz stopwatch resolves 100 ns per tick. Each side used 256 warmup calls and five batches of 2,048. The floor divides the median summed span by 2,048. Wall cost divides the difference of batch medians by 2,048. The separate control warmed two methods for 1,024 calls each and alternated order over eight pairs of 8,192. Sub-tick averages describe batches only. Durations retain the measured cost.

Stop, cancellation, tail expiry, and component disable removed Sounding's hooks and heartbeat while retaining both peers. Re-arm recorded one call, including after re-enable. Both guests exited normally with sync disabled, restored 333 profile files, 17 custom files, and 315 Steam entries each, and shut down. Cloud stayed off on Windows and returned to on for Ubuntu. The checks covered explicit hooks and diagnostic counters. No mission, retail allocation, sustained-load, or matched frame pacing measurement. [#50](https://github.com/SEARATS/sp-sounding/issues/50) retains the 3.1c replay with real probes.

| Package file | SHA-256 |
|---|---|
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| Sounding.dll | `739deb145f7a045be8bdbc51c62500df7cc786a8aec508ba431f619be7a1efed` |
| CLI/Linux/sounding-cli | `fad5cc4d0c07885924423d54684840b7b2935cf2116da41eaa6748e39e53f41b` |
| CLI/Windows/sounding-cli.exe | `a233aa194dfcd16a96d81ac2f27e63c9f03550f12627b16a7b916cbaee1dfc60` |

## 3.2b · Per-thread invocation timing

[#43](https://github.com/SEARATS/sp-sounding/issues/43) · [PR #194](https://github.com/SEARATS/sp-sounding/pull/194) · **0.3.5.2** · [Merge 7cd4707](https://github.com/SEARATS/sp-sounding/commit/7cd4707266d6a690ecd6e3c75b84e33b24d7c959)

Tested [0ef4b56](https://github.com/SEARATS/sp-sounding/commit/0ef4b56ad923511100090fee26c93167ef063cc2) on `1cb108802a5d7ebad070d054cdeb9cff45f644e4`. The merge preserved tree `f0c2bf9fc8c9c0f4eddeb72478b89b7b25746481`. The first local **0.3.5.1** test (DLL SHA-256 `1c63d9646b020064a5167b4dd187992f380c4bbf87822c9dd0843ded91f9d710`) missed both workers' last millisecond in its expectations. Clearing simulated registrations before disposal masked the assertion. Moved cleanup after disposal, included [137,138) on both workers, and added heartbeat and grouped checks. Only the corrected build was packaged.

SDK 10.0.402 built without warnings or errors. Six XML files parsed. The Windows recorder, client, and CLI logged 62, nine, and 12 passes. The native Ubuntu client and CLI on .NET 10.0.13 under WSL logged nine and 13. Windows denied the optional disposable symlink. The [offline timing fixture](../building.md#check-per-thread-timing) used simulated Harmony dispatch, production callbacks, and a 1 kHz clock. No retail run.

- A measured parent around an unmeasured intermediary and measured child gave 8/5 and 3/3 ms inclusive/self. The same method kept direct ownership at revision 1 and shared ownership at revision 2. All 45 windows matched. Actual fixture heartbeats at 100, 104, and 108 split the parent into 4/2 and 4/3 ms and the child into 2/2 and 1/1 ms. Entries were two then zero, with no whole calls. Repeated disjoint slices retained 6 ms of work and two entries without duplication.
- Recursion gave 10/7/3 ms inclusive and 1/4/3 ms self plus a 2 ms sibling. A missing middle call invalidated outer self and left a missing parent. Neither another lane nor a new generation repaired a missing relationship. Two exceptional exits preserved the thrown object, then a zero-tick call started a new root.
- Main self was 8 ms. The workers contributed 3 + 5 and 4 + 4 ms. The trace had 14 entries and completions. A separate tick oracle with seed 4302 found zero differences across 5,000 three-lane traces, 527,442 invocations, and 39,360 contributing groups.

The focused run retained 11,000 intervals and allocated zero managed bytes in 10,000 warmed callback pairs, matching 3.2a. Arming with capture setup and calibration allocated 17,693,056 bytes. Reduction of already materialized entries allocated 3,897,336 bytes (3,897,160 in the full suite). These are cumulative calling-thread allocations. No retained-heap, maximum-capacity, retail overhead, or pacing claim. [#44](https://github.com/SEARATS/sp-sounding/issues/44) owns saturation, loss, drain, and late exits. [#50](https://github.com/SEARATS/sp-sounding/issues/50) retains real-probe revision replay. Invocation persistence and caller analysis remain with [#185–#187](../design/later-milestones.md#167--method-and-caller-analysis).

| Package file | SHA-256 |
|---|---|
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| Sounding.dll | `56edc9866503b1cfe31adc13cd866bc50112ee9d0775c35c1bff46470be4d733` |
| CLI/Linux/sounding-cli | `f879d9246982c5c1a0d328bca8a1d48eef0ed4c680ac2e4fec1a35449d059972` |
| CLI/Windows/sounding-cli.exe | `eb5a7e0f7184c3e5860692a692c8fc179497f06815cd47333c9d19497b0abf51` |

## 3.2c · Detail limits and late exits

[#44](https://github.com/SEARATS/sp-sounding/issues/44) · [PR #195](https://github.com/SEARATS/sp-sounding/pull/195) · **0.3.6.2** · [Merge 28f6b14](https://github.com/SEARATS/sp-sounding/commit/28f6b14ae5d24e66fb9698eeed09c9eb5625f838)

Tested [288a63d](https://github.com/SEARATS/sp-sounding/commit/288a63d7fcc4703ae7cb5f666e3d7fb8a64b2ca3) on `7cd4707266d6a690ecd6e3c75b84e33b24d7c959`. The merge preserved tree `0bb821f85ad5c433a240edd87c49a2d1dbf40921`. Local **0.3.6.1** passed the [focused checks](../building.md#check-detail-limits-and-late-exits) with DLL SHA-256 `26bf69c3e0492bb3d34bb540e610878a728c2bb92656ed0501754883b5a824b8`. Added concurrent wrap coverage for **0.3.6.2**, the only packaged build. Five development runs and both committed runs agreed on counts. SDK 10.0.402 produced zero warnings or errors. Six XML files parsed. Windows recorder, client, and CLI logged 68, nine, and 12 passes. Windows denied the optional disposable symlink. Native Ubuntu .NET 10.0.13 under WSL logged nine client and 13 CLI passes.

- Of 262,150 calls, four overwrote completed slots, one hit a live reservation, and one descendant was suppressed. All 262,144 retained calls had inclusive durations. Only 262,143 had valid self durations. The damaged parent lost self time, 262,142 of its children survived, the overwritten ancestor stayed missing, and the next root was valid.
- At depth 66 with 32 additional workers after main, 32 lanes and 64 levels retained 96 of 99 calls with 95 valid self durations. One thread drop, one depth drop, and one suppressed descendant preceded recovery. Eight concurrent writers pinned roots through two wraps. 524,296 calls reconciled to 262,144 unique records, 262,136 overwrites, and 16 drops without a torn observation.
- Stop closed admission and drained for 10 ms. Two nested worker calls remained truncated. One returned during Frozen. After Finish and re-arm, the outer call threw the original exception while the new root occupied lane zero. The old review and 23,303 serialized bytes stayed identical. Two new calls gave 8/5 and 3/3 inclusive/self ticks, 11 counter ticks, and no losses. A finalizer paused inside the clock could write to neither generation. A separate held writer deferred Frozen and barred new writes until release. The next update published once.

The 16 MiB pool holds 262,144 × 64 bytes, plus 32,768 bytes of stack elements outside it. As in 3.2b, 10,000 warmed callback pairs allocated zero managed bytes. Filling from slot four also allocated zero. Explicit arm with calibration rose from 17,693,056 to 18,954,832 bytes. Reducing 11,000 materialized entries rose from 3,897,336 to 4,117,344 bytes. Full-pool read and reduction over one interval allocated 143,625,744 bytes focused and 143,625,840 in the suite. These are cumulative fixture-thread allocations outside callbacks. Retained heap and retail allocation remain unmeasured.

One main-menu launch per guest with External Control off used Sea Power 0.9.3-261116, the Windows x64 player, Unity 6000.0.85.11544624, BepInEx 5.4.23.2, HarmonyX 2.9.0.0, Keel 0.9.0, and Anchor Chain 1.3.2.0. Scripts SHA-256 `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`. Both matched saturation, ancestry loss, stack and lane limits, and recovery. Both preserved the frozen review, published ZIP, exception identity, new stack, and 262,255 peer callbacks. Both returned to Idle without hooks or heartbeat. Only the known Unity log-writer error appeared.

| Retail guest | 262,141 fill calls at 10 MHz | New parent + child ticks | Strictly validated ZIP SHA-256 |
|---|---|---|---|
| Windows 11 Pro 10.0.26300 | 501,386 ticks, 5,228,327 calls/s | 11,636 + 48 = 11,684 | `87cfe81ba34b9392b4010644ee463c2a03915e03e5b0ab56e31376c1cb374b08` |
| Ubuntu 26.04.1 LTS, GE-Proton11-16-x86_64 | 805,867 ticks, 3,252,906 calls/s | 22,505 + 57 = 22,562 | `f097afa9d6ae0c380b15e8f32cb8235326bf9bc61fc7ed5537fc6bb542ad6ba3` |

Both ZIPs carry calibration. Invocation history stays in memory. The fill rates cover one method with one peer. No sustained overhead or pacing claim. [#48](https://github.com/SEARATS/sp-sounding/issues/48) retains batch coverage, [#52](https://github.com/SEARATS/sp-sounding/issues/52) retains maximum-instrumentation writes, [#50](https://github.com/SEARATS/sp-sounding/issues/50) retains real-probe revision replay, and [#185–#187](../design/later-milestones.md#167--method-and-caller-analysis) retain persistence and analysis.

| Package file | SHA-256 |
|---|---|
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| Sounding.dll | `dceb031ca1d7983a455cae5621dec99e3b5e9501839f1b2e1edf7ff1dce985d5` |
| CLI/Linux/sounding-cli | `bcda71a6de0a0c3712ddf4ae0bc1b4825704b1e3ae38e70fcb26a85c558fc08e` |
| CLI/Windows/sounding-cli.exe | `41bc5630d38f8e5fd840c316da00e34ca7b3e4fc85613873fe4619237f8db851` |

## 3.2d · Long-phase percentile study

[#115](https://github.com/SEARATS/sp-sounding/issues/115) · [PR #196](https://github.com/SEARATS/sp-sounding/pull/196) · **0.3.7.1** · [Merge 12b4c6c](https://github.com/SEARATS/sp-sounding/commit/12b4c6ca53cfe54aacec5e179e5ce372ab897d59)

One package built at `a3967b4cf899cdef511c7a7ef431fbca78095f13` from base `28f6b14ae5d24e66fb9698eeed09c9eb5625f838`. A real segment corrected the fixture's nullable warning at `1e03c9a`. A standalone run exposed a first-use allocation. Timer initialization alone did not resolve it. At `6e82a2b3bd2e0e01dc04858b0bc096ada012b6bf`, the fixture recorded warm-up separately and retained the strict allocation check on each measured pass. Three fresh processes reported 24 bytes in the first baseline warm-up and zero in the measured loops. The final [tested head](https://github.com/SEARATS/sp-sounding/commit/241912967054ebf6502310934b6a5ac3ac175bd5) changed only documentation and the merge preserved tree `f6beca1579c6f7e3c1ba9e2716742b0102f0ad3a`. Product files stayed identical after packaging.

Release SDK 10.0.402, six parsed XML files, zero warnings or errors after the fixture correction, 69 recorder, nine Windows client, and 12 Windows CLI passes. Optional Windows symlink creation was denied. Native Ubuntu .NET 10.0.13 under WSL produced nine client and 13 CLI passes. All 1,261 relative links passed. [PR #196](https://github.com/SEARATS/sp-sounding/pull/196) records the commands and exact results.

The production reducer agreed with exact sorting of 32,768 samples. An independent calculation verified the exact full and 4,096-frame retained ranks and all 12 signed errors offline and on both guests. Each group is p50 / p95 / p99 in µs.

| Input | Exact full | Retained | Error at 1 ms | Error at 0.25 ms |
|---|---|---|---|---|
| Steady | 16543 / 17315 / 17383 | 12050 / 12096 / 12100 | −43 / +185 / +117 | +82 / +60 / −8 |
| Hitch-heavy | 16631 / 81308 / 193995 | 12050 / 12096 / 12100 | −131 / +192 / −495 | −6 / +67 / −120 |

A separate boundary check placed 255.999 ms inside the last finite bin and withheld the midpoint at 256 ms. At 256 exclusive rows the counter storage cost was 526,336 or 2,099,200 bytes. The flat .NET table including the capture row allocated 528,416 or 2,107,424 bytes. Nine alternating pairs of 262,144 updates per variant compared two baseline frame totals against the same work plus one lookup and two histogram increments. Cells show median baseline / candidate / paired difference in ns per frame.

| Input and width | Windows .NET | Windows 11 Pro 10.0.26300 | Ubuntu 26.04.1 LTS, GE-Proton11-16-x86_64 |
|---|---|---|---|
| Steady 1 ms | 3.51 / 5.80 / +2.26 | 37.09 / 39.42 / +2.47 | 38.17 / 41.46 / +1.90 |
| Steady 0.25 ms | 3.45 / 5.73 / +2.25 | 37.40 / 39.76 / +2.83 | 37.40 / 45.59 / +5.10 |
| Hitch-heavy 1 ms | 5.63 / 9.60 / +4.05 | 38.11 / 40.37 / +2.12 | 38.73 / 42.19 / +2.86 |
| Hitch-heavy 0.25 ms | 3.54 / 5.79 / +2.27 | 38.11 / 40.20 / +2.27 | 38.70 / 42.66 / +4.14 |

One main-menu launch per guest used Sea Power 0.9.3-261116, the Windows x64 player, Unity 6000.0.85.11544624, BepInEx 5.4.23.2, HarmonyX 2.9.0.0, and Keel 0.9.0. Scripts SHA-256 was `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`. Observer SHA-256 was `707c170dcc5b0b2bfd8a5015fa98978bee61c7234333a86e206f56fa102ffae6`. Both matched rank scope, counts, and errors. Only the known Unity log-writer error appeared. **Retail allocation was unavailable** because both guests' counters read zero even during array allocation. Individual retail timing deltas spanned −6.22 to +11.83 ns/frame. The synthetic menu runs exclude setup, queries, descendant rollups, snapshots, persistence, mission load, sustained overhead, and game pacing. Original inventories and sync preferences were restored and both guests were shut down normally.

**Decision.** Keep the existing exact reporting and label the actual retained window and sample count when full-phase ranks are unavailable. Both histogram layouts lose a finite estimate at overflow, and the narrower layout costs roughly four times as much storage. [Decision and labeling rules](../design/later-milestones.md#long-phase-percentile-decision)

| Package file | SHA-256 |
|---|---|
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| Sounding.dll | `70af3c606d030d35c24ec8bf0474dc6501e5e6dddb72b3cf6dc9e95a2a39e93c` |
| CLI/Linux/sounding-cli | `c2f5278b825ecb055a7da9c79aa4ddbb152b7e9118a7a2f496fc423b95f1d800` |
| CLI/Windows/sounding-cli.exe | `b83a262aa6b8ff74daac6b68a1f7855e800554d10cc98c17364fc3d915178af8` |

## 3.3a · Deterministic broad discovery

[#46](https://github.com/SEARATS/sp-sounding/issues/46) · [PR #197](https://github.com/SEARATS/sp-sounding/pull/197) · **0.3.8.1** · [Merge d833df6](https://github.com/SEARATS/sp-sounding/commit/d833df66b55d05695771e5aeb01eafab90de2d2a)

Base `12b4c6ca53cfe54aacec5e179e5ce372ab897d59`. The first product compile at `df4d4c6` caught C# 9 syntax in the C# 8 plugin and produced no package. The successful package used revision `0379e298cd83c50189e1d754c4e736688e35b1be` and tree `e39ecc33b2a6dc3c397c9956c4c8a377889989e4`. The final head `cb6bd1fe2ff8838c64e7c19e968c3b8b0b7e58b2` changed two Markdown files after packaging. The merge preserved its tree `c2225af7ac7b7d05b1ebc1f2214372e4dafbc66c`.

The [broad discovery fixture](../building.md#check-broad-discovery) preserved round order and membership over 100 shuffles at budgets 0, 2, 6, and 256. At the cap it counted 257 eligible bodies, 256 attempts, one budget exclusion, one failed installation, 255 installed probes, two observed probes including one truncated entry, and 253 installed probes with zero calls. It retained zero-eligible groups and the original plan through rescan, skipped calibration for an empty plan, and left no hooks after Stop or Cancel. A late exit preserved the frozen result. Baseline and candidate each allocated zero bytes over 10,000 warmed wrapper pairs.

SDK 10.0.402 built and packaged with zero warnings or errors. Six XML files parsed. Windows recorder, client, and CLI suites recorded 71, nine, and 12 passes. Ubuntu .NET 10.0.13 under WSL recorded nine client and 13 CLI passes. Both standalone tools and the package assembly reported 0.3.8.1. The staged and Release DLLs matched. Final documentation passed 1,269 relative link checks and the cumulative whitespace check. The probes used simulated dispatch. Real detours, broad Arm cost, retail display, and game pacing were outside this offline verification. [Commands and exact results](https://github.com/SEARATS/sp-sounding/pull/197#verification)

| Package file | SHA-256 |
|---|---|
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| Sounding.dll | `82af796cdb5b7078cd1e9459d8b582dcdf05c93630a12063b6d7496bca1c83b1` |
| CLI/Linux/sounding-cli | `41e058c111f3070170c7602afc755300acac3836be98743a385bb03d215eafb1` |
| CLI/Windows/sounding-cli.exe | `3a68c7eabcf5f8a20cc49d36c8185a6d6ea6d8af91b123f868d36bcbeea45cf2` |


## 3.3b · Focused next-run preset

[#47](https://github.com/SEARATS/sp-sounding/issues/47) · [PR #198](https://github.com/SEARATS/sp-sounding/pull/198) · **0.3.9.1** · [Merge a1efaac](https://github.com/SEARATS/sp-sounding/commit/a1efaacd32c35e37fc2e1c8f274480fb417dfcb1)

Base `d833df66b55d05695771e5aeb01eafab90de2d2a`. The accepted package was built at `397911973ba8075421c896c7e68251ab7c333977` (tree `3313e556b385fd975df931d8d7b693b50190a692`). The reviewed head `7ac0a8be262a4da46c0317a7f6acc68389416e8b` changed three Markdown files after packaging.

The local helper used isolated output and equivalent Release DLL invocations. SDK 10.0.402 built with zero warnings or errors and parsed six generated XML files. Windows reported 72 recorder, nine client, and 12 CLI passes. The first Windows CLI run hit a sharing violation opening the synthetic control request. The unchanged binaries passed the full suite on retry. Native Ubuntu .NET 10.0.13 under WSL reported nine client and 13 CLI passes. Both packaged standalone tools and the matching plugin and Release assemblies reported 0.3.9.1. The final documentation passed 1,278 relative links across 32 Markdown files and the cumulative whitespace check.

```text
PASS focused next-run: 2 matched, 1 installed, 1 failed, 2 stale after module change; pinned checkpoint manifest and reopened finals
```

The fixture saved and reloaded two keys. It rejected a foreign GUID and duplicate selection, failed one selected installation, and verified the actual subset in the checkpoint manifest and reopened final after rescan. A second image reused the original tokens with a different effective MVID. It left both keys stale and the next Arm performed zero calibration or probe installs. The fixture exercised simulated Harmony dispatch. The retail witness below exercised real callback detours.

| Package file | SHA-256 |
|---|---|
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| Sounding.dll | `6cce2dffa15e1c0752820fa15cfb8f0f8863ad8c14dc5c68a595ee1699bcd83e` |
| CLI/Linux/sounding-cli | `b0c0e9d4ae0e6df95bfbc258512851abc16108ec36129a3b8aac0011a5122eaf` |
| CLI/Windows/sounding-cli.exe | `1619c3b5d2e08b9fa393be51954370e55eedc9b3cfab15d60df3d2dfb20d2030` |

Used the same package serially on Windows 11 Pro 10.0.26300 and Ubuntu 26.04.1 LTS with GE-Proton11-16-x86_64. Both ran the Windows x64 Sea Power 0.9.3-261116 player, Unity 6000.0.85.11544624, BepInEx 5.4.23.2, HarmonyX 2.9.0.0, and Keel 0.9.0. Game scripts SHA-256 was `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`.

With External Control off and only the main menu open, the first process saved `local.test.focus47` and `06000003` under effective MVID `895ef925-f531-49d8-a110-e0753d66b5eb`. The second process verified one exact match, armed the normal manual recorder path, and exported after four seconds of real `LateUpdate` calls. In the third process, the witness image changed to MVID `f633579f-399b-4bde-b383-29825eecbaa5`, with the same GUID, signature, and token. The preview showed the key as stale and the new key as a current candidate. The published manifest kept the saved request and an empty installed subset. The preset file stayed byte-identical through all three runs on each guest. The original and changed witness DLL hashes were `376c9fe7d0acf9149ea498d82a0f16bb76d544e1c2fdcd12f0b2a7be0ebf5094` and `af73e44a7b8b136a4357ccaa6a0b2d1cdfe6e556f03e2d15055987a5262559c6`.

Each guest’s native packaged CLI ran `sounding-cli validate --path CAPTURE.zip --strict --json` successfully on both finals. Independent manifest checks compared the preset, log, and exported key sets. The preset SHA-256 was `bcab0ea7dcac098f8f5ba067ce91e16d4591a3d88c53c971bd598618a851a685` on both guests.

| Guest | Image | Frames | Observed callback entries | Installed keys | ZIP SHA-256 |
|---|---|---:|---:|---|---|
| Windows | Original | 234 | 235 | `06000003` | `5ed34f24f7bd3cb4810269c5d84359d59e1045e6bd4f8b0d5c8449d2a6a49096` |
| Windows | Changed | 234 | 0 | Empty | `2c70bedd13e7cd5228b82e9e90aa53312eac5965d7b39689e09c1e6b887e6434` |
| Ubuntu/Proton | Original | 227 | 228 | `06000003` | `937f51b505141c35222f71f4f2ddd266aecc5340f58b36c7291369693c06c99b` |
| Ubuntu/Proton | Changed | 162 | 0 | Empty | `93f28a35d952342660b3cf743ba8e38f7afde6d1adcc7982920c1a015a6eebf4` |

The changed-image Proton run froze on a hitch before the witness requested Stop. Export from the Sounding panel then published the same frozen `TailElapsed` capture. Both guests logged the known BepInEx Unity log-writer error. The retail scenario covers startup, real detours, and final export in the main menu. Checkpoint membership and a deliberately failed installation were verified offline. Game pacing and sustained workload overhead were unmeasured.

Steam Cloud was disabled for all six launches and exits. Original settings, 333 profile files, 17 custom content files, and 315 Steam entries matched on each guest after restoration. Windows retained its original off setting. Ubuntu returned to its original on setting and reported current sync. Both guests shut down normally after transfer verification and scratch cleanup. [Commands and exact results](https://github.com/SEARATS/sp-sounding/pull/198#verification)

## 3.3c · Reproducible whole-mod batches

[#48](https://github.com/SEARATS/sp-sounding/issues/48) · [PR #199](https://github.com/SEARATS/sp-sounding/pull/199) · **0.3.10.1** · [Merge 5592807](https://github.com/SEARATS/sp-sounding/commit/5592807f762c7b7adf23b3e10f51af27427c5283)

Base `a1efaacd32c35e37fc2e1c8f274480fb417dfcb1`. The package was built at the reviewed head `72fb9c8b8e706d1115623d78f8f086538d7b6f4a`. The merge preserved tree `6593423882a1d69d32fd0d57452c645f66f01d35`. The `Sounding.dll` SHA-256 was `0db1d30abce440947803a1653a4e2563c714d074426ec0a61364826d3c459a83`. The first Windows recorder pass encountered a preset replacement error. The unchanged build passed all 73 recorder checks on retry and both selection fixtures independently. [Commands, package hashes, and exact results](https://github.com/SEARATS/sp-sounding/pull/199#verification)

The [offline fixture](../building.md#check-whole-mod-batches) verified stable order and disjoint membership across 100 catalog shuffles. It covered all 300 eligible definitions across two effective modules, including reused tokens, in batches of 256 and 44. The fixture induced one failure per batch. Checkpoints and reopened finals retained the exact requested, installed, and failed identities, with 255 and 43 successful installs and independent totals of 3 and 7 frames. Each batch retired its hooks before re-arm.

The same package ran on Windows 11 Pro 10.0.26300 and Ubuntu 26.04.1 LTS with GE-Proton11-16-x86_64. Both used the Windows x64 Sea Power 0.9.3-261116 player, BepInEx 5.4.23.2, HarmonyX 2.9.0.0, and Keel 0.9.0. Fresh processes previewed matching presets, armed through the ordinary manual path in the main menu, and published schema 2.2 finals. Both packaged CLIs accepted their two finals with `validate --strict --json`.

| Configuration | Batch | Requested / installed / failed / observed | Frames | Final ZIP SHA-256 |
|---|---:|---|---:|---|
| Windows | 1 | 256 / 256 / 0 / 256 | 96 | `25eb42b6633cc5883fd6a9fd7be0b8d73896bdd5081699cffb2fd9c2928a2ad1` |
| Windows | 2 | 44 / 44 / 0 / 44 | 144 | `873b69bfd18a028d775645aefec6abbba0f7058d8ccbe37fdb443eee69acbe25` |
| Ubuntu/Proton | 1 | 256 / 256 / 0 / 256 | 96 | `afea5547d48f813b0cb1bd1538164cf14f298945a1111ac9b7da88804efd5ca2` |
| Ubuntu/Proton | 2 | 44 / 44 / 0 / 44 | 144 | `82cf46a8140c6fb1f2689b77f327eee1ed09e82c937931a384333ff946309872` |

For [#52](https://github.com/SEARATS/sp-sounding/issues/52), each platform recorded 24,832 and 6,379 admitted entries in the two batches. The retained `artifacts/task-48/windows-coverage.csv` and `artifacts/task-48/linux-coverage.csv` give all 300 ordered keys, install outcomes, call counts, and per-batch frame totals. Both files have SHA-256 `aa4497571afcc24353220ce4a987e9ef925955622c313b99d15ac5d9d7bde111`. Use them with #44's capacity and truncation evidence for the separate §166 stress run. The retail evidence covers real detours during short main-menu captures. Deliberate failures and checkpoint membership were exercised offline. Sustained overhead, game pacing, and maximum-instrumentation I/O remain unmeasured here. [Membership, presets, and coverage](https://github.com/SEARATS/sp-sounding/pull/199#coverage-for-52)

### Phase 3.3 acceptance

The combined evidence meets [#45](https://github.com/SEARATS/sp-sounding/issues/45) at the supported 256-probe cap. Broad discovery repeats stable one-per-mod rounds and reports distinct exclusion, failure, and zero-call outcomes. Focused presets preserve exact identity through restart and report stale keys after a binary change. Whole-mod batches cover the eligible fixture methods once, with each capture recording its own actual subset and frame total. [#116](https://github.com/SEARATS/sp-sounding/issues/116) inherits the [phase-entry Keel controls finding](../design/later-milestones.md#phase-33-entry-finding).

## 3.3.1a · Keel controls assessment

[#116](https://github.com/SEARATS/sp-sounding/issues/116) · [PR #201](https://github.com/SEARATS/sp-sounding/pull/201) · **0.3.11.1** · [Merge 95c825d](https://github.com/SEARATS/sp-sounding/commit/95c825d17ce4da7b164947c16dfb3ca850e6acd9)

The tested revision was `f7116070e410fbf0ff22d8c8ea2cfa0bb3a846bf`. Only documentation changed through head `9c1820174d8699c93fccb9d8960c68f2f38685a2`. Keel 0.9.0 exposed startup and report state but no public widgets. [The original decision](../design/later-milestones.md#331a-decision--keep-noesis) retained the existing Noesis UI. These results cover the five-file package without Controls.

All 73 Windows recorder checks passed. Client and CLI checks passed on Windows and Ubuntu under WSL. The [controlled comparison](../building.md#check-the-capture-view-model) recorded 39 updates and zero warmed bytes in all 12 pairs with tiered compilation off. Both builds intermittently counted 6,192 bytes with default settings.

Windows 11 Pro 10.0.26300 and Ubuntu 26.04.1 LTS with GE-Proton11-16-x86_64 ran the same package on Sea Power 0.9.3-261116 x64 with Keel 0.9.0, BepInEx 5.4.23.2, and HarmonyX 2.9.0.0. With neither optional UI mod and External Control off, Ctrl+Shift+F9 opened Capture at the main menu. Hiding the panel left the overlay visible, and reopening restored Phases. Both runs logged the existing Unity log-writer error and exited normally. This check did not measure game pacing or window transfer.

| Package file | SHA-256 |
|---|---|
| Sounding.dll | `5230fb9d987378bcb48a5b9536b62ccb9c3ed69aafe9163a032e06bb601f9a0a` |
| _info.ini | `79b4e7d07205cf148664196bcbb836e91b01ec42178aae253706060f4cdaec15` |
| LICENSE.txt | `09838f8811f1d573daaf71a9ca579061a0371b876922a32b920e921bd6690012` |
| CLI/Linux/sounding-cli | `fb47d13c2fe0fddf759a97910c661499f91e96dfa6b8b7868bc2e00b7143418f` |
| CLI/Windows/sounding-cli.exe | `37312b8d6ce98d15d7e4a284a742f2423713e317a271b9a2b34e3c5eeb1d22dc` |

## 3.3.1a.1 · Controls qualification

[#202](https://github.com/SEARATS/sp-sounding/issues/202) · [PR #204](https://github.com/SEARATS/sp-sounding/pull/204) · [Reviewed head 37ed2dc](https://github.com/SEARATS/sp-sounding/commit/37ed2dcf3c3fcecf55f247b8ce436939162f3a0f) · [Merge a54317e](https://github.com/SEARATS/sp-sounding/commit/a54317e00f2207002608f830ad97e106f6b9442d)

**Original qualification.** The isolated **0.3.12.1** build used base `c075a11`, a startup guard, and one Hide button from the unchanged sp-controls v0.4.0 DLL. Introducing Controls increased median package startup to [28.91–37.85 times the direct baseline](../design/later-milestones.md#using-sp-controls-in-sounding). The selected **0.3.12.2** five-file package reproduced at the reviewed head. Keel 0.9.0 remains the only separately required mod. [PR #205](https://github.com/SEARATS/sp-sounding/pull/205) confirmed permission to use and redistribute the DLL.

The original Release build, package checks, and fixtures for the recorder, client, and CLI passed, including standalone CLIs on Windows and Linux. Keel fixtures covered version selection, inactive dependencies, and failure handling. Late startup failures remain a limitation. The original tests covered 17 launches per platform. In both duplicate orders, Keel selected one image, the second mod applied its settings once, and Hide preserved the selected tab on reopening. All 132 exports passed ZIP checks. Both direct and bundled builds showed slow feedback. See #204 for per-file hashes, timings, and probe coverage.

| File | SHA-256 |
|---|---|
| Trial Sounding.dll | `825e6a227fdfd1eff00f0447cbed484edcfbbc6fbe5cdb54d2a48bb38415921e` |
| Released Controls.dll | `3d24a34a08ab0688f711721a533708c248095b29f065def8d4800e93283bf15f` |
| Selected Sounding.dll | `4f0ea9a87c4832e1f322068811d2a612ecec7d41ac41317b18b0508315631758` |

### When another mod loads Controls first

On 19 December 2026 we repeated the [preview measurements](recording-checks.md#measuring-the-preview-ui) with the same [0.3.11.1 direct baseline](#331a--keel-controls-assessment) and 0.3.12.1 trial. The rigs ran Windows 11 Pro 10.0.26300 and Ubuntu 26.04.1 LTS with GE-Proton11-16-x86_64, Sea Power 0.9.3-261116 x64, BepInEx 5.4.23.2, HarmonyX 2.9.0.0, and Keel 0.9.0. The main menu ran at 1920×1080 with unchanged UI scale, neither optional UI mod, and External Control off.

In each of 24 launches, a separate test mod supplied the released DLL and a settings provider. The trial retained its bundled copy. Keel loaded only the external image, the provider applied settings once, and Sounding started last. Startup includes both Keel rows and active Sounding callbacks through readiness. It counts Controls once on each side and excludes the provider’s own startup and unrelated game loading.

Each row compares medians of three launches per build with alternating order across pairs. Cold starts used a fresh deployment, BepInEx cache, Sounding configuration, and recordings. Each had an immediate warm restart. OS and shader caches stayed in place.

| Platform | Direct with Controls | Trial with Controls | Difference | Ratio | Sounding alone, direct → trial |
|---|---:|---:|---:|---:|---:|
| Windows cold | 3,643.93 ms | 3,647.27 ms | +3.34 ms | 1.001× | 986.93 → 1,052.12 ms |
| Windows warm | 3,579.51 ms | 3,837.29 ms | +257.78 ms | 1.072× | 967.02 → 1,124.88 ms |
| Proton cold | 3,892.44 ms | 3,826.79 ms | −65.65 ms | 0.983× | 1,086.99 → 1,121.79 ms |
| Proton warm | 3,775.07 ms | 3,849.13 ms | +74.06 ms | 1.020× | 1,059.07 → 1,159.88 ms |

**Startup passed all four shared comparisons.** Each paired increase was under one second. Individual differences ranged from −200 to +594 ms. With three pairs, the lower Proton cold median does not establish a speedup. Excluding the common Controls row, Sounding’s median work increased by 35–158 ms. This comparison covers one external consumer and one converted button.

Each platform ran 22 warm cycles per build including first use. The test harness held measured mouse presses for at least 60 ms and sampled the guest display on the dispatch clock. All 88 exports passed ZIP checks. Observed median and p95 ratios were below 1.5×, and routine completion p95 stayed below 435 ms. Sampling left some comparisons uncertain.

**Panel opening passed the relative check.** [PR #206](https://github.com/SEARATS/sp-sounding/pull/206) applied the former 100 ms cutoff. On Proton, opening p95 was 148.9 ms on direct Noesis and 143.9 ms on the trial. Both missed the [revised feedback target](../design/later-milestones.md#preview-decision-for-bundled-controls). Windows measured 125.1 and 114.9 ms with uncertainty spanning the target. The trial’s median and p95 opening times stayed within 1.5× on both platforms even allowing for sampling uncertainty. These observations include guest display latency and do not isolate Noesis rendering time.

We [rechecked](recording-checks.md#measuring-the-preview-ui) the medians and p95s for feedback and completion across nine measurements per platform. Export acceptance and publication share a click. Of 72 comparisons, 43 passed and 29 need finer timing. None established a regression. The shared feedback delay no longer blocks the trial.

**Decision after review.** [#202](https://github.com/SEARATS/sp-sounding/issues/202) approves sp-controls v0.4.0 for #117 using the shared comparison and the [revised feedback rule](https://github.com/SEARATS/sp-sounding/pull/207). On installations without Controls, the measured additional package work of 3.58–3.99 seconds per launch is an accepted tradeoff. The original ratios remain recorded above. The trial covered one button. The complete UI and six-file package still need verification. Recheck feedback after styling in [#117](https://github.com/SEARATS/sp-sounding/issues/117), across the UI configurations in [#118](https://github.com/SEARATS/sp-sounding/issues/118), and on the preview package in [#52](https://github.com/SEARATS/sp-sounding/issues/52).

## 3.3.1b · Styled development package

[#117](https://github.com/SEARATS/sp-sounding/issues/117) · **0.3.13.1** · Tested implementation `824514e4da1b2fb20de2817696003372b88161cb` from `318f4fb0f63553bfafe8570b028140fb49fca90d` · **Accepted with one exception**

The candidate uses Controls buttons, text editors, and tooltips in the existing UI. The staged six-file package verified the released Controls.dll digest and the two independent executables. Sounding.dll SHA-256 was `938810a82841d698267772e5b7a69a1eb494476ac823e21f36ac13cf0c385954`. The clean rebuild at the implementation revision reproduced all six file hashes. Offline checks included 74 recorder and package groups, nine client groups per platform, and 12 Windows and 13 Ubuntu CLI groups. Both builds met the controlled allocation check with 39 updates and zero warmed bytes in all six paired runs per platform. Windows with default tiering reproduced occasional 6,192-byte results on both versions. All default runs on Ubuntu under WSL counted zero warmed bytes. These fixtures exercise the shared model independently of the retail renderer.

In the main menu, all four **shared Controls startup** medians met the 2× limit against the accepted 0.3.11.1 baseline. Windows cold and warm measured 1.067× and 0.992×. Ubuntu/Proton measured 1.077× and 1.042×. Starting from Keel alone, the added medians were 3.53 seconds cold and 3.57 seconds warm on Windows, and 3.67 seconds cold and 3.66 seconds warm on Ubuntu/Proton. The separately accepted historical cost from #202 was 3.58–3.99 seconds. Both load orders selected one Controls image and applied the external settings provider once on each platform. One Ubuntu player hung after Sounding logged teardown. The replacement cold/warm pair exited normally, and both rigs passed the protected inventory checks after restoration.

The original 22 matched cycles per build and platform exercised tabs, editing, overlay, frame and bookmark selection, and export. All 88 exports passed ZIP validation. The corrected frame review resolved 16 of 36 relative comparisons on Windows and 20 of 36 on Proton within 1.5×. The other 36 were inconclusive in that screen-based series. Routine completion p95 was under 477 ms on both builds and platforms. Proton opening feedback exceeded the advisory 100 ms p95 target on both versions. The initial Proton tab outliers used the later tab-content change as feedback. The raw frames showed the pressed state at 124.5 and 131.9 ms, after the host recorded release. The corrected tab p95 upper estimate is 124.5 ms against 108.3 ms, with sampling bounds crossing the relative limit. The comparison uses the [preview timing procedure](recording-checks.md#measuring-the-preview-ui). The main-menu workload covers the default UI configuration. The compatibility matrix remains assigned to [#118](https://github.com/SEARATS/sp-sounding/issues/118).

**Observer calibration for [#117](https://github.com/SEARATS/sp-sounding/issues/117).** The [approved rendered-frame method](recording-checks.md#measuring-the-preview-ui) pairs each result with the pixels rendered by the game and checks the visible state independently. The separate test plugin stayed outside the package. A first calibration sampled the wrong vertical position on both guests. After correction, all 720 requested images per platform carried the right frame or terminal code. Replay rejected missing interior and final images, duplicates, stale content, and damaged regions.

One diagnostic capture per build and platform recorded 8,619 frames in total, with 72 input transitions per run. Each of four exports matched its final file and capture identifier and passed the integrity checks. The two Windows bookmark presses took 203 and 219 ms from the Unity event to the rendered result. On Proton the corresponding times were 153 and 303 ms. A 152 ms difference in the wait for the shared refresh accounted for most of the Proton difference. A separate 286 ms Windows candidate frame included 263 ms in the first Arm command. Recheck first use. These isolated observations did not reproduce the matched workload and do not establish a regression.

The original host input driver and Unity reported different hold durations. Two Windows holds measured about 83 ms in Unity with the 95 ms host rule in effect. The approved repeat uses the Unity input event timestamp and preserves the 95 ms host rule. Host and Unity durations are reported separately.

**Matched UI repeat · [PR #209](https://github.com/SEARATS/sp-sounding/pull/209).** Using the same packages, Controls v0.4.0 provider, and 1920 × 1080 main menu, each build completed 22 warm cycles per platform, including first use. The separate guest observer 0.3.0 (SHA-256 `1d129a50da460433ad0c4f7ba3badaedb659c26de1a9d6702b4e3323362ac548`) recorded 67,541 frames and 3,520 input transitions. All 704 action sequences had independent visual evidence. All 88 final files matched the command, capture identifier, and publication event, with valid ZIPs and eight verified content hashes each. We retained all 34 Unity holds below 95 ms. On Proton, ten adjacent GPU readback pairs finished in reverse order. Each image retained its source ID. Testing either assignment in every affected window changed no endpoint.

**71 of 72 relative comparisons passed.** All 36 previously passing comparisons and 35 of 36 previously inconclusive ones met the 1.5× rule. Windows passed all 36. Its bookmark completion median was 293.88 → 317.79 ms, and the first Arm handler took 40.33 → 39.18 ms. Proton passed 35 of 36. Opening feedback p95 there was 26.44 → 27.04 ms under the new boundary. The earlier screen-based misses remain in the historical series. All new feedback p95 values were below 100 ms, and routine completion p95 stayed below 402 ms. No individual operation took a second.

**Proton overlay feedback p95 failed.** The baseline interval was 3.16920–3.17041 ms and the candidate interval was 5.79030–5.79211 ms. That gives 1.82636–1.82763×, or about 1.04 ms over the allowed limit. The candidate's second slowest press spent 4.39 ms before the observer received the event and another 1.40 ms before the rendered acknowledgement. Its slowest press was first use and took 6.05 ms, including 4.80 ms after receipt. Neither press coincided with a Sounding refresh or paint. Each command ran later on release. All 44 overlay presses showed feedback in the corresponding input frame. Usable overlay p95 was 366.80 → 367.10 ms. The records do not establish a cause.

**Independent Proton confirmation.** Repeating the same two builds, package hashes, warm launches, and 22 cycles per arm gave 36 of 36 passes. Overlay feedback p95 was 2.84270–2.84371 → 2.39000–2.39101 ms (0.84045–0.84111×). Usable overlay p95 was 366.93 → 350.40 ms. Across both Proton pairs, all 88 overlay presses showed feedback in the input frame. The first excess did not repeat. The two series remain separate. On 19 December 2026 the maintainer approved a **one-time exception for Proton overlay feedback p95 on 0.3.13.1 in #117**. Retain the failed measurement alongside the confirmation. The 1.5× rule still applies to every other comparison, the #118 matrix, and future builds.

## 3.3.1c · Integrated UI matrix

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · [Phase #94](https://github.com/SEARATS/sp-sounding/issues/94) · [0.3.14.11 source](https://github.com/SEARATS/sp-sounding/commit/66f442623a29d1bf3db59db1d135bb4f08b1032f)

**Accepted on 26 December 2026 for the operations below.** The maintainer accepted the integrated UI with bundled sp-controls 0.4.0 under the revised #118 criteria. Keep one production UI, the specialized Noesis views, and Keel 0.9.0 or newer as the only separate mod requirement. No fallback was needed for this decision. The 24 December hold on 0.3.14.4 and the earlier failed checks remain part of the record. No configuration has blanket clearance on 0.3.14.11.

**Proton restrictions and recovery**

- **Pop-Out alone.** Keep Sounding in the game window. Ordinary floating transfer and the secondary indicator X remain restricted. A diagnostic transfer and dismissal succeeded once. The original stall and ineffective X remain unexplained. Combined results cannot qualify either operation here.
- **AGI and Pop-Out together.** A first click in a floating field can lose focus. Click the game, click the field again, and verify the caret before typing. After Stop, the first Export press can return the keyboard to the game without issuing a command. Check status. Click again only while Frozen and unsaved, with Export enabled and no write in progress. Both limitations were accepted. See [troubleshooting](../guides/user-guide.md#troubleshooting).

[The preview check in #52](https://github.com/SEARATS/sp-sounding/issues/52) was outside this result. See the [subsequent assessment](#34c--blind-investigation-and-maximum-instrumentation) of both [preview contingencies](../design/later-milestones.md#preview-decision-for-bundled-controls) on the tested packages. [#64](https://github.com/SEARATS/sp-sounding/issues/64) retains the full retail matrix for every shipped view. No sampling concession, refresh tolerance, timing exception, or distribution approval carries forward.

### Coverage by operation and build

Keep Sounding and Keel loaded for each row. The four mod combinations on each platform give eight configurations. The table identifies the particular work observed in each. A suffix such as **.4** means **0.3.14.4**. Earlier evidence covers unchanged recorder, writer, or host behavior only. Defaults changed in .5, sizing in .6, typing ownership in .7, and floating input through .11. The final checks exercised the changed combined paths. They do not repeat the other six configurations.

| Platform and optional UI mods | Evidence retained | Boundary |
| --- | --- | --- |
| Windows, neither | .4 paused Intro 01. A locked overlay passed a click to Air. The report and editor blocked Arm, declining Discard preserved selection, and frozen review survived refocus and export. Separately, an active recording crossed 96 unfocused polls. Markers at 43, 87, 273, and 323 matched the 373-frame recording. | The sampled camera input edges do not demonstrate camera rotation or universal input isolation. |
| Proton, neither | .4 paused Intro 01. The generated phase, bookmark, and End matched frames 384, 735, and 795. Stop, one export, Finish, and release worked. | Earlier mission loading, graphics initialization, and lost indicator observations remain separate from the completed mission. |
| Windows, AGI | .4 locked overlay passed Flight Deck. Begin, bookmark, and End matched 78, 993, and 1,051. Stop and Export worked. Four monitored gameplay methods had zero calls during the trace. | The trace ended at Export. A first click below the wrapped Finish target missed. The center worked. |
| Proton, AGI | .4 corrected mission and separate position restart. The panel and overlay returned to (506, 131) and (1200.5, 266). .6 saved profile preserved a generated phase and a named phase with markers at 1,577, 2,041, and 2,063. | Preserve the earlier stall, incomplete Arm chord, Begin with no observed phase, and the .6 Backspace finding. Escape did not reliably undo managed placement. |
| Windows, Pop-Out | .4 draft cancellation preserved selection and the export on return home. A separate check covered five phases, real scrolling, P0005 at 12,279, a matching export, and clean floating Finish. .5 and .6 active moves in both directions retained the recording. In .6 the saved 695 × 30 request reopened with a usable 516-unit minimum height. Frozen frame 4,492 survived both moves and floating Export. Finish and Reset worked. | One display. The first .5 recording froze automatically at 4,494 and truncated P0002. The separate Continuous recording stopped at 14,256. The first .6 observation failed after Arm and ended in Discard without an export. Only the corrected visit supplies the saved result. |
| Proton, Pop-Out | .4 main-window review selected 728, bookmark 410, and Previous 409. Export agreed. .7 restored all three positions and reset them while recording. A named phase, Stop at 1,305, export, and Finish worked at home. | **Restricted.** The .6 diagnostic retained one advancing capture and dismissed one floating indicator. It supplies no ordinary transfer or secondary X clearance. A misplaced click marked 8,565. No bookmark was proved inside the later floating phase. |
| Windows, both | .6 active transfers, indicator dismissal, floating Stop, scrolling, and review at 103,871. .7 locked Reference, indicator hide and return, Go to frame 983, Finish, and Reset worked. AGI kept its overlay position. .11 verified the editor sequence below. | A missing observation after .6 End remains missing. Later markers and a corrected reader do not fill it. Earlier 110% footer and rendering results remain distinct. |
| Proton, both | .4 active transfer, floating Stop, real scrolling, and a matching export. P0005 at 1,488 survived both frozen moves. .7 Continuous retained one recording across transfers, matched 650, 1,362, and 2,478, stopped at 2,892, and kept selection 1,362 at home. Locked Reference worked separately. .11 verified the editor sequence below. | The .4 capture retained 89 hitches. The first .7 recording froze automatically at 72 frames with two hitches. Retain both focus limitations above and the earlier secondary X failure alongside the separate combined successes. |

**Environment for the follow-ups.** Sea Power 0.9.3-261116, Steam build 26712472, Windows x64 player, scripts SHA-256 `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`, BepInEx 5.4.23.2, HarmonyX 2.9.0, Keel 0.9.1, and one active Controls 0.4.0 on the bundled path. Optional versions were Alternative Game Interface (AGI) 3.0.0 and Pop-Out Windows 2.1.0 with Rigging package 1.0.1 (assembly 1.0.0.0). Use loaded versions over change cards. The original .1 matrix used Keel 0.9.0. The follow-ups used Windows 11 build 26300 or Ubuntu 26.04.1 with GE-Proton11-16-x86_64, WineD3D, Mesa 26.0.3, D3D12, and an RTX 3090. The final Proton run used kernel 7.0.0-56-generic. Mission checks used Intro 01 Red Sea Breakout, NATO (1988), at 1920 × 1080 and scale 1 unless separately specified.

### Input and recording evidence

**Seven defaults.** Hold the first key, press the second, and release both. Use Backslash with H, U, V, Semicolon, and Quote for Panel, Arm, Bookmark, Begin, and End, respectively. Use Slash with U and V for Stop and the Discard prompt. [Saved settings](../guides/user-guide.md#keyboard-reference) remain in effect. The US-layout checks covered .5 Windows fresh and .6 Windows saved with Pop-Out, .6 Proton fresh with Pop-Out, and .6 Proton saved with AGI. All 28 eligible presses produced one intended response each. The fresh Windows set spans two recordings. Independent Shift+M, Shift+E, and Shift+S reached Formation Manager, EMCON, and surface-search radar. None of the four monitored gameplay methods fired on the evaluated pairs. Preserve the earlier conflicting shortcuts and missing End. A separate End succeeded. The first historical input loss remains unidentified.

The prompt blocked Panel in all four profiles. The saved Proton AGI run also blocked Arm in an editor and rejected input owned by the Keel report. A blank panel label disables Begin. The shortcut can generate a label. A Backspace during .6 editing reached the HideHUD input path without proving a visible toggle. With typing ownership in .7, one deletion on Proton and two on Windows changed the intended fields without that call. No exhaustive claim covers indirect consumers, non-US layouts, composition, remapping, or every gameplay action. Steam overlay state and custom bindings were unverified and excluded from #118 acceptance.

**Floating editor progression.** In .7 on combined Proton, keyboard return interrupted the release before Arm. A separate shortcut Arm completed the recording. In .8 the click queued once while Unity lacked focus, with no dispatch or replay. Home Arm worked separately. In .9 Arm worked, but the next Begin was exposed to keyboard return. Fresh field-to-action clicks worked and Stop followed main-window refocus. That recording retained 4,096 frames and overwrote 1,476. In .10 on Windows a valid blur preceded the completed click. The release guard rejected it, leaving Idle with no capture or ZIP.

**0.3.14.11 reproduction.** With both mods and a saved profile, choose Continuous, float the panel, and edit a nonempty phase label and note. Click Arm, Begin phase, Add bookmark, End phase, and Stop now in sequence. Expect one application per completed click on the same surface without refocusing between those five actions. Export once, check the closed file against the event trace, and Finish. Both platforms met those expectations subject to the two Proton recovery steps above. No competing monitored gameplay operation appeared during the five actions.

| Platform | Label / note | Begin, bookmark, End → Stop and selection | Closed recording SHA-256 |
| --- | --- | --- | --- |
| Windows | `hu` / `vu` after two deletions from `huhu` | 77, 116, 159 → 220 | `3737f7610466f01eaa2d864b1d92af79b6377258ebad1548293932b40ab08780` |
| Proton | `h` / `vu` | 373, 763, 791 → 1,150 | `e86db76faf95c158ce84a25e85dfd8c235598917aeffb56269cb6ad626c228bf` |

Each closed ZIP matched its capture identity, all eight member checksums, and the marker IDs, ticks, and frames. M0001 and M0003 bound one completed P0001 with M0002 between them. The Proton recording also had 88 automatic hitches. Its first post-Stop press returned focus on mouse-down and released in the main window. There was no button action, queue entry, or write. The next click applied Export once. Both recordings had one accepted Export and one Finish. The [writer](../../src/Sounding/CaptureWriter.cs) reserves one slot. [Duplicate and failed writes](#offline-follow-up-for-03142) have separate fixture coverage.

### Combined Proton timing on 0.3.14.7

**One matched menu comparison, 18 of 18 medians within 1.5×.** Direct Noesis 0.3.11.1 versus bundled 0.3.14.7 with AGI and Pop-Out. The direct DLL SHA-256 was `5230fb9d987378bcb48a5b9536b62ccb9c3ed69aafe9163a032e06bb601f9a0a`. An initial calibration sampled the wrong screen region and was rejected. Corrected independent calibrations and reverse-order primes preceded one measured launch per build, direct first. Each action had five cycles per build, including first use. Open the panel, show the overlay, change tabs, type, record two bookmarks, stop, navigate, export, verify the closed ZIP, finish, and hide the panel. Both export endpoints share one input. All ten recordings reopened and matched their selections.

Use the [rendered-frame method](recording-checks.md#measuring-the-preview-ui). The 90 observations had independent visual confirmation and complete sampled frames. Host click holds were 101.075–110.805 / 101.469–109.337 ms and Unity holds were 96.759–117.481 / 95.984–115.488 ms. The table gives direct / bundled upper endpoints in ms. Ratios use the unrounded candidate median high divided by the direct median low, rounded upward here. Publication brackets the file move and is descriptive.

| Action | Endpoint | Medians | Delta range, ms | Ratio ≤ | Maxima | Decision |
|---|---|---:|---:|---:|---:|---|
| Open panel | feedback | 27.7488 / 28.4789 | +0.7296 to +0.7305 | 1.026326 | 146.3878 / 158.4399 | pass |
| Open panel | usable | 27.7488 / 28.4789 | +0.7296 to +0.7305 | 1.026326 | 146.3878 / 158.4399 | pass |
| Hide panel | feedback | 15.0133 / 15.6941 | +0.6802 to +0.6813 | 1.045381 | 15.8671 / 16.8500 | pass |
| Hide panel | usable | 131.9819 / 117.5474 | -14.4350 to -14.4340 | 0.890637 | 133.9634 / 132.8734 | pass |
| Change tab | feedback | 16.6948 / 15.8480 | -0.8476 to -0.8462 | 0.949312 | 18.4663 / 16.7260 | pass |
| Change tab | usable | 184.8931 / 119.9234 | -64.9703 to -64.9692 | 0.648612 | 366.1426 / 135.8853 | pass |
| Type in field | feedback | 3.3571 / 3.5279 | +0.1703 to +0.1713 | 1.051033 | 5.8592 / 5.3044 | pass |
| Type in field | usable | 3.3571 / 3.5279 | +0.1703 to +0.1713 | 1.051033 | 5.8592 / 5.3044 | pass |
| Show overlay | feedback | 16.2793 / 16.1786 | -0.1011 to -0.1002 | 0.993845 | 18.0394 / 16.8005 | pass |
| Show overlay | usable | 286.6451 / 207.4705 | -79.1752 to -79.1738 | 0.723791 | 372.2659 / 321.5355 | pass |
| Next bookmark | feedback | 15.6874 / 15.3315 | -0.3563 to -0.3555 | 0.977338 | 17.8759 / 16.2612 | pass |
| Next bookmark | usable | 282.0169 / 115.6030 | -166.4143 to -166.4134 | 0.409916 | 348.6768 / 134.3739 | pass |
| Previous frame | feedback | 16.7128 / 16.0599 | -0.6533 to -0.6523 | 0.960969 | 18.0750 / 18.0205 | pass |
| Previous frame | usable | 219.9290 / 132.4183 | -87.5111 to -87.5102 | 0.602098 | 368.0342 / 132.8626 | pass |
| Export accepted | feedback | 15.3795 / 15.6919 | +0.3117 to +0.3129 | 1.020346 | 19.5583 / 19.4591 | pass |
| Export accepted | usable | 280.7275 / 117.5547 | -163.1737 to -163.1723 | 0.418751 | 317.5596 / 132.4908 | pass |
| Export complete | feedback | 15.3795 / 15.6919 | +0.3117 to +0.3129 | 1.020346 | 19.5583 / 19.4591 | pass |
| Export complete | usable | 287.6589 / 133.2037 | -154.4557 to -154.4546 | 0.463063 | 398.9705 / 232.0822 | pass |
| File publication | publish | 111.6770 / 112.6625 | +0.5836 to +1.2624 | 1.011333 | 186.2870 / 203.6128 | descriptive |

First Open exceeded the 100 ms advisory on both builds. The candidate caption changed 15–16 frames after the overlay appeared. Caption medians were 286.6451 / 465.0160 ms. The visible overlay was the calibrated cue. The longest direct observation callback took 16.7446 ms, so perturbation is possible. No samples were removed. Five cycles give no p95. This comparison measures neither pacing nor display presentation. **There is no .11 timing result.**

The maintainer waived remaining exhaustive per-configuration calibration and sampling for #118 only. Keep all earlier [startup](#startup) and [response](#responsiveness) series separate. Shared starts stayed below 2× on measured pairs. Standalone Controls startup added several seconds. On .1 Proton Pop-Out alone, Next bookmark failed twice (164.70 → 316.46 and 131.52 → 249.75 ms) and export failed on the reversed series (165.94 → 253.61 ms). Combined Proton export failed on .1 (230.58 → 395.33 ms), and Previous failed on .2 (162.47 → 295.81 ms). The [separate .3 retest](#combined-retest-on-03143) cannot erase those results. No pooling or use of the #117 exception.

**Shared refresh.** The .3 entry assertion failed at 249.9909 ms. The stored ticks are unknown. The maintainer accepted that 9.1 µs deviation only here. The [separate .4 stored-tick transition](#focused-shortcut-and-refresh-checks-on-03144) took 266.1673 ms. In the direct / .7 comparison each arm had 462 full updates, with minimum gaps of 250.0010 / 250.0009 ms and 0 / 66 targeted paints. No sustained excess appeared in the observed windows. Keep the 250 ms design interval.

### Startup, rendering, and remaining limits

**Proton startup.** The original AGI-only .4 launch stalled, failed to exit normally, and required termination of that player alone. The separate corrected mission succeeded. The graphics library search order differed. Later checks put the game-specific libraries first and verified the mapped stack and renderer. Early process-tracking exits on a later Pop-Out launch preceded an advancing player on the original request. Ten later startup records support that observed path. They do not isolate the original cause. Preserve the interrupted observation and swap incident in the .4 native mission, negative Linux commit margins, video errors, Chromium failures, and earlier incomplete exits. The completed combined .11 paths showed one release and shutdown. Windows reported player exit 0. Proton recorded player −1 and launcher 0. A clean launcher exit cannot establish a zero player status.

**Windows rendering decision, 24 December.** After the [visit stopped before launch](#stage-b-windows-visit-stopped-before-launch), a separate Stage B visit compared the idle .4 bundle against a control without Sounding or Controls at 110%, with AGI and Pop-Out. Both arms showed a blank Yorktown view in four of four images. Only the idle arm showed the geometry failure in this pair. Only the absent arm had the 2400 × 2400 allocation and view failure, four null resolves per observed callback, and less regional detail. The earlier six-resolve case and missing brush remain separate. Across the two earlier Windows orders, blank launches occurred in 4/8 loaded and 2/4 absent starts. The control retained other mods. It establishes independent reproduction without settling cause or relative severity. Four visible images before exit without an intervention left rendering recovery inconclusive. The maintainer accepted this risk and retired C–E. No workaround or further rendering investigation is required. This decision says nothing about floating-window recovery.

**Handoff to #64.** Repeat placement, focus, editing, hit targets, click-through, transfer, recovery, selection, and shared refresh for every shipped view and claimed combination with actual versions and graphics details. Respect the restrictions above. Carry the single-display Windows limit, the earlier temporary Proton output, monitor-loss gaps, the paused campaign recovery case, saved layouts, and AGI ownership through reset. Preserve the separate [#22 mission reload control](planned-tests.md#open-cases-and-evidence). The mouse-camera disposition is closed. Input edges alone cannot prove either rotation or isolation. The [register](planned-tests.md#recording-and-integration) retains the later tasks.

### Package and verification revisions

The .5 through .11 candidates were built from `f21b1600924d4e8ad591c5d0455963d75be7b80b` plus successive working changes. Identify intermediate results by the tested DLL. For .11, all 230 tracked build inputs matched the tested source copy. [66f4426](https://github.com/SEARATS/sp-sounding/commit/66f442623a29d1bf3db59db1d135bb4f08b1032f) records those inputs. The checkout rebuild reproduced the tested DLL.

| Sounding | Sounding.dll SHA-256 | Evidence |
| --- | --- | --- |
| 0.3.14.4 | `8dd85bb848c20e297102a66473f15f3865c4a227ba87c3306e5686bef6b29f95` | [dfe9024](https://github.com/SEARATS/sp-sounding/commit/dfe9024fb407d9e90b83723c7c419b5a40a41e33), compatibility and follow-up missions |
| 0.3.14.5 | `8d0a12e09083193b508b909c040fe80132f0a8649a7304d1431d9079ad9224fa` | Windows fresh defaults and transfer |
| 0.3.14.6 | `377b1c355803293a907abbdcb153a4474a87508684e4b987abdc1262247ca5ea` | Minimum size, defaults, and transfers |
| 0.3.14.7 | `a2274db59274c38396a22527d4cf27869e0c7afdb9885434af415d50e7172dbc` | Editing, placement, and the single final comparison |
| 0.3.14.8 | `60d15b4566203edb8556a1aa306b3c81f70ae949cf13b24ada8219e02cee9355` | Proton release reached the queue |
| 0.3.14.9 | `b5e01e4bc8015738c215f8dcf2dfc977b70573608ef328025fc8de5fea0b01db` | Proton Arm and follow-on focus loss |
| 0.3.14.10 | `ed1a7758705454996713ee4fde79b0129fb7eb9352d615f6b946360482915665` | Windows click rejected after blur |
| 0.3.14.11 | `2932c730e252fd7e532d06f087f9989e3b78a4f276d34290d89bc192ef0b0b71` | Windows and Proton combined functional checks |

**Package identity.** The .11 transport ZIP SHA-256 was `807fe29134e1203af6709e7adef19f6a04db226b0e2d2674bf513e03478afbdb`. Both staged copies and the archive matched exactly. The six files exclude the test observers.

| File | SHA-256 |
| --- | --- |
| `Controls.dll` | `3d24a34a08ab0688f711721a533708c248095b29f065def8d4800e93283bf15f` |
| `LICENSE.txt` | `d12cbf22327f0c76a5c99437cf5638b342ae8fb5434a8651f76eb802a3c61cc0` |
| `Sounding.dll` | `2932c730e252fd7e532d06f087f9989e3b78a4f276d34290d89bc192ef0b0b71` |
| `_info.ini` | `ac3a55b6c2b2574109122f3ede0c61896552b698bab176d5756927b25664e9dc` |
| `CLI/Linux/sounding-cli` | `1a325c6bd408bfb2a4b8336a95a9897d558d9d4761eda7d788a675113f7dc91b` |
| `CLI/Windows/sounding-cli.exe` | `8ad213395925be7a8098ab42172d369fe7db452341304642a0db2d61a2444d99` |

**Offline evidence.** With SDK 10.0.402 and the [local build references](../building.md), run `dotnet build Sounding.slnx -c Release --no-restore` and `dotnet build src/Sounding/Sounding.csproj -c Release -t:PackageWorkshop`. Expect a clean build and the six files above, including both self-contained CLIs. The Release build and packaging reported zero warnings and errors. The [panel fixture](../../tests/Sounding.Tests/PanelFixture.cs) passed with `--panel`. Running the Release recorder fixtures against `dist/Sounding` passed 74 groups. The client passed nine groups, and the packaged Windows CLI passed 12. No new Linux CLI runtime result. The counted fixtures check editor replacement and detach, changed foreground, stale controls, Keel ownership, and consecutive actions with one Keel read per eligible click. Foreground checks run on input edges. No per-frame desktop polling was added.

### Phase 3.3.1 acceptance

The [Keel assessment](#331a--keel-controls-assessment) in [PR #201](https://github.com/SEARATS/sp-sounding/pull/201) established the direct Noesis baseline. [PR #204](https://github.com/SEARATS/sp-sounding/pull/204) recorded the initial Controls qualification. The [subsequent decision](https://github.com/SEARATS/sp-sounding/pull/208) approved the unchanged 0.4.0 DLL for styling with the standalone startup cost disclosed. [PR #209](https://github.com/SEARATS/sp-sounding/pull/209) supplied the [styled checks](#331b--styled-development-package), including the 71/72 repeat and separate 36/36 confirmation. [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) completes the integrated assessment within the limits above. Carry this UI choice into subsequent views and the independent #52 decision.

### Earlier checkpoints and original criteria

The following entries describe the decision **at each checkpoint**. References to open checks or a hold below predate the [26 December disposition](#331c--integrated-ui-matrix). Preserve failed observations alongside later confirmations.

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · **0.3.14.1** · [Tested implementation 7f0ad91](https://github.com/SEARATS/sp-sounding/commit/7f0ad911b0788016292bcfc4e4d1ec240e88901e) based on `dcd25a282dc816790e2205e6f338c98f16eb1e77` · **Initial result, blocked**

The game registered a temporary window host when paused. It could leave Sounding without the mission host after Resume. The repair reuses the loaded host attached to the mission without changing game registration. The offline build and six-file package completed with no warnings or errors. All 74 recorder and package groups passed. The controlled view check found four shared refreshes per second and zero warmed allocations. The tested Sounding.dll SHA-256 was `9e89c8d479a30ba095353fb812ec1c9ce838cd040c22c3dd6aeb2024c12f5ab3`.

We compared direct Noesis 0.3.11.1 with the bundled candidate on Sea Power build 26712472, Windows x64 player, Keel 0.9.0, BepInEx 5.4.23.2, and HarmonyX 2.9.0. Seapower-Scripts.dll SHA-256 was `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`. The guests ran Windows 11 build 26300 and Ubuntu 26.04.1 with GE-Proton11-16, WineD3D, and a game-specific Mesa 26.0.3 and LLVM 21 profile. Both used a 1920×1080 game display. The optional mods were Alternative Game Interface (AGI) 3.0.0 and R.A.T.S. Pop-Out Windows 2.1.0 with Rigging 1.0.1. "Neither" retains Sounding and Keel. The baseline includes the same optional mods as its candidate.

#### Startup

Times are milliseconds of package work in the main menu, rounded to the nearest millisecond. Each arrow runs from baseline to candidate. Shared tests loaded the same external Controls 0.4.0 on each side. The 2× limit applies to those comparisons. Standalone tests measured the cost of introducing Controls. Each platform and mod combination also had one reverse load order check. Three pairs give a median. One pair is a [startup spot check](recording-checks.md#measuring-the-preview-ui).

| Platform | UI mods | Pairs per condition | Shared cold | Shared warm | Standalone cold | Standalone warm | Largest shared ratio |
|---|---|---:|---:|---:|---:|---:|---:|
| Windows | Neither | 3 | 3318 → 3428 | 3332 → 3486 | 96 → 3461 | 96 → 3485 | 1.047× |
| Proton | Neither | 3 | 3605 → 3747 | 3508 → 3593 | 124 → 3631 | 124 → 3653 | 1.040× |
| Windows | AGI | 3 | 3437 → 3480 | 3408 → 3506 | 104 → 3450 | 99 → 3439 | 1.029× |
| Proton | AGI | 1 | 4022 → 3646 | 3574 → 3594 | 126 → 3557 | 126 → 3628 | 1.006× |
| Windows | Pop-Out | 1 | 3329 → 3418 | 3647 → 3427 | 91 → 3436 | 101 → 3410 | 1.027× |
| Proton | Pop-Out | 1 | 3678 → 3542 | 3641 → 3535 | 121 → 3535 | 137 → 3615 | 0.971× |
| Windows | Both | 1 | 3421 → 3509 | 3597 → 3429 | 123 → 3477 | 105 → 3409 | 1.026× |
| Proton | Both | 1 | 3624 → 3536 | 3481 → 3543 | 128 → 3699 | 112 → 3610 | 1.018× |

#### Responsiveness

Each build and configuration had fresh calibration, a separate prime, and independent visual checks. We timed Unity input events through the first rendered frame showing feedback and the usable result. Display latency remains unmeasured. Each cycle supplied eight input events, nine scored actions, and one verified export. The two time columns show the largest upper bound across actions for each build in milliseconds. Ratios compare the same action and endpoint on both builds using unrounded times. The tables round upper bounds and ratios up.

The 100 ms feedback target is advisory. For 22 cycles, the tail statistic is nearest-rank p95. The five-cycle runs are [smoke checks](recording-checks.md#measuring-the-preview-ui). Their maxima are diagnostic only. They leave p95 unqualified. The 1.5× median limit applies throughout. The #117 exception does not apply.

| Platform | UI mods | Cycles per build | Tail | Feedback | Usable result | Largest median ratio | Largest tail ratio |
|---|---|---:|---|---:|---:|---:|---:|
| Windows | Neither | 22 | p95 | 23.51 → 26.97 | 368.01 → 384.95 | 1.206× | 1.265× |
| Proton | Neither | 22 | p95 | 25.55 → 25.62 | 382.00 → 381.69 | 1.294× | 1.103× |
| Windows | AGI | 22 | p95 | 33.33 → 41.83 | 399.81 → 399.82 | 1.001× | 1.260× |
| Proton | AGI | 22 | p95 | 36.31 → 34.43 | 413.66 → 397.22 | 1.135× | 1.048× |
| Windows | Pop-Out | 5 | max | 113.60 → 131.76 | 351.33 → 384.97 | 1.249× | 1.240× |
| Proton | Pop-Out | 5 | max | 149.58 → 198.62 | 356.15 → 356.02 | 1.922× | 1.328× |
| Windows | Both | 5 | max | 133.92 → 147.95 | 366.49 → 350.19 | 1.126× | 1.201× |
| Proton | Both | 5 | max | 148.59 → 185.85 | 380.14 → 444.38 | 1.715× | 1.290× |

All eight original pairs and the separate confirmation completed every measured action in under one second. In each five-cycle run, only the first measured panel opening crossed the advisory 100 ms feedback target on either build. All later feedback took under 33.24 ms. We retained every first opening. The observations isolate the delay to first use in these samples. Its cause remains open.

**Proton with Pop-Out alone failed the row result median twice.** The first pair measured 164.70 → 316.46 ms (about 1.92×). Reversing the running order gave 131.52 → 249.75 ms (about 1.90×). In both series, all row presses showed feedback in their input frame, and all row results appeared one frame after the next eligible shared refresh. The median wait for that refresh moved from 47.70 to 182.63 ms and from 0.45 to 131.66 ms, respectively. This explains much of the observed difference. The measured ratios still fail. In the second pair the export result median also failed at 165.94 → 253.61 ms (about 1.53×). Maximum feedback for export and acceptance rose from about 2.06 to 4.06 ms. Those two observations do not establish a p95 regression. The two series remain separate.

**Proton with both mods missed the export result median.** The median rose from 230.58 to 395.33 ms (1.715×). The ZIP was already published at a median of 111.44 → 109.39 ms. Acceptance appeared one frame after the first eligible refresh for all ten exports. The completed state also appeared then in all five baseline samples and two candidate samples. For those seven samples, publication preceded the first eligible refresh. The other three candidate ZIPs became available about 8–14 ms after it. Their completed state appeared 16 or 17 frames after that first refresh. Missing the refresh added a visible wait even though median publication time was similar. No second pair was run for this configuration within the time limit.

#### Mission and window checks

At default scale, the candidate used Intro 01 and Intro 02 without saving. The checks covered readability, shortcuts with the game unfocused, Keel report and text input focus, moving and locking the overlay, individual title controls, resizing during review and export, and recovery across Pause, Resume, and mission changes. The cadence check sampled 480 consecutive focused Unity updates with one recording and three visible windows. Four shared refreshes per second is a ceiling. It does not promise a refresh exactly every 250 ms.

| Configuration | Windows | Ubuntu under Proton |
|---|---|---|
| Neither | All three title controls worked. The mission host returned after Pause. 31 refresh intervals, 250.01–268.18 ms. | With the verified graphics profile, 51 intervals, 250.18–279.74 ms. The earlier stall and graphics initialization failure remain separate. |
| AGI | Snapping, desktop recall, and click-through worked. 31 intervals, 250.00–268.91 ms. | The same placement checks worked. 49 intervals, 250.11–291.82 ms. |
| Pop-Out | All three views transferred and returned on the single desktop. Closing the game with the panel floating released the controls once. 31 intervals, 250.00–267.36 ms. | The first transfer and return succeeded. The second attempt stalled. A fresh run recovered from display loss while recording and in review. The floating indicator X failed on the second output. 53 intervals, 251.52–398.22 ms. |
| Both | AGI controlled the overlay. All three views transferred and returned. Review returned to the game with the same selected frame after changing missions. 31 intervals, 250.01–268.32 ms. | AGI recalled the overlay. Both display disconnects recovered the views. The indicator X again failed on the second output. Selection and layout survived the mission change and Resume. 81 intervals, 251.76–314.94 ms. |

**Placement at 110%.** We restarted the player after saving a moved layout and seeding different native positions. On both platforms, Pop-Out restored the panel, AGI restored the overlay, and the indicator used its saved native position. The panel extended 19 pixels below the display, both at the menu and in the mission. In 0.3.14.1, [Sounding](../../src/Sounding/NativeWindows.cs) checked only the first 26 units of height for a managed window. Dragging the title up brought the bottom controls back into view. On Windows, the default Freeze on hitch mode caught a 133.8 ms frame during transfer. The panel returned to the game with the same selection. World View appeared dark during the scaled mission. On Proton, World View was visible, and the same recording continued through transfer and return in Continuous mode. The scaled close controls worked on the primary display.

**Limitations to retain for [#64](https://github.com/SEARATS/sp-sounding/issues/64).** Windows had one display. The Ubuntu guest used a temporary 1280×720 output to the right of the primary. Physical displays and monitor loss on Windows remain unverified. On Proton, Pop-Out alone transferred all three views to the second output and returned them. We saw a changing graph and frame count. With both mods, the second output checks covered the recording indicator and review panel. We transferred the overlay on the game display. The game lost focus when the second output disconnected during recording. After reactivation the next bookmark worked. The second transfer stall left the game thread waiting in Wine and X11 while creating a layered window. The drawing thread was waiting in X11 error handling. The cause remains open. Dismissing the indicator worked on the game display and when floating on the single display. Its X highlighted without closing it on the second output. AGI kept a moved position after Escape, including on its own settings window. Windows also lost tactical map terrain after a mission change, including with recording idle and all Sounding windows closed. That observation does not isolate the cause.

Earlier results stay separate. The previous Windows setup gave 34/36 comparisons and then 36/36 on confirmation. The original Proton startup and the separate N2 attempt both stalled. A later Windows mission exposed the stale host on 0.3.13.1. On the repaired build, Ubuntu stalled during mission loading, and an intermediate graphics profile failed to initialize before the verified profile ran. Restoring a guest never changes a failed result.

**Original .1 decision.** The bundled UI misses the [original acceptance criteria](../design/later-milestones.md#preview-decision-for-bundled-controls). That result kept #118 and [phase #94](https://github.com/SEARATS/sp-sounding/issues/94) open pending follow-up. No #52 clearance. If the blocker persists or the evidence remains insufficient, verify the direct Noesis fallback without Controls on the actual package before any preview.

#### Offline follow-up for 0.3.14.2

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · [Tested revision 509d787](https://github.com/SEARATS/sp-sounding/commit/509d7878834633f6e87358fc234bba65c2691d2a) · **Retail acceptance was blocked at this checkpoint.**

The isolated Release build and six-file package had zero warnings and errors. Six generated XML documents parsed, and all 74 recorder and package groups passed. Sounding.dll SHA-256 was `13977776289476da0e5e7234ed0052409def69537ab731814f714bfb3afd55a6`. Rebuilding the preceding task head `75e36d6` reproduced the six files of 0.3.14.1 byte for byte.

**Next bookmark and export.** The measured row was **Next bookmark**. The [clock fixture](../../tests/Sounding.Tests/CaptureViewsFixture.cs) put the command and ZIP publication one millisecond before, on, and one millisecond after a scheduled refresh. In the last case, 0.3.14.1 selected the bookmark at 351 ms and first offered a paint at 600 ms. Publication at 601 ms waited until 850 ms. On 0.3.14.2, the panel requested only the changed controls at 351 ms, at export acceptance at 560 ms, and at settlement at 601 ms. A coincident full paint absorbed the partial update. Each case had four shared data refreshes in one second and one submission despite a duplicate Export. The successful ZIP reopened with frame 2 selected. A failed write kept Finish unavailable. The separate warmed view loop allocated zero bytes with tiering disabled. These times describe the offline model. The original rendered-frame failures still stand.

**Floating indicator and transfer.** The recorded X target was eight pixels from the top of the 720p window. Pop-Out 2.1.0 checks an eight-pixel resize band before forwarding a press. Hover alone cannot establish where the press went. The floating indicator now reserves 15 UI units above and to the right of the title controls, or ten pixels at the recorded scale. The [host fixture](../../tests/Sounding.Tests/WindowHostsFixture.cs) exercised the production item binding with substitute visuals through two round trips per view, 12 replacements, and 12,000 stable reads during one recording. The stalled visit logged three transfers, three returns, and three more transfers. Its native hang remains unexplained. The offline fixture left both guest checks open.

**Placement.** The [panel fixture](../../tests/Sounding.Tests/PanelFixture.cs) retained the managed origin (492, 143) in UI units. The scrolling body fit at 830 units at 100% and 812 units at 110%. The calculated panel and bottom button edges at 110% were 1079.1 and 1062.6 pixels, respectively. The test also covered resize, the post-drag origin, and reuse of native preferences. A viewport smaller than the minimum 578 × 516 UI units can still show only part of the panel. The offline checks left the actual Noesis layout and footer visibility for the combined visit below.

#### Combined regression on 0.3.14.2

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · **Blocked.** The mission HUD obscured the restored footer on both platforms. The Proton Previous frame result exceeded the 1.5× median limit.

We used the same isolated six-file package from [509d787](https://github.com/SEARATS/sp-sounding/commit/509d7878834633f6e87358fc234bba65c2691d2a) on Windows 11 and then Ubuntu 26.04.1 with GE-Proton11-16. Sounding.dll SHA-256 was `13977776289476da0e5e7234ed0052409def69537ab731814f714bfb3afd55a6`. Both visits used Sea Power 26712472 at 1920 × 1080 with Keel 0.9.0, Controls 0.4.0, AGI 3.0.0, Rigging 1.0.1, and Pop-Out 2.1.0 together.

**Restored placement.** In Intro 01, we saved the panel at (492, 143) at 100% and restarted at 110%. Pop-Out restored the panel at (541.2, 157.3) px, and AGI restored the overlay. The panel ended at 1079.1 px and the buttons at 1062.6 px. The entire footer was visible in the menu. In mission, hovering over Move displays showed the aircraft ordnance tooltip even after activating the title. We left the obscured target unclicked. Dragging up exposed the buttons, and Move displays worked there.

On both systems, the body scrolled independently of the footer, and the locked overlay passed clicks through to Flight Deck. Resizing to 1600 × 900 and back, then transferring and returning the panel once, kept one instance, the capture ID, and the selected frame (2,390 on Windows and 1,013 on Proton). With three visible views, all shared intervals across 480 focused updates per platform were at least 250 ms. All four functional launches exited normally and released the controls once each. The Windows 100% run logged D3D11 allocation failures and a texture exception in the map rendering path. Its cause remains open.

**Proton indicator.** On a temporary 1280 × 720 output to the right, the pointer was at (160, 58) over the highlighted X. Noesis received one down. One CloseIndicator action reached the queue, dispatched with focus, passed the Ready gate, and applied to the active capture. The floating host emptied, the indicator was absent from both hosts, and the same recording advanced. We removed the guest output only after verifying dismissal.

**Proton responsiveness.** Direct Noesis 0.3.11.1 and the candidate each had fresh calibration, a separate prime, and five [matched cycles](recording-checks.md#measuring-the-preview-ui). We checked rendered frames independently and compared unrounded bounds. The table shows rounded median upper bounds in milliseconds from the Unity input event.

| Observation | Direct | Candidate |
|---|---:|---:|
| Next bookmark on Phases | 298.55 | 129.17 |
| Previous frame on Capture | 162.47 | 295.81 |
| Visible export acceptance | 297.08 | 130.37 |
| ZIP publication | 111.08 | 109.34 |
| Rendered export completion | 297.08 | 245.75 |

The lower bound for Previous frame was 1.8207×, above the 1.5× limit. The other 17 feedback and result medians passed. Only the first panel opening exceeded the 100 ms feedback advisory (164.27 and 180.86 ms). All results arrived within one second. All 60 measured host holds reached 95 ms. The shortest host holds were 95.43 and 95.20 ms, respectively. Unity recorded two shorter holds on direct (80.59 ms for Hide and 82.62 ms for Next bookmark). Both samples counted. Direct made 247 full refreshes and the candidate made 245. The candidate also made three bookmark and nine export feedback paints. All ten closed ZIPs matched their captures and passed independent checks. No rendered completion preceded publication.

Maxima are diagnostic. Display latency, p95, and startup remain unqualified for this build. The earlier failures, the Pop-Out-only transfer hang, and the [preview decision](../design/later-milestones.md#preview-decision-for-bundled-controls) remain open. This pass covered neither Pop-Out alone nor recovery. No #117 exception or #52 clearance applies.

#### Offline control and footer checks on 0.3.14.3

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · **Offline results.** The [combined failures on 0.3.14.2](#combined-regression-on-03142) stand. The [later retest](#combined-retest-on-03143) covers the same candidate.

The isolated six-file package came from [7ca046b](https://github.com/SEARATS/sp-sounding/commit/7ca046b17d89a6bada1a8b8c0e2d69c317166017) on [fd80a33](https://github.com/SEARATS/sp-sounding/commit/fd80a33df2091a53d3387a2a419e017ddafd3e72). Sounding.dll SHA-256 `86589a98a31198062f1c8b095547969ac555fcbf2e7aa9ebdc7130b24fa4d45c`. The .NET 10.0.402 Release build and PackageWorkshop completed without warnings or errors. Six XML documents parsed. The Windows CLI reported 0.3.14.3. The package check inspected the Windows and Linux x64 formats. Linux execution remains unverified.

**Mission HUD.** The installed build 26712472 layout puts the bottom strip in MainGameView's DisplayAreaGrid. BackgroundRectangle spans all six columns in a 32-unit row. The home panel maps the loaded, visible strip into its own coordinates, checks horizontal overlap, and leaves two layout units of clearance. The [placement fixture](../../tests/Sounding.Tests/PanelFixture.cs) retained the managed origin (492, 143). At 1920 × 1080 and 110%, the projected HUD top was 1044.8 px. The old 1062.6 px button bottom passed the screen check while intersecting the HUD. The new projected panel and button bottoms were 1041.7 and 1025.2 px. The 100% button bottom stayed at 984 px. We also exercised a changed or absent strip, smaller viewports, a lower drag, and return. The fixtures left actual hit ownership, scrolling, and transfer to the guest checks.

**Control feedback.** The [interaction fixture](../../tests/Sounding.Tests/FeedbackFixture.cs) drives production control renderers on simulated surfaces. On a 1 kHz clock with a shared refresh at 350 ms, Previous showed frame 2 and its corresponding details at 349, 350, and 351 ms in separate trials. The first and third needed one partial paint each. The middle used the full paint alone. Rapid navigation followed by Export reopened at frame 1 with one submission. The bookmark and publication boundary tests retained four shared updates per second on both 0.3.14.2 and 0.3.14.3. The warmed view checks allocated zero bytes with tiering disabled. Across 10,000 paired searches the new lookup read 130,000 memory entries and 100,000 merged marker entries with zero managed bytes. These counts exclude formatting and native rendering.

The fixtures also checked live pin release and rollover, cached pages and targets, scope invalidation, budget changes without graph writes, shortcuts, typed edits, annotation settlement, prompts, and stale attachments. New bindings, live indexes, timers, plots, and statistics keep the shared schedule. See the [architecture](../design/architecture-overview.md) and [reproduction steps](../building.md#check-the-capture-view-model).

**Test correction.** The initial full run stopped after 59 passing groups. The heartbeat fixture injected Dismiss before the shortcut-opened Discard prompt had attached. The capture remained frozen. [45587e0](https://github.com/SEARATS/sp-sounding/commit/45587e0944ee19a30e0d0bf80ce43f26ed019818) changes only that fixture. It checks refusal of unattached input, waits for the painted prompt and capture, and verifies dismissal and stale confirmation separately. All 74 recorder and package groups passed against the same six files. Offline checks establish neither rendered timing nor game pacing.

#### Combined retest on 0.3.14.3

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · **Blocked.** The [six-file build](#offline-control-and-footer-checks-on-03143) from [7ca046b](https://github.com/SEARATS/sp-sounding/commit/7ca046b17d89a6bada1a8b8c0e2d69c317166017) passed the focused footer and Previous frame checks. Both guests used Sounding.dll SHA-256 `86589a98a31198062f1c8b095547969ac555fcbf2e7aa9ebdc7130b24fa4d45c`. The [0.3.14.2 failures](#combined-regression-on-03142) stand separately.

**Scope.** Windows 11 first, then Ubuntu 26.04.1 under GE-Proton11-16 with the game-specific Mesa 26.0.3 and LLVM 21 profile. Both ran the Windows x64 player on build 26712472 with Keel 0.9.0, AGI 3.0.0, Rigging 1.0.1, and Pop-Out 2.1.0 at 1920 × 1080. The candidate bundled Controls 0.4.0. The [matrix setup](#331c--integrated-ui-matrix) identifies the loader, game scripts, and original comparison. Only the combined configuration ran. All ten player launches exited normally with one Keel release each. Protected files, the original Cloud preference after client restart, guest display topology, and the game graphics profile were verified. Both guests shut down normally.

**Mission footer and controls.** In Intro 01 at 100%, each footer button visibly responded to hover. The Windows 100% bounds probe hit an ambiguous property. Images and basic state cover that run. A typed public getter in the test observer supplied bounds from the planned Windows 110% restart onward. The game package stayed unchanged.

At 110% both guests retained the saved (541.2, 157.3) px origin. The panel bottom moved from 1079.1 px in the menu to 1041.7 px in mission. The three buttons ended at 1025.2 px, 19.6 px above the HUD. Center and two opposite edge hovers on each button reached the intended control without a HUD hover. Budget went 60 → 120 → 30 → 60 FPS. Move displays worked after return. Reset was hover-only. Scrolling moved Previous by 52.8 px with the footer fixed. Placement intercepted a Flight Deck click, and locking the overlay let it through.

One transfer and return per guest, a drag, and a 1600 × 900 resize and return kept one panel on one host with the same capture and selected frame (Windows 3,056 and Proton 2,232). The single Proton secondary X press reached the correct capture through the Ready gate, removed one indicator, and left recording active. Across 480 focused updates per guest with all three views visible, the shortest shared refresh intervals were 250.1186 ms on Windows and 250.1486 ms on Proton.

Both guests dismissed Discard, selected a phase, changed scope, and jumped from M0002 to Capture. Previous, Next, Previous, and Export took frames 2,602 → 2,601 on Windows and 1,340 → 1,339 on Proton. Independent ZIP and annotation checks matched both selections, capture IDs, and saved notes. On Proton, Next, Slowest, Latest, and Previous showed frames 6,629, 3,149, 6,629, and 6,628 with matching details on the 100% capture. A pending note survived a page switch, Original and Annotated showed the correct text after save, and Finish returned to Idle.

**Proton action timing.** Fresh [calibration and independent visual checks](recording-checks.md#measuring-the-preview-ui), separate primes, and five measured cycles per build compared direct Noesis 0.3.11.1 with 0.3.14.3. All 200 measured input edges per build counted, including first use. Each cell gives the median upper time bound in ms from Unity input, rounded for display. All 18 unrounded comparisons met 1.5× with uncertainty. The largest upper ratio was 1.105004× or less for the overlay result.

| Action | Direct feedback | Candidate feedback | Direct result | Candidate result |
|---|---:|---:|---:|---:|
| Open | 32.45 | 32.26 | 32.45 | 32.26 |
| Hide | 31.28 | 30.89 | 131.60 | 130.89 |
| Tab | 30.56 | 31.12 | 180.51 | 131.12 |
| Type | 15.90 | 15.66 | 15.90 | 15.66 |
| Overlay | 30.89 | 31.12 | 314.50 | 347.52 |
| Next bookmark | 30.77 | 30.89 | 320.43 | 130.91 |
| Previous frame | 30.40 | 31.08 | 246.62 | 131.10 |
| Export acceptance | 30.48 | 30.89 | 346.89 | 130.88 |
| Export completion | 30.48 | 30.89 | 347.08 | 147.84 |

Previous updated the selected frame and details in the command frame on all five candidate attempts. The usable result appeared on the next recorded render, before the next full refresh. Each of the ten ZIPs reopened with the correct capture, penultimate frame, CRC, and eight content hashes. No observed completion preceded publication. The median upper bound for the file move was 108.47 ms on direct and 110.19 ms on the candidate. All results were under 415 ms. No long-running progress case occurred. Only Open exceeded the advisory 100 ms feedback threshold, peaking at 149.26 and 220.26 ms. Maxima are diagnostic. All 60 host holds met 95 ms. Unity measured three shorter holds, including the candidate's last Previous at 87.03 ms. All counted.

**Cadence uncertainty.** Direct had 244 full passes and the candidate had 245 plus 64 targeted updates. The strict observer entry check flagged one 249.9909 ms gap. Entry and return bracket the [clock read](../../src/Sounding/CaptureViews.cs). The sample separation lies between 249.9873 and 250.0114 ms, so the exact gap remains unverified. Every five consecutive full passes spanned at least 1000.1474 ms on direct and 1009.6619 ms on the candidate, including uncertainty. Neither recorded a fifth full pass in one second.

**Open at .3.** Windows logged D3D11 texture creation failures at both scales and a null texture exception at 100%. See the [full log counts](#offline-review-of-the-end-shortcut). In the 110% Windows export, P0001 was truncated without an end marker after the driver requested Ctrl+Shift+E. Both guests retained B and E in the archived configuration. Exact input receipt and focus at the key edge were unobserved. Proton completed P0001 with Phases visible and an additional 750 ms before End. The two paths differ. Preserve both results without attributing a cause. The Pop-Out-only Wine/X11 hang, earlier matrix failures, untested controls, and missing comparisons remain open. This pass supplies no Windows timing, p95, startup, pacing, or display-presentation qualification. The original limits, including 2× for shared startup, still apply. No #117 exception, fallback decision, or #52 clearance follows.

#### Offline review of the End shortcut

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · **Blocked.** Reviewed [821bd62](https://github.com/SEARATS/sp-sounding/commit/821bd623d579748858d3f6322f65349495c3811d) with the fixture additions below. All six [0.3.14.3 files](#offline-control-and-footer-checks-on-03143) matched all five staging manifests. No product change or new retail run.

**Windows, both mods, 110%.** The driver requested B, M, M, and E with Ctrl+Shift on Capture. It specified a 150 ms hold and a 620 ms pause between chords. The log timestamps each batch before dispatch. Snapshots after each batch showed focus and no Sounding edit. The End image still showed “Bookmark added.” The recording contains a 704.444 ms interval at frame 2,818, from 311.5781 to 1016.0221 ms after M0003. A whole press could fit between input polls. Neither the actual E transitions nor the polls are timestamped in this trace.

The [shortcut](../../src/Sounding/Plugin.cs) samples current key state in LateUpdate. The [gate](../../src/Sounding/InvestigationControls.cs) requires a fresh, unambiguous chord, application focus, and no active Sounding editor. Keel must report Ready. A prompt blocks the command. Keyboard End takes the innermost active phase. The button binds to its painted target. The [recorder](../../src/Sounding/CaptureSession.cs) creates a bookmark on success. [Stop](../design/controls.md#19--unfinished-phases-interrupted-recordings-and-phase-retention) closes an open phase at cutoff without inventing a marker.

Both final ZIPs passed strict validation and reopened with their saved selections. Each contained one P0001. Frame numbers on markers identify the latest recorded frame.

| Archived sequence | Start, then ordinary bookmarks | End and subsequent bookmark | Reopened selection |
|---|---|---|---:|
| Windows on Capture | M0001 at 2,552, M0002 at 2,602, and M0003 at 2,798 | No explicit End. The next Mark created M0004 at 2,986. Stop truncated P0001 at tick 4,698,329,200. | 2,601 |
| Proton on Phases with 750 ms extra before E | M0001 at 1,309, M0002 at 1,340, and M0003 at 1,490 | M0004 completed P0001 at 1,548. The next Mark created M0005 at 2,155. | 1,339 |

**Binding overlap.** Both saved game profiles assign Left Ctrl+Left Shift+E to formation EMCON and Left Ctrl+Left Shift+S to formation surface search radar. Shift+M is a Formation Manager binding. That window appeared between both pairs of images. The archives cannot establish which game commands ran, modifier sides, focus at the edge, or why Windows lacked an End. The different Proton sequence cannot isolate any one variable.

**Offline checks.** The [panel fixture](../../tests/Sounding.Tests/PanelFixture.cs) drove B, M, M, E, and M through the plugin with simulated keyboard, focus, editing, and Keel state. Both tabs completed at M0004 on a sampled, eligible E. A press between polls, no sampled release after M, lost focus, editing, startup, report ownership, and a prompt each left the phase active until Stop. All seven produced the same missing End and ordinary M0004. These are possible paths. The [model fixture](../../tests/Sounding.Tests/InvestigationControlsFixture.cs) separately checks held and conflicting chords, prepared text, stale clicks, and hidden-panel use.

**Refresh.** The unchanged entry check still fails on candidate frames 2,305 and 2,320. The [10 MHz fixture](../../tests/Sounding.Tests/CaptureViewsFixture.cs) rejected sample gaps of 2,499,909 and 2,499,999 ticks and admitted both views once at 2,500,000. The [retail brackets](#combined-retest-on-03143) straddle the boundary. Seven adjacent pairs on direct and six on the candidate have lower bounds below 250 ms. Only one entry gap fell below it. The rolling counts stand independently. A direct trace of the stored shared tick would resolve the measurement ambiguity on a future run.

**Windows log correction.** The earlier filter counted lines matching `Exception|^Error`. It missed D3D11 failures at **both** scales. Each original 100% player log had one null texture exception with MapGeometryLayer on the stack. Neither 110% log contained that exception. The table counts individual `8007000e` texture creation failure lines once per launch.

| Combined build | 100% | 110% |
|---|---:|---:|
| 0.3.14.2 | 8 | 18 |
| 0.3.14.3 | 17 | 2 |

The 0.3.14.3 110% log names a 2400 × 2400 staging texture and a 4096 × 4096 RenderTexture. These lines lack timestamps. Host commit pressure, the earlier terrain and World View observations, the hitch, and the missed End remain separate. Keep the [original matrix and #64 limitations](#mission-and-window-checks), [0.3.14.2 failures](#combined-regression-on-03142), [focused confirmations](#combined-retest-on-03143), and [preview criteria](../design/later-milestones.md#preview-decision-for-bundled-controls) separate. No #52 clearance.

#### Independent modifier and gate checks

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · **Blocked.** Extended the [nine cases at 91c9d80](https://github.com/SEARATS/sp-sounding/commit/91c9d80de3076abf44abd8b9969f6dbad3a27394) with five simulated key sequences. The [test keyboard](../../tests/Sounding.Tests/StartupTestHost.cs) now supplies Ctrl, Shift, and two letters independently. The [panel fixture](../../tests/Sounding.Tests/PanelFixture.cs) counts the plugin's own Keel reads during the End attempt, excluding prompt setup and dismissal. All 14 cases passed in Release. No change to the runtime, bindings, or tested 0.3.14.3 package.

| Simulated samples around E | Keel reads per case | Observed result |
|---|---:|---|
| Eligible on Capture or Phases, a sample of just Ctrl+Shift between M and E, or Shift joining Ctrl+E | 1 | End at M0004, then ordinary M0005 |
| Entire press between updates, no sampled release after M, lost focus, active editor, missing Ctrl, missing Shift, or simultaneous M and E followed by E alone with modifiers | 0 | Ordinary M0004, then truncation at Stop |
| Startup pending, Keel report open, or a Sounding prompt | 1 | Ordinary M0004, then truncation at Stop |

**Limits of the archives.** Both [final recordings](#offline-review-of-the-end-shortcut) retained all bookmarks. Their only frame discontinuity preceded frame 1. Both 480-update focus series ended before Begin. The later snapshots cannot establish focus, modifier state, or gate reads at E. Ten different simulated paths yielded the Windows marker sequence. The separate Proton success used a different tab and delay.

**Host and guest observations.** Host event 2004 recorded 232.21 MiB of free commit 257.23 seconds before the Windows M and E batch and 252.27 MiB 82.50 seconds after it. Neither sample measures the key edge. The guest's process samples around frame 2,818 were 1,154.43 ms apart. Private bytes rose by 52.67 MiB, and the graphics memory counter was unavailable. These observations do not establish paging, a graphics memory limit, or the cause of the hitch, texture failures, or missed End.

#### Focused Windows observations on 0.3.14.3

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · **Blocked.** The unchanged six-file [7ca046b package](https://github.com/SEARATS/sp-sounding/commit/7ca046b17d89a6bada1a8b8c0e2d69c317166017) ran with both mods on Windows at 1920 × 1080 in Intro 01. Sounding.dll SHA-256 `86589a98a31198062f1c8b095547969ac555fcbf2e7aa9ebdc7130b24fa4d45c`. External diagnostics accompanied the [ea1b944 checkout](https://github.com/SEARATS/sp-sounding/commit/ea1b9442f12bb54f58d554a42a8957e74e1d2548). An earlier launch stopped at the briefing before entering the playable mission. Exclude it from the following two mission runs.

**End completed, and game commands also ran.** On the 110% Capture tab in Continuous mode, the driver sent Ctrl+Shift with B and M, then M and E, then M followed by a click on Stop now. It requested 150 ms holds and 620 ms pauses within batches. Batch starts were 8.84 and 8.77 seconds apart here, versus 4.13 and 3.82 seconds [previously](#offline-review-of-the-end-shortcut). Each letter was down for ten polls. On Unity frame 22,966 the device reported left Ctrl, left Shift, and E. The latch accepted End with focus, no editing, and no competing Sounding chord. Keel returned Ready. The panel had no prompt, owned the capture, and targeted P0001.

| Input | Recorder frame | Applied marker | Game method entered before the Sounding poll in the same Unity frame |
|---|---:|---|---|
| B | 2,309 | M0001 began P0001 | None of the four observed |
| M | 2,358 | M0002 | `ToggleFormationManagerWindow` |
| M | 2,838 | M0003 | `ToggleFormationManagerWindow` |
| E | 2,887 | M0004 completed P0001 | `ToggleEmcon` |
| M | 3,364 | M0005 | `ToggleFormationManagerWindow` |

Formation Manager appeared. Method entry alone cannot establish the resulting sensor state. The [shortcut conflict check](../design/controls.md) remains open. The [original filename](../../src/Sounding.Client/RecordingPart.cs#L149-L152) was required for strict validation. A renamed copy failed with identical bytes. The closed ZIP matched the five manual marker IDs, ticks, frames, and capture ID. Strict validation passed, and original review reopened P0001 as Completed with 578 of 578 frames. ZIP SHA-256 `f97bfdc8ab4b356930e7b2a93c430ad08889ed78fabddcff656ef721b363f7fd`. This instrumented success leaves the earlier Windows truncation unexplained. Keep the different Proton sequence separate.

**Shared refresh clock.** The diagnostic read the stored [lastRefresh](../../src/Sounding/CaptureViews.cs#L40-L55) after each accepted update at 10 MHz. It matched full paints separately from targeted feedback. An offline controlled clock produced a 249.9909 ms synthetic entry gap with exactly 250 ms between stored ticks. The model rejected actual 249.9909 and 249.9999 ms gaps. Keep the quarter-second gate and the original Proton entry assertion failure. Windows cannot supply the missing historical ticks.

| Scale | Full updates and matching paints | Shortest stored gap | Shortest span of five | D3D11 creation failures with 8007000e | World View in the mission |
|---|---:|---:|---:|---:|---|
| 100% | 53 | 250.0198 ms | 1,016.9674 ms | 12 | Ship and water visible |
| 110% | 271 | 250.0123 ms | 1,001.2119 ms | 16 | Blank below the scale through export |

The 110% trace recorded seven targeted updates separately. An overlapping 480-update sample with three visible views had 30 intervals of 250.0311–267.4516 ms. These functional samples are independent of the matched timing series and provide no presentation measurement.

**Layout.** Budget, Move, and Reset received hover with no HUD hover at either scale. Footer clearance before dragging was 152.0 and 19.6 px respectively. No Reset activation. The 110% panel retained its origin at (541.2, 157.3) px. The overlay appeared at (1441.0, 367.4) px versus (1346.4, 314.6) previously. This run moved the panel and applied the six saved coordinates between launches. It omitted the earlier overlay drag, so the placement histories differ.

**Rendering was blocked at this checkpoint.** Both maps showed terrain. Across ten 110% captures the same 228 × 155 area of the half-size World View image contained a single color. The earlier 110% mission image contained 730 colors there. The complete logs also showed a separate 100% shader resource view failure (80070057) and no null texture exception at either scale. Samples during the two runs showed at least 64.93 GiB of host and 9.43 GiB of guest commit headroom. No new host exhaustion warning appeared. The guest graphics budget was unavailable. Log length samples only bound when lines became visible. The failing resource owner, cause, and relationship to the blank view remain unresolved.

#### Focused shortcut and refresh checks on 0.3.14.4

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · [Tested implementation dfe9024](https://github.com/SEARATS/sp-sounding/commit/dfe9024fb407d9e90b83723c7c419b5a40a41e33) · **Blocked**

The working tree at `a3390d0` plus the changes committed as `dfe9024` produced Sounding.dll SHA-256 `8dd85bb848c20e297102a66473f15f3865c4a227ba87c3306e5686bef6b29f95`. All 230 build inputs matched after normalizing five embedded XAML files to LF. The build, six-file package, 74 offline groups, nine focused reruns, and controlled view check passed. A separate BepInEx check saved and reopened five temporary profiles with all seven values intact. Fresh, legacy, explicit, rearranged, and disabled profiles gave 0, 4, 7, 0, and 0 overlap warnings respectively. Recovery coverage here is offline only.

An earlier 0.3.14.3 fixture run failed the combined Save and Finish assertion for a newer draft. Six panel repeats and a full rerun passed. We split the assertion to distinguish capture retention, draft state, and message text. The cause remains unknown. The first 0.3.14.4 focused wrapper also split a command argument and printed usage. The focused results above used one argument per switch.

**Input.** Sea Power can recognize a binding before Sounding polls, including a pair with another modifier held. Filtering in Sounding after that point cannot undo an action. Intercepting the game's input could suppress an independent command. We changed the seven [defaults](../guides/user-guide.md#keyboard-reference), preserved saved choices, and added warnings. We screened the physical keys against the installed game bindings, Keel, AGI, and Pop-Out. Local rebinding and keyboard layouts still need consideration.

All three launches used the same six files, Sea Power build 26712472 (scripts SHA-256 `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`), Keel **0.9.1**, Controls 0.4.0, Rigging 1.0.1, AGI 3.0.0, and Pop-Out 2.1.0. Each player exited normally and released Sounding controls once. The temporary diagnostic assemblies were outside the package. Keel had updated since the earlier 0.9.0 checks.

| Focused check at 1920 × 1080 | Result |
| --- | --- |
| Windows 100%, Red Sea Breakout | Stop froze the capture. Declining Discard preserved frame 20,384 after moving the panel. Reset locked the displays, retained the managed overlay origin, and allowed a Flight Deck click through. The input observer reached its time bound with one fault. Use the saved UI observations for this check. |
| Windows 110%, same mission | After matched drags, managed panel and overlay origins scaled from (492, 143) and (1224, 286) to (541.2, 157.3) and (1346.4, 314.6). The footer cleared the HUD by 19.6 px, with hover on Budget, Move, and Reset and no HUD hover. At 100% the initial clearance was 152 px. |
| Windows phase and export at 110% | One End chord completed P0001 at M0004, frame 1,131. M0005 at frame 1,608 was an ordinary bookmark. Previous selected frame 1,675, matching the export. Strict validation and original review passed. ZIP SHA-256 `8ea9ee6bf29070b304702eefb24c8e5b2b6c907beac7f22c7bf211d254707890`. |
| Ubuntu 26.04.1, GE-Proton11-16, WineD3D, Mesa 26.0.3, main menu | One panel-to-overlay transition, no transfer. At 10 MHz the stored ticks moved from 964,191,026 to 966,852,699 across the transition (266.1673 ms). All 100 full updates matched paint records on one model. The minimum stored gap was 250.0054 ms, the minimum entry gap was 250.0053 ms, and the shortest five-update span was 1,000.3662 ms. |

The Windows phase trace paired 160 shared updates with 160 paint records, kept eight targeted updates separate, and had a 250.0096 ms minimum stored gap. The sequence recorded 36 successful host key calls. The initial whole-trace check rejected five FollowCamRotation key-downs. The game binds that input to Mouse0. All five matched distinct panel clicks outside the chords. Two mouse-only clicks reproduced two entries and two keyboard-only toggles reproduced none. The separate keyboard check found no unexpected game action or monitored Formation Manager, EMCON, or radar dispatch on the chords. Camera motion and independent game-only commands were not measured. The earlier Windows truncation, separate Proton completion, and older shortcut conflict remain distinct. The historical 249.9909 ms Proton entry failure stands. Its stored ticks remain unknown. The 250 ms limit is unchanged.

**Rendering was blocked at this checkpoint.** The same unobscured 138 × 155 region in the half-size Windows captures had one RGB565 value across nine 100% samples and 474–476 values across eleven 110% samples showing a ship. The previous monitored run showed the opposite result. Full player logs recorded 10 and 8 D3D11 allocation failures respectively. The two bounded graphics traces closed with 539 and 266 records, zero drops, and zero observer faults. They reported successful AGI four-sample RGBA8 targets (768 × 412 and 845 × 453), successful map geometry targets, and no observed Pop-Out target requests. The failing log entries specified one sample. Unity reported 16,453,632 and 19,904,820 bytes for the two AGI textures. The observers saw release and recreation of the 100% geometry targets during resizing. They stopped before scene teardown. The callbacks missed the errors and the guest graphics budget was unavailable. The failing allocation owner and the cause of the blank view remain unresolved.

The original configurations, graphics settings, protected files, and Steam inventories were verified before shutdown. Both guests shut down normally. This was an instrumented functional check. It adds no matched performance qualification or display-presentation measurement. Keep the prior failures, separate smoke confirmations, Wine/X11 stall, and missing comparison, compatibility, and recovery checks open. No #117 exception applies. [The remaining gates](planned-tests.md) then blocked #118 and #52.

#### Windows World View comparison on 0.3.14.4

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · [Tested implementation dfe9024](https://github.com/SEARATS/sp-sounding/commit/dfe9024fb407d9e90b83723c7c419b5a40a41e33) · **Blocked**

**World View can fail without Sounding. Whether loading Sounding makes it worse remains open.** Each row represents one fresh start of Red Sea Breakout on Windows 11 Pro 10.0.26300.10251 at 1920 × 1080, with the same software versions as the [focused checks](#focused-shortcut-and-refresh-checks-on-03144). Keel 0.9.1, Rigging 1.0.1, AGI 3.0.0, and Pop-Out 2.1.0 stayed installed. The game settings matched after excluding scale and the mod list. The absent control excluded Sounding and its bundled Controls. Idle and recording used the same six files and Sounding.dll SHA-256 `8dd85bb848c20e297102a66473f15f3865c4a227ba87c3306e5686bef6b29f95`. We checked the assembly inventory at the menu, during the mission, and after returning. The package rerun passed 74 offline groups. Each loaded player released the controls once. Both absent players recorded zero releases. All exited normally. The final inventory matched all protected files and 315 Steam entries, Cloud was up to date after restarting the client, and both guests were off.

After pausing, we checked the initial Yorktown view and sampled at 34, 52, and 70 seconds. Idle windows stayed closed. While recording, the panel stayed open and the overlay was hidden, shown, and hidden again. Each row had the same World View outcome across all four images. Counts cover the entire Player log, including work outside the observation interval. The format 27 column counts only single-sample failures at full World View size within the allocation total.

| Scale | Sounding | World View | 8007000e | Format 27 | 80070057 | Null resolve warnings | Peak private MiB during observation |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| 100% | Absent | Visible | 0 | 0 | 0 | 0 | 4,353.3 |
| 100% | Idle | Blank | 26 | 3 | 1 | 23,016 | 4,453.6 |
| 100% | Recording | Visible | 5 | 0 | 1 | 0 | 4,471.3 |
| 110% | Absent | Blank | 19 | 1 | 0 | 0 | 4,384.3 |
| 110% | Idle | Blank | 24 | 3 | 0 | 0 | 4,620.7 |
| 110% | Recording | Blank | 29 | 4 | 0 | 29,800 | 4,467.5 |

- **World View.** In these six starts and the four earlier observations, every blank view coincided with a full-size format 27 failure. No visible view did. AGI shared one four-sample target between its camera, displayed texture, and brush at 768 × 412 or 845 × 453. Unity reported R8G8B8A8_UNorm and 16,453,632 or 19,904,820 bytes respectively. These sizes do not establish residency. The observer recorded creation and release, and camera callbacks continued without missing frames. Sampled full-size Amplify temporaries used a different managed format. The failing single-sample native request has no timestamp or handle tying it to a particular pass. Successful callbacks do not establish valid pixels.
- **Other rendering failures.** The common terrain crop matched in all 24 images. A separate map strip at 100% lost detail in both loaded runs. At 110% the windows covered that strip. A null native texture pointer in the map geometry layer occurred once absent at 110% and once idle at 100%. The 2400 × 2400 allocation and shader resource view failures occurred in both loaded 100% runs. Only idle 100% and recording 110% logged repeated null resolves. In each, the total equaled four times the camera frame count. This ratio does not identify the caller.
- **Resource use.** Peak private memory rose in all four loaded observations. Two adapters matched the device IDs. Both returned equal per-process readings throughout each sample window. Local usage peaked between 6,959 and 7,022 MiB against a 23,557 MiB budget. We could reproduce ambiguity in adapter selection. The earlier failed query, missing process GPU counters, and allocation-time headroom remain unresolved. Fixed launch order, additional input tracing in the recording runs, and one start per condition preclude a frequency estimate or a finding of no material worsening.
- **Sounding.** On fresh layouts the panel cleared the HUD by 137 and 42.7 px. Both runs recorded Begin, Mark, and End, completed P0001 at M0003, stopped, selected the previous frame, and exported. Strict validation and original review passed. Each full trace failed on five FollowCamRotation downs aligned with the five panel clicks. Both separate keyboard checks passed. Camera movement remains unverified.

| Scale | Full updates and matching paints | Minimum stored gap | End frame | Selected and exported frame | ZIP SHA-256 |
| --- | ---: | ---: | ---: | ---: | --- |
| 100% | 328 | 250.0026 ms | 3,549 | 3,597 | `f18f5c4ca4dbe8ab00a097ea8e442867b2d34ccb0ef179fe2748564c769c499d` |
| 110% | 325 | 250.0116 ms | 3,520 | 3,568 | `5f9f71618f16e68a769578b94f790ee4ce24f4d858b6e3aa650a47360c0268cf` |

**Loader limitations.** BepInEx 5.4.23.2 reported a Unity log writer failure once at line 1 in every launch, before Keel or Sounding loaded. Pop-Out reported the unavailable Task Force hull pricing patch once in each launch, including both controls, with the same two missing-field warnings. We accept these diagnostics as upstream limitations for this comparison. They reproduced independently, showed no increase, and left full Player logs and Sounding’s tested operations verifiable. Campaign pricing itself was outside this test. Keel’s What’s New card labeled the bundle Sounding 0.4.0 on the first loaded start. Its detailed report and assembly inventory distinguished Controls 0.4.0 from Sounding 0.3.14.4. Keep the card discrepancy open.

The 250 ms limit stands. Preserve the 249.9909 ms entry failure with unknown stored ticks and the separate Proton stored-tick pass. This visit did not test Proton, transfer, recovery, or matched performance. The rendering failures and Wine/X11 stall remain unattributed. The [remaining gates](planned-tests.md) then blocked #118 and #52.

#### Reverse Windows rendering comparison on 0.3.14.4

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · [Implementation dfe9024](https://github.com/SEARATS/sp-sounding/commit/dfe9024fb407d9e90b83723c7c419b5a40a41e33) · **Blocked**

The 100% control reproduced blank World View, lost regional map detail, the 2400 × 2400 texture and shader view failure, and persistent null resolves without Sounding or Controls. The 110% idle run had a different failure in the map renderer and a higher warning rate. We cannot rule out material worsening by Sounding.

We used the [previous comparison](#windows-world-view-comparison-on-03144) as the reference for each row. All six Windows attempts used the same game build, loader, mods, diagnostic observer, and corresponding starting INI bytes. The six-file package was unchanged. Sounding.dll SHA-256 was `8dd85bb848c20e297102a66473f15f3865c4a227ba87c3306e5686bef6b29f95`. Keel, Rigging, AGI, and Pop-Out stayed present. In Red Sea Breakout at 1920 × 1080, we paused the initial Yorktown view 15.00–15.02 seconds after Play and checked the initial scene and samples at 34, 52, and 70 seconds. Each row kept its initial World View outcome throughout.

| Attempt | Scale | Sounding | World View | 8007000e | Full-size format 27, one sample | 80070057 | Null resolves / camera frames | Peak private MiB |
| ---: | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 100% | Recording | Visible | 0 | 0 | 0 | 0 / 7,271 | 4,412.6 |
| 2 | 100% | Idle | Visible | 0 | 0 | 0 | 0 / 6,500 | 4,575.9 |
| 3 | 100% | Absent | Blank | 33 | 4 | 1 | 25,652 / 6,413 | 4,381.4 |
| 4 | 110% | Recording | Visible | 0 | 0 | 0 | 0 / 7,200 | 4,437.1 |
| 5 | 110% | Idle | Blank | 73 | 6 | 1 | 38,808 / 6,468 | 4,452.0 |
| 6 | 110% | Absent | Visible | 10 | 0 | 0 | 0 / 6,443 | 4,417.0 |

**Decision after attempt 3.** The 100% loaded runs retained the 29-color regional strip. The absent strip was a single pale color. The earlier order had shown the opposite pattern. No repeatable loaded-only loss or deterioration on activation emerged. The written review supported continuing to distinguish warning severity and map content at 110%, where all previous views were blank and the strip was covered. Both recording runs kept one advancing capture through overlay hidden → shown → hidden and stopped normally. Idle stayed closed. We omitted the prior phase, selection, export, and shortcut exercises. All six players exited normally with one controls release when loaded and zero when absent.

**Maps and warnings.** Upper terrain matched throughout. After the timed interval, moving only Unit Status exposed a 38 × 34 regional patch. At 110%, recording and absent matched at 70 colors. Idle showed one dark color. This observation leaves the covered interval open. The idle camera and display targets agreed, but the AGI brush reference stayed zero in all 128 active-target samples. The original brush check failed. The Noesis pointer exception came through `RenderedLayer.ReplaceTexture`. The absent exception came through `MapGeometryLayer.ReplaceTexture` with a visible ship and detailed post-move map. Keep these paths separate.

The two nonzero full-log ratios were four and six resolves per observed camera frame. In the common image windows, sampled log growth gave approximately 3.97 and 5.95 per matching opaque callback. File offsets placed all new allocation errors in the logs before the first scene images. Buffering, unknown native handles, and the absence of per-request timestamps prevent assigning a caller or failure time. Both DXGI matches agreed within each sample window. Process GPU counters remained unavailable. The maximum camera callback intervals were longer while recording, with different instrumentation and post-observation work. These observations do not measure presentation latency or establish a pacing regression.

**Disposition.** Keep rendering severity, native ownership, and the Keel 0.4.0 change card open. The detailed report and assemblies confirmed Sounding 0.3.14.4 and Controls 0.4.0. Only the previously accepted loader diagnostics retain their limited disposition. Two ordered observations per condition cannot exclude intermittent contributions. No Proton visit, transfer, recovery, or timing qualification. The [remaining checks](planned-tests.md) then blocked #118, phase [#94](https://github.com/SEARATS/sp-sounding/issues/94), and #52.

#### Stage A offline rendering analysis

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · [Tested implementation](https://github.com/SEARATS/sp-sounding/commit/dfe9024fb407d9e90b83723c7c419b5a40a41e33) · [Stage tracker](planned-tests.md#windows-rendering-investigation-for-118)

**Stage A complete. Rendering was blocked at this checkpoint.** Rechecked the unchanged six-file 0.3.14.4 package at evidence head `611aba6`. Sounding.dll SHA-256 was `8dd85bb848c20e297102a66473f15f3865c4a227ba87c3306e5686bef6b29f95`. The package suite passed 74 checks, and nine focused invocations passed separately. This was an offline review of retained Windows observations. Neither guest ran.

**World View.** We checked the complete Player logs against the same ship and terrain regions. In each visit, a blank ship region coincided with at least one single-sample format 27 allocation failure at the World View dimensions. Every visible ship region lacked that exact failure. Format 27 failures at other sizes also occurred with a visible ship. The table lists counts per player in the order shown. The older visits have one retained comparison image per player. The two orders on 0.3.14.4 have four primary images per player.

| Windows evidence | Conditions | Full-size format 27 failures | Blank conditions |
| --- | --- | --- | --- |
| Monitored 0.3.14.3 | 100%, 110% | 0, 3 | 110% |
| Focused 0.3.14.4 | 100%, 110% | 1, 0 | 100% |
| [First order](#windows-world-view-comparison-on-03144) at 100% | Absent, idle, recording | 0, 3, 0 | Idle |
| First order at 110% | Absent, idle, recording | 1, 3, 4 | All three |
| [Reverse order](#reverse-windows-rendering-comparison-on-03144) at 100% | Recording, idle, absent | 0, 0, 4 | Absent |
| Reverse order at 110% | Recording, idle, absent | 0, 6, 0 | Idle |

The 768 × 412 and 845 × 453 failures reached the logs before the initial images in the two ordered comparisons. The observed AGI camera and display shared a four-sample texture. The single-sample failures lack a native resource ID and caller. The association cannot establish which allocation failed, its exact time, or why. The reverse 110% absent run showed the ship despite zero reported bytes for subsequent full-size Amplify temporary textures. That reading alone cannot identify a blank view.

**Two paths to check separately.** AGI assigns `_rtBrushOf` after constructing a Noesis texture source and brush. A caught draw error can lead to a transparent draw. Debug tracing was off, so a zero sampled reference cannot identify the branch. Separately, the game layers `RenderedLayer` and `MapGeometryLayer` store the incoming texture reference before wrapping it. A failed wrap can leave that reference in place. A later draw without a resize can skip replacement when the reference matches. The saved traces cannot tell whether that happened. The reverse 110% idle exception reached `RenderedLayer`. The other three map exceptions in the two orders reached `MapGeometryLayer`.

**Sounding and Controls.** Startup checks the running Controls release and performs catalog discovery before manual recording. The idle path returns before constructing a panel when the windows are closed and recording is inactive. The inspected Sounding and Controls assemblies contained no direct render target allocation matching these failures. Startup work and indirect rendering through the game and UI remain possible contributors. Keep the four- and six-resolve cases separate. No new upstream acceptance, timing exception, or retail clearance.

**Private observer 0.1.7.** The separate diagnostic build passed offline checks for 28 observation points, 56 missing or extra site cases, bounded output, and synthetic trace handling. It observes existing pointer results without issuing additional native pointer queries. Live binding, observer overhead, and the failure mechanism remain unverified.

#### Stage B offline rehearsal

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · [Stage tracker](planned-tests.md#windows-rendering-investigation-for-118) · [Tested implementation](https://github.com/SEARATS/sp-sounding/commit/dfe9024fb407d9e90b83723c7c419b5a40a41e33)

**No new retail evidence.** At [evidence head b34d401](https://github.com/SEARATS/sp-sounding/commit/b34d40171fb33eb89b7cffdbff6f4ac33f2f7c7b), all six 0.3.14.4 package files matched. Sounding.dll SHA-256 was `8dd85bb848c20e297102a66473f15f3865c4a227ba87c3306e5686bef6b29f95`. The separate observer 0.1.7 matched its recorded hash and passed the 28 site checks and 56 drift controls.

The first offline package run stopped with “Unable to remove the file to be replaced” between the checkpoint reader and recording outcome pass markers. The cause remains open. Three separate `--recovery` invocations passed, including the recording outcome checks. A separate full run passed 74 groups, and nine focused invocations passed. Retain the original failure separately.

The in-memory rehearsal checked ordered staging, review after each request, and normal return after zero, one, or two requests. It rejected 61 invalid cases. The probe and inventory checks rejected 24 more. Retained 110% images and logs reproduced the [reverse comparison](#reverse-windows-rendering-comparison-on-03144) measurements for idle and absent players separately. Synthetic traces distinguished a textured submission, a catch followed by transparency, and separate failures to publish live map and geometry textures. Neither guest ran. Actual observation coverage, interference, rendering severity, and all outstanding acceptance checks remain open.

#### Stage B dispatch and early return checks

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · [Stage tracker](planned-tests.md#windows-rendering-investigation-for-118) · [Evidence base](https://github.com/SEARATS/sp-sounding/commit/2da04be257fe41444fc387102526950d8e118249) · [Tested implementation](https://github.com/SEARATS/sp-sounding/commit/dfe9024fb407d9e90b83723c7c419b5a40a41e33)

**Offline only.** Both guests stayed off. The isolated six-file 0.3.14.4 package matched again, including Sounding.dll SHA-256 `8dd85bb848c20e297102a66473f15f3865c4a227ba87c3306e5686bef6b29f95`. The separate observer 0.1.7 matched SHA-256 `c7d1bc56619e2011969bffc6ee6fbaa16e301875bcad70b7a5e063fa7fce1e63` and passed the binding checks. The earlier [file-replacement failure](#stage-b-offline-rehearsal) remains unexplained. A fresh isolated `--recovery` fixture passed before the package suite passed 74 groups. All nine focused invocations passed separately.

The PowerShell rehearsal wrote and reread each debit before sending one synthetic request to a private file. It covered 23 paths through zero, one, or two requests, including an uncertain start, interrupted play, and an unused second arm. A separate file exercise caught a mistake in the return logic for the rehearsal. After a partial stage it treated untouched originals as replaced. The corrected exercise checks which originals were actually set aside. All six synthetic file scenarios returned identical inventories and rejected archive drift, a destination collision, and a source mismatch.

We rechecked the two retained reverse-order 110% players separately. The idle log contained 73 occurrences of `8007000e` across 71 RenderTexture failures, one buffer failure, and one 2400 × 2400 texture failure. The matching shader view failed with `80070057`. All six exact 845 × 453 format 27 single-sample failures appeared in log growth between 19.789 and 18.779 seconds before the initial image. The absent log had ten RenderTexture failures and no exact match. These are buffered arrival bounds. Native timing, ownership, and material worsening remain open.

The journal has no live transport. Guest staging, input, observer coverage, client behavior, and actual return remain untested for this proposal. Neither the rehearsal nor the earlier comparisons qualify a UI cell or a timing result.

#### Stage B Windows visit stopped before launch

[#118](https://github.com/SEARATS/sp-sounding/issues/118) · [Phase #94](https://github.com/SEARATS/sp-sounding/issues/94) · [PR #210](https://github.com/SEARATS/sp-sounding/pull/210) · [Stage tracker](planned-tests.md#windows-rendering-investigation-for-118) · [Tested implementation](https://github.com/SEARATS/sp-sounding/commit/dfe9024fb407d9e90b83723c7c419b5a40a41e33)

**23 December 2026. One Windows visit closed with zero of two requests spent.** The grant ended at shutdown. Neither 110% arm ran. Ubuntu stayed off. No graphics, timing, or UI acceptance result changed.

At local documentation revision `d7ca174bc6f1de7466fe9af910679bb191061a6c`, the six isolated 0.3.14.4 files matched. Sounding.dll SHA-256 was `8dd85bb848c20e297102a66473f15f3865c4a227ba87c3306e5686bef6b29f95`. The separate observer 0.1.7 matched SHA-256 `c7d1bc56619e2011969bffc6ee6fbaa16e301875bcad70b7a5e063fa7fce1e63`. All 28 binding sites and 56 drift controls passed offline. The [first file-replacement failure](#stage-b-offline-rehearsal) remains unexplained. A fresh isolated recording outcome check passed, followed by 74 package groups and nine separate focused invocations.

The disconnected PowerShell 7 rehearsal exercised zero, one, and two requests, including an uncertain send, interrupted input, and partial file staging. The first live guest status check rejected a fractional sampling interval. Windows PowerShell 5.1 parsed it as `Decimal`, which the initial reader did not accept. The diagnostic named the field `gap`. The first 51 consecutive samples showed a maximum interval of 1.2842471 seconds. The test stopped before deployment, Cloud isolation, or any launch. A corrected reader accepted the guest's numeric type for normal return with unchanged limits. Independent checks rejected 11 invalid cases.

The fresh protected ZIP reopened with 353 matching files, including the patcher and three logs. After normal Steam exit, the same files and all 315 Steam inventory entries matched. No game process, app transfer, conflict, or Cloud switch change was observed. The guest collector closed before normal shutdown. The host collector closed after both guests reported Off. All 263 guest samples showed sync enabled. Both files matched their close receipts, with 321 host samples and no exhaustion event. The unused requests expired.

#### Stage B offline counter reader comparison

For [#118](https://github.com/SEARATS/sp-sounding/issues/118) and [PR #210](https://github.com/SEARATS/sp-sounding/pull/210), the corrected reader passed the same 47 checks on the host in Windows PowerShell 5.1.19041.7940 and PowerShell 7.7.1. Two original-reader controls per shell brought each total to 49. The original failed on the guest interval and the host commit counter in 5.1, which parsed both fractional values as `Decimal`. PowerShell 7 parsed them as `Double` and accepted both streams.

The corrected reader validated the same 263 guest and 321 host rows and both close receipts. The 45 synthetic cases included fractional limits, malformed counters, broken continuity, stale samples, isolation, and altered receipts. Only the accepted numeric types changed. The guest used a different 5.1 patch level during the [closed visit](#stage-b-windows-visit-stopped-before-launch). Both guests stayed off for this comparison. The [Stage B record](planned-tests.md#windows-rendering-investigation-for-118) separates this rehearsal from the subsequent two-launch comparison.

Local base `f21b1600924d4e8ad591c5d0455963d75be7b80b`. Reader SHA-256 `bcdfab8057d07fcfe6064d10ddbb867234c55cf00543472a4d105168296a1dba`. The offline harness initially failed. Only the corrected invocations supplied the counts above.

## 3.4a · Mod ranking and method drill-down

[#50](https://github.com/SEARATS/sp-sounding/issues/50) · [PR #211](https://github.com/SEARATS/sp-sounding/pull/211) · [Build and fixture](../building.md#check-mod-ranking) · [User workflow](../guides/user-guide.md#investigate-a-mod)

We tested the code in `17086812ef2039c0bcba2e4051b9215c20ae9729` on top of `78d24c561d1ba0e7887918bfa2e946bb67cc0063`. The Release build and six-file Workshop package passed without warnings. Sounding 0.3.15.2 DLL SHA-256 was `04de65b5f2874149a6ca844d3cd209d7c41bb98640d698124c1ad9e815b4ecc7`.

**Offline.** The [ranking fixture](../../tests/Sounding.Tests/RankingFixture.cs) matched live, frozen, directory, and ZIP review. We counted four Inclusive and three Exclusive frames. The direct owner had eight ticks. The shared helper averaged 8/3 and 5/2 ticks per covered frame, respectively, including the idle frame. Two worker ticks stayed separate. Disjoint clipping produced 16 ticks and one entry. Separate cases covered unresolved work, a changed owner with unchanged probe keys, missing children, failed installation, invalid references, and the next manual batch.

**Windows retail.** Sea Power 0.9.3-261116, x64 player, Windows 11 build 26300, BepInEx 5.4.23.2, HarmonyX 2.9.0, Keel 0.9.1, bundled Controls 0.4.0, and neither optional UI mod. Scripts SHA-256 was `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`. A private two-entry diagnostic drove the panel model at the main menu in Continuous mode. We checked rendered rows, then compared the ten original digests, frame boundaries, and invocation records with strict validation and offline review. The final ZIP SHA-256 was `95a677cbe334120719ad1f1f141d58ace8b9450a422f7a5da89476b45adfd51e`.

| Measured row | Self ticks at 10 MHz | Inclusive frames | Exclusive frames | Worst ms and frame |
| --- | ---: | ---: | ---: | --- |
| Original owner · helper | 23,059 | 120 | 120 | 2.3059 on 145 |
| Shared helper | 40,309 | 143 | 97 | 4.0309 on 361 |
| Original owner · second method | 17,099 | 143 | 97 | 1.7099 on 361 |
| Worker lane 1 · second method | 16,887 | 143 | 97 | 1.6887 on 361 |

One entry contributed to each row. Inclusive scope admitted 263 frames and excluded one transition. Exclusive scope admitted 217 across two intervals. The shared helper had one eligible, one instrumented, and one observed body. Its measured average rose from 0.0282 to 0.0416 ms/frame when the nested phase was excluded. Its worst cost stayed fixed. For [#40](https://github.com/SEARATS/sp-sounding/issues/40), a real Harmony call retained its original claim and single target while a nested call picked up both candidates and both targets. The five catalog revisions used coverage epochs 1, 2, 3, 3, and 4. Swapping slots preserved coverage. Clearing admission produced no further entry.

**Cost and limitations.** Compared with 0.3.14.11, explicit arm allocation rose by 424 bytes to 18,955,264. Both runs allocated zero managed bytes in 10,000 warmed callback pairs and 4,117,168 bytes reducing 11,000 entries. A separate visible 10,000-entry ranking took 1.703 ms and 9,512 managed bytes in one host observation. The inactive tab ran zero reductions. The first 0.3.15.1 attempt froze on a deliberate rescan hitch. Both early exits exposed a missing input handler during quit. The guard passed offline and the 0.3.15.2 retest released controls cleanly with the panel open. This menu check provides no mission pacing, Proton, blind investigation, or maximum-write qualification. [#52](https://github.com/SEARATS/sp-sounding/issues/52) remains open.

## 3.4e · Method timing distributions and coverage

[#185](https://github.com/SEARATS/sp-sounding/issues/185) · [PR #213](https://github.com/SEARATS/sp-sounding/pull/213) · [Reproduction](../building.md#check-method-statistics) · [Register](planned-tests.md#method-and-caller-analysis)

Tested `8eee54e29779bd7411cd431da0b5b3ff9e1a1aa2` on `2998f724a07c4e932c46db90a11ad33ef657e56d`. SDK 10.0.402 built Release and the six-file package with zero warnings or errors. Both rigs loaded Sounding 0.3.16.1, DLL SHA-256 `3681fcd1d3e15dcbb443e7250180becade7595d1a55e7ab7d27271e4018febc3`. The recorder reported 83 passes, the client nine groups, and the packaged Windows CLI twelve. The client skipped its unrelated directory symlink case after an IOException. The Linux CLI was packaged and hashed. The Ubuntu runs exercised the Windows player under Proton. Native Linux CLI execution was outside this check.

**Offline.** The [fixture](../../tests/Sounding.Tests/MethodStatisticsFixture.cs) matched live, frozen, directory, and ZIP results. The extra idle frame gave 50 ms/frame across 101 frames while the mean stayed at 50.5 ms per call. The [1, 9) ms call intersected [2, 4) and [6, 8) for 4 ms with zero entries and zero whole calls. Other cases covered recursion, a separate worker, failed probes, missing children, zero-tick calls, and recycled history. Reopening the 3.4a retail ZIP preserved the shared row at 0.0282 ms/frame and reported the earlier recording’s missing floor. Files without method originals reported no retained evidence. Invalid versions, clocks, loss masks, and references failed validation.

**Retail.** Windows 11 build 26300 and Ubuntu 26.04.1 LTS (7.0.0-56-generic, GE-Proton11-16, WineD3D) ran Sea Power 0.9.3-261116 with Unity 6000.0.85f2 x64, BepInEx 5.4.23.2, HarmonyX 2.9.0, Keel 0.9.1, and sp-controls 0.4.0. Neither run enabled optional interface mods. Both had scripts SHA-256 `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`. The existing BepInEx Unity log writer error preceded plugin loading on both rigs. Both logs were available and both players exited normally.

A separate test plugin used real Harmony hooks and a controlled 1 kHz session clock at the menu. The live and frozen Methods panel model showed P0001 on the main thread with one eligible, installed, and observed leaf. Live, frozen, and reopened reductions agreed on the following expected results on both rigs. Offline phase review and independent calculations from the originals reproduced the results. Strict validation and all 40 original digests passed.

| Scope | Observed result on each rig |
|---|---|
| P0001 · 100 descending calls | 100 entries and 100 valid per metric. Both gave 5,050 ms total, mean 50.5, extrema 1 and 100, and exact nearest ranks 50, 95, and 99 ms. The 100 frames gave 50.5 ms/frame. |
| P0002 and P0003 | 8 ms parent, 3 ms child, and 5 ms parent self. Two recursive calls totaled 11 ms inclusive and 8 ms self. |
| P0004 Exclusive | [5166, 5174) ms intersected [5167, 5169) and [5171, 5173). Both overlaps were 4 ms, with no assigned frame end, entry, or complete sample. The idle probe had zero entries and no mean. |
| Rollover and depth | 262,145 zero-tick leaves, depth 65, and a held worker led to 66 overwrites, one depth drop, and 262,144 retained entries. The surviving 262,079 leaves were at or below the floor. Recursion had 64 valid inclusive and 63 valid self samples. The live worker became truncated at Stop and never supplied a duration. The retained subset was labeled and the incomplete ranking withheld. |

| Final ZIP | Empty probe floor (ms) | SHA-256 |
|---|---:|---|
| Windows · phases | 0.00011044921875 | `85929a836632216d4d9b7c6daf1bf796e512269196c197eab1b6b93d27c2a21d` |
| Windows · loss | 0.00010947265625 | `7526b536393cddab05097c850b391592d42a611a8c00662c9d0126603e6357e6` |
| Proton · phases | 0.000155078125 | `924ed65a3007fa6ca0556aba8ccf37238017894189a7b813bd65c78ad847de99` |
| Proton · loss | 0.00018984375 | `8667214a6ce4826ed747f52a8cf8dae21fd500825170c35c9f1f93a9895da949` |

**Cost and limits.** Relative to 0.3.15.2, explicit arm added 32 managed bytes to 18,955,296. Both runs allocated zero in 10,000 warmed callback pairs and 4,117,168 reducing 11,000 entries. Ranking alone over 10,000 entries took 1.703 ms and 9,512 bytes previously and 1.679 ms and 9,552 bytes here. The hidden tab ran zero reductions. With method distributions, the 10,000-call fixture took 3.087 ms and 15,856 warm bytes. At 262,144 retained calls after wrap, the focused and suite observations took 81.941 and 50.853 ms with 16,240 warm bytes. These calling-thread allocations exclude reused buffers. A full refresh can stall the UI. [#189](https://github.com/SEARATS/sp-sounding/issues/189) retains large-history qualification with #63 and #64. The controlled tests measure calculation accuracy. Physical input, presentation, mission pacing, blind investigation, and maximum-instrumentation writes remain outside this result. See the [separate #52 results](#34c--blind-investigation-and-maximum-instrumentation).

## 3.4f · Measured call paths

[#186](https://github.com/SEARATS/sp-sounding/issues/186) · [PR #214](https://github.com/SEARATS/sp-sounding/pull/214) · [Reproduction](../building.md#check-measured-call-paths) · [Register](planned-tests.md#method-and-caller-analysis)

Tested `117b8ab09235e85d72c8ebbd3d599e6120d390e5` on `79d2c9a762092ca261b351ebc6e10b852e5a1ed9`. The [fixture](../../tests/Sounding.Tests/CallTreeFixture.cs) gained additional selection and allocation checks at `03574cd4c7cdc87b18bb0791c8871eaae0ce830a`. All six package hashes stayed the same. SDK 10.0.402 built Release and the package without warnings or errors. Both rigs ran Sounding 0.3.17.1, DLL SHA-256 `617b4812df0f5902991b3667aa6d24aabceea84a2c6b05188931286e15eec15b`. The final recorder run reported 88 passes, the client nine groups, and the packaged Windows CLI twelve. Windows denied disposable symlink creation in the recorder and client checks. The Linux CLI was packaged and hashed only.

**Scenario.** A calls a shared helper twice, once through an unmeasured intermediary. B calls it once. The helper recurses into a third mod’s leaf on A’s branch. On B’s branch, it waits on a worker and calls an unresolved body. The [measured paths](../design/later-milestones.md#167--method-and-caller-analysis) below matched the hand counts offline and on both rigs, live, frozen, and reopened. Callers and Callees returned the same child counts and costs for each edge.

| Path | Entries | Inclusive ms | Observed self ms |
|---|---:|---:|---:|
| A | 1 | 15 | 3 |
| A → shared | 2 | 12 | 7 |
| A → shared → shared | 1 | 5 | 2 |
| A → shared → shared → C | 1 | 3 | 3 |
| B | 1 | 7 | 2 |
| B → shared | 1 | 5 | 4 |
| B → shared → unresolved | 1 | 1 | 1 |
| Worker root C | 1 | 2 | 2 |

Main-thread self totaled 22 ms, equal to the two roots’ inclusive time. The 2 ms worker stayed separate. The panel showed each endpoint’s historical ownership, shared candidates, and the nearest-measured-parent limitation. Back restored the selected helper after following recursion. In the second retail capture, 262,143 zero-tick leaves displaced only A. The surviving helper retained 3 ms inclusive and self with a missing parent at sequence 1 and no inferred caller. Both rigs labeled the retained subset.

**Offline.** Directory and ZIP finals preserved paths. Back kept worker 1, frame 2, and P0001 Exclusive together. The same selection reopened on the same branch. Disjoint clipping, stale clicks, cross-generation and lane rejection, missing child evidence, truncated calls, and a candidate owner after a revision change passed. The 3.4a retail ZIP kept the R2/C2 → shared R3/C3 edge at 3.3237 ms with no numeric floor. Both 3.4e Windows ZIPs reopened, including the overwritten trace with depth loss and a truncated worker. No recording format changed.

**Retail.** Windows 11 build 26300 and Ubuntu 26.04.1 LTS (7.0.0-56-generic, GE-Proton11-16, WineD3D) ran Sea Power 0.9.3-261116, Unity 6000.0.85f2 x64, BepInEx 5.4.23.2, HarmonyX 2.9.0, Keel 0.9.1, and sp-controls 0.4.0. Both used scripts SHA-256 `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44` with neither optional interface mod. The existing BepInEx Unity log writer error preceded plugin loading on both rigs. Both logs were available, and both players exited normally.

A separate diagnostic drove the panel model at the menu with five real Harmony probes and a controlled 1 kHz session clock. All four ZIPs passed strict validation. Independent checks of the originals matched all 40 digests, the path costs, and the retained sequences through wrap. Offline frame review isolated A in the slowest frame.

| Final ZIP | SHA-256 |
|---|---|
| Windows · paths | `590ef11a72edbd68b1cfab01d56a9a7bd71e821c171d3a0cf7dfd99ea91f865b` |
| Windows · gap | `743575f080f59aa50321fcd95910a0bf8d4dc56060176f55444245c4efa3b4cb` |
| Proton · paths | `c949ed5b6a1b530fa1037ed545f57aa34b6b00402b142889c891ab88bb608233` |
| Proton · gap | `8d7174d2098273bf79786a676e3ddfd9231ced4bff17dfbfdc822be77f697fd3` |

**Cost and limits.** The index is built on demand outside callbacks. The hidden tab ran zero reductions, and unchanged frozen review reused its tree. Relative to 0.3.16.1, explicit arm stayed at 18,955,296 managed bytes, 10,000 warmed callback pairs at zero, and reduction of 11,000 entries at 4,117,168. Ranking alone over 10,000 entries went from 9,552 to 9,560 bytes. One path across 10,000 entries took 3.325 ms and 15,840 warm bytes in the focused check including ranking. Building just the index for 10,100 distinct nodes took 9.522 ms and 2,717,464 bytes. These calling-thread allocation counts exclude reused buffers.

One suite run took 131.177 ms for a wrapped Methods page. In 19 alternating Release pairs with `--method-statistics`, median times for 0.3.16.1 and 0.3.17.1 were 3.005 and 2.861 ms at 10,000 calls and 85.247 and 85.069 ms at 262,144 retained calls. The candidate added 520 warm bytes at both sizes and was slower in 8 of 19 full-history pairs. Large refreshes can still stall the UI. [#189](https://github.com/SEARATS/sp-sounding/issues/189) retains distinct-path scaling and peak memory checks with #63 and #64. Physical input, presentation, mission pacing, and saturated writes were outside the controlled comparison. See the [separate #52 results](#34c--blind-investigation-and-maximum-instrumentation).

## 3.4g · Hot path and retained invocations

[#187](https://github.com/SEARATS/sp-sounding/issues/187) · [PR #215](https://github.com/SEARATS/sp-sounding/pull/215) · [Reproduction](../building.md#check-hot-path-and-invocations) · [Register](planned-tests.md#method-and-caller-analysis)

Tested `e93e7398c43956531dd32770691e75b6876bec5f` on `6592f770bf1f2d952e3ff0398e2c55ba44759e82`. SDK 10.0.402 built Release and the six-file package with zero warnings and errors. Both guests ran Sounding 0.3.18.1 with DLL SHA-256 `07904e548f995d7328530607d6a50b4d5d455afe51613c0e5f0246a7a5078eb9`. The recorder reported 93 passes, the client nine groups, and the Windows package CLI twelve. Windows denied creation of two disposable symbolic links in unrelated recorder and client checks. The Linux CLI was packaged and hashed only.

**Results.** The [offline fixture](../../tests/Sounding.Tests/HotPathFixture.cs) and four real Harmony probes in a separate retail diagnostic used a controlled 1 kHz clock. The panel model and independent review of the originals agreed on both rigs. The same measured relationships held live, frozen, and after reopening.

| Selection | Expected and observed |
|---|---|
| Main thread | The root (sequence 1) and B (sequence 6) scored 1 + 6 = 7 ms. A took 10 ms inclusive. Each path through A scored 5 ms from the root, A, and one 3 ms recursive leaf. |
| P0001 Exclusive | Removing [105, 108) clipped the root to 14 ms and removed the middle leaf. Sequence 6 reopened in lane 0 with parent 1, its R1/C1 binding, frame 2, and 6 ms self. |
| Frame 3 | Two paths scored 6 ms each. Sequence 7 → 8 → 9 won the tie over 7 → 8 → 10. The other branch scored 5 ms. |
| Worker | The overlapping 3 ms call stayed a separate root. |
| Overwrite | After 262,143 more entries, selection 1 expired. Child 2 retained 3 ms and a missing parent. No replacement selection or winning path appeared. |
| Missing exit | An open call became truncated on freeze. Its duration, self time, and the winner stayed unavailable. |

**Offline.** ZIP and directory finals restored the exact entry. Tests covered parent, children, method, frame, Back, four-row paging, stale clicks, original owners across revisions, a zero-cost ancestor, and missing children. In separate copies of the Windows branches ZIP, frame 2 reopened at 6 ms and worker lane 1 at 3 ms. Strict validation rejected seven invalid selections covering version, thread, lane, sequence, phase, Exclusive mode without a phase, and frame. All seven earlier Windows ZIPs reopened. The three 3.4a recordings still showed an unavailable floor. The 3.4e and 3.4f examples returned 100 ms and 11 ms main-thread winners respectively, with no winner in either loss recording.

**Retail.** Windows 11 build 26300 and Ubuntu 26.04.1 LTS (7.0.0-56-generic, GE-Proton11-16) ran Sea Power 0.9.3-261116, Unity 6000.0.85f2 x64, BepInEx 5.4.23.2, HarmonyX 2.9.0, Keel 0.9.1, and sp-controls 0.4.0. Neither optional interface mod was active. Both used scripts SHA-256 `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`. The existing Unity log writer error preceded plugin loading. Both player logs were collected, and both games exited normally. All six ZIPs passed strict validation. Independent checks matched all 60 original digests, the measured chains, and all retained sequences after wrap.

| Final ZIP | SHA-256 |
|---|---|
| Windows · branches | `a8add2c49c31dbda132ac49ee41e9b0cb9435919b32bea7f53862fbacf72b316` |
| Windows · overwrite | `24a9b52d21478bc4581cb38fc1cc277e3037bd8c1c09f0b6f9ef8e2cccdf13d2` |
| Windows · missing exit | `7ff008503c6081d60b03fd79c9de0bb48fa06760f41f0bc762d75629fbc3d77e` |
| Proton · branches | `f028d5d3554d92f1f76fd947c81aae1fbb45d248cca9c37c3a663fda1c428600` |
| Proton · overwrite | `11fde518bce68a17c0a5962b3bd0eeb9daecb076188aa90344707e373e7b636e` |
| Proton · missing exit | `5e735d0ca3b1e5405d6b9e4af792bf11f30767aa831e7b009c658babefb9bb99` |

**Cost and limits.** Relative to [0.3.17.1](#34f--measured-call-paths), arm stayed at 18,955,296 managed bytes, 10,000 warmed callback pairs at zero, and reduction of 11,000 entries at 4,117,168. For 10,000 entries, ranking rose from 9,560 to 9,568 bytes and a single grouped path including ranking from 15,840 to 16,432. The hidden view ran zero reductions, and unchanged frozen review reused its index. The focused wrapped history check allocated 21,000,096 bytes in 93.355 ms for 262,144 calls and 7,936 bytes on warm reuse. These are calling-thread counts outside the 16 MiB recorder pool. They exclude already rented buffers. Sorting a wrapped lane can use another 14 MiB of sample storage, up from 12 MiB.

Large refreshes can stall the UI. [#189](https://github.com/SEARATS/sp-sounding/issues/189) retains peak memory, physical navigation, and the full configuration matrix with #63 and #64 for performance. The menu checks measured no mission pacing or display latency. See the [separate #52 results](#34c--blind-investigation-and-maximum-instrumentation).

## 3.4b · Selected hitch

[#51](https://github.com/SEARATS/sp-sounding/issues/51) · [PR #216](https://github.com/SEARATS/sp-sounding/pull/216) · [Phase #49](https://github.com/SEARATS/sp-sounding/issues/49) · [Reproduction](../building.md#check-a-selected-hitch) · [Register](planned-tests.md#method-and-caller-analysis)

**Build and offline checks.** Tested `d1e92b27cdaf61f8b5950368062ef3caffe061f2` on `49646d8dd4f09f102195e2d1c48bc93763a6d82f`. SDK 10.0.402 built Release and the six-file package without warnings or errors. Sounding 0.3.19.1 DLL SHA-256 `dcb6a6631a01f8e269203310c6903fd1b63956c2b20393d25bf5bd945736d221`. The recorder reported 97 passes, the client nine groups, and the packaged Windows CLI twelve. Windows denied two unrelated disposable symbolic links. The Linux CLI was packaged and hashed only.

The [fixture](../../tests/Sounding.Tests/HitchFixture.cs) ran the player-loop hook and Update fallback against simulated Unity frames. The panel model agreed live, frozen, and reopened from ZIP and directory finals. Both heartbeats reported [100, 155) at 1 kHz. Only fallback flagged possible one-frame misalignment. P0001 Exclusive removed [110, 120), leaving 45 ms in two slices. The next 70 ms frame stayed out. Main-thread self totaled 36 ms across the outer method (10), shared child (10), and independent root (16). The overlapping worker’s 4 ms stayed separate. The unexplained remainder was 9 ms.

The global path scored 20 ms. The independent contributor led to its own 16 ms execution. Shared call 2 retained parent 1. Callers and Callees agreed, the excluded child disappeared, and Back restored frame 1 in P0001 Exclusive. A covered empty frame kept its entire 50 ms unexplained. Missing entries, children, exits, and changed coverage withheld unsupported results.

Eight historical Windows ZIPs reopened. In the [3.4a](#34a--mod-ranking-and-method-drill-down) capture, fallback frame 265 crossed a coverage change. Its R2 → shared R3 edge remained inspectable with no numeric floor or frame winner. The 3.4e example explained all 100 ms while its loss recording withheld the result. The 3.4f and 3.4g overwrite cases withheld winners, and the saved 3.4g selection recovered call 6.

**Cost and limits.** Against [0.3.18.1](#34g--hot-path-and-retained-invocations), explicit arm remained at 18,955,296 managed bytes, 10,000 warmed callback pairs at zero, and reduction of 11,000 entries at 4,117,168. No new probe work ran. With a 262,144-entry index already built, the first requested contributor scan took 3.899 ms and 1,088 managed bytes. One thousand cached reads allocated zero. Building the separate wrapped index took 105.253 ms and 21,000,160 bytes versus 93.355 ms and 21,000,096 previously. Warm reuse rose from 7,936 to 8,000 bytes. These individual offline timings do not establish a pacing change. Large histories can stall visible refreshes. Keep peak costs and the UI matrix with #189, #63, and #64.

To check that variation, run the Release `Sounding.Tests.dll --hot-path` fixture in fresh processes, alternating the order of the two builds. In eleven pairs, the wrapped index median was 99.635 ms on the base (86.575–118.056) and 98.672 ms on the candidate (95.935–125.558). The samples overlap. They do not establish a repeatable slowdown or improvement.

**Windows retail.** The same package ran on Windows 11 build 26300 with Sea Power 0.9.3-261116, Unity 6000.0.85f2 x64, BepInEx 5.4.23.2, HarmonyX 2.9.0, Keel 0.9.1, and sp-controls 0.4.0. Both optional interface mods were off. Scripts SHA-256 `5e9d1a19fb48fefdc1647eeab028021085dc3f34d6151591ec2c6865503a8b44`. The existing BepInEx Unity log writer error preceded plugin loading. Both logs were available. Discovery reported zero errors, and the game exited normally.

At the menu, a separate diagnostic drove four Harmony probes on a controlled 1 kHz recording clock. The installed player-loop hook and forced Update fallback reproduced the two slices, measured costs, excluded frame, and remainder above. Only fallback warned about alignment. The panel followed the independent root and the two-call path, checked both edge directions, and returned to the same frame. Frozen and reopened results agreed. Stopping inside the open probe left the exit blank and marked truncation. Neither the open nor the final view claimed a winner or a remainder.

All three ZIPs passed strict validation with their published names. Independent checks matched all 30 internal checksums. Counting the innermost active call at each included tick gave the following main-thread result on both heartbeat paths. The two complete recordings retained the selection of call 2 under call 1 on main, lane 0, generation 1, frame 1, P0001 Exclusive.

| Contributor | Costliest method | Call | Measured self |
| --- | --- | --- | ---: |
| `local.hitch.peer` | `Peer51.Leaf` | 4, root | 16 ms |
| `local.hitch.test` | `Hitch51.Outer` | 1, root | 10 ms |
| `local.hitch.helper` | `Helper51.Child` | 2, parent 1 | 10 ms |

The three recordings verify accounting and navigation on Windows. The controlled intervals do not measure gameplay pacing or physical input. The blind investigation, maximum writes, and preview decision belong to [#52](https://github.com/SEARATS/sp-sounding/issues/52).

## 3.4c · Blind investigation and maximum instrumentation

[#52](https://github.com/SEARATS/sp-sounding/issues/52) · [PR #217](https://github.com/SEARATS/sp-sounding/pull/217) · [Reproduction](../building.md#check-a-broad-investigation-and-a-fresh-focused-recording) · [Targeted UI checks](recording-checks.md#measuring-the-preview-ui)

On 28 December 2026 the maintainer retained the independent 0.3.20.2 results and limited the 0.3.20.3 checks to the Stop correction, nearby regressions, and both mission walkthroughs. The two builds have distinct evidence. The investigation and write checks passed within that scope. **No preview clearance.**

| Sounding | Tested revision | Sounding.dll SHA-256 |
| --- | --- | --- |
| 0.3.20.2 | `556c246e05222df6d4fe46e5fc6951498ff4f740` | `853FFB6E2C373F5BF58C5C90C2C687DA5F1E313B3AD469EF15739C9B8FFB8EF0` |
| 0.3.20.3 | `a348567ce215556eb18cdb90ba70d3a89d7cfa42` | `D172A83761CF20DA4C1C4CEEC9C769352FFA3A5628F1BDDB3B9E3F68C465B3BD` |

Windows 11 build 26300 and Ubuntu 26.04.1 LTS, kernel 7.0.0-56-generic, GE-Proton11-16-x86_64. Both used the x64 player, Sea Power 0.9.3-261116, Unity 6000.0.85f2, BepInEx 5.4.23.2, HarmonyX 2.9.0, Keel 0.9.1, and sp-controls 0.4.0. Game scripts SHA-256 `5E9D1A19FB48FEFDC1647EEAB028021085DC3F34D6151591EC2C6865503A8B44`.

### Sealed investigation on 0.3.20.2

Each player received a fresh private assignment. Seal the owner choice, persist its three-method batch, restart, and seal the method choice from a new hitch. Compare both replays before revealing the assignment. Both owners and methods were identified correctly. All 13 broad and two focused calls per platform agreed live, frozen, and reopened with the independent 1 kHz timeline. Shared ownership, duplicate registration, throws, failed and silent probes, a transpiler, and yielding steps were covered.

P0001, frame 1, main thread 1, spanned [100, 172) ms. The broad leader had 56 ms inclusive and 44 ms self. Both edge directions showed three peer calls of 2, 4, and 6 ms. Median 4, p95 and p99 6, hot path 50, and unexplained time 5 ms. Windows retained call 6 under 3 and Proton call 10 under 7. The focused recordings retained root 2. With the peer unmeasured, observed self rose to 56 ms and unexplained time to 15 ms. These controlled times establish accounting accuracy.

### Separate maximum writes on 0.3.20.2

In fresh processes, install 256 of 300 targets, saturate history, overlap a checkpoint, issue 64 normal and verbose client requests per platform, cancel, retry, and strictly reopen the final. Each retained the last 1,024 calls per method, 262,144 total. One outstanding checkpoint at most, one busy skip, one completion, no other loss, and no callback I/O. The aggregate [§31](../design/cli.md#31--exported-capability-reports-and-v1-io-acceptance) upper bounds include control, logs, checkpoint, outcome, annotation, and final writes.

| Platform | Calls | Overwritten | Peak B / 1 s | Peak B / 10 s | Stop to release |
| --- | ---: | ---: | ---: | ---: | ---: |
| Windows | 3,684,352 | 3,422,208 | 4,910,497 | 12,905,816 | 5.015 s |
| Proton | 3,676,160 | 3,414,016 | 4,915,636 | 12,914,839 | 5.028 s |

Setup took 3,766.245 and 5,445.702 ms respectively. Each final had one discontinuity. The first Windows client status took 13.198 s, mostly before request parsing, for an unknown reason. See the PR for full rates, memory, reads, and timing populations. Keep combined performance qualification with [#63](https://github.com/SEARATS/sp-sounding/issues/63).

### Startup, feedback, and Stop

The 0.3.20.1 Windows full-batch Arm blocked for 4,055.4086 ms. Incremental installation in 0.3.20.2 gave first visible rendered status after 73.818 ms with the panel and 112.891 ms with just the indicator. The second missed the 100 ms advisory target. A single patch can still stall. The retained 100 completed starts per platform span neither optional mod, AGI, Pop-Out, and both. Against direct Noesis 0.3.11.1 the worst shared median ratio was 1.04891× against 2×. Count the separate cost of introducing Controls on Keel alone. Two extra Proton attempts required intervention, one candidate WebView stall and one direct baseline exit failure. Both causes remain unknown.

With neither optional mod on Windows, 20 cycles per arm on the direct baseline and 0.3.20.2 passed all 34 measured comparisons without probes. Under probes, manual Stop cut off the recorder’s own LateUpdate and blocked ranking. Version 0.3.20.3 reports `RecorderBoundary` for its selected Update and LateUpdate at installation. Real open calls still prevent unsupported rankings. The full offline suite passed. The Windows repeat retained all 1,737 calls, frame 82, 115.0041 ms self, 127.0717 ms path, and child 870 under 867 on reopen. Two short UI cycles per arm support smoke observations only.

### Mission walkthroughs on 0.3.20.3

Follow the [quick start](../guides/preview.md) in paused Intro 01 Red Sea Breakout at Yorktown. Use AGI 3.0, Pop-Out 2.1, and external Controls first in the main game window at 1920 × 1080. Trigger the separate known sample once per manual Continuous recording. Mark the phase and bookmark, stop, check the slowest frame in Capture, confirm the pinned frame in Mods, and record the lead before following the peer. Save the chosen mod with `SaveBatch`, restart with `Use`, and repeat. Both presets matched one method with zero stale. The broad runs installed 254 of 256 selected from 268 eligible. Both boundary gaps were explicit. The focused runs omitted the peer.

| Platform and capture | P0001 frame | Frame ms | Parent inclusive / self ms | Path ms | Unexplained ms | Saved call / parent |
| --- | ---: | ---: | ---: | ---: | ---: | --- |
| Windows S0002-C0001 | 251 | 166.0507 | 140.2973 / 116.2856 | 128.3522 | 7.9470 | 17032 / 17029 |
| Windows S0003-C0001 | 279 | 167.8794 | 142.2574 / 142.2574 | 142.2574 | 25.6220 | 279 / root |
| Proton S0001-C0001 | 193 | 166.9805 | 140.9739 / 116.5558 | 128.7058 | 7.9222 | 13731 / 13728 |
| Proton S0002-C0001 | 156 | 165.5410 | 140.7563 / 140.7563 | 140.7563 | 24.7847 | 156 / root |

Both directions showed three peer calls totaling 24.0117 ms on Windows and 24.4181 ms on Proton. The packaged native CLIs, [offline review](../building.md#check-a-selected-hitch), and independent reconstruction agreed on all four final ZIPs with no trace loss. An earlier interrupted Windows attempt correctly withheld ranking after history wrapped. Proton showed installation, hidden-panel progress, the recording ID, removal, and Frozen. The recorder admitted no setup calls and closed before removal. Placement, focus, text entry, tabs, bookmark navigation, both edge directions, hot path, invocation selection, and first Export worked in these runs. No obvious dropped input, duplicate action, or unintended game click was observed.

**Limits.** Two stock Mesa 26.2.4 Proton mission loads stalled before Arm and needed player termination. Both successful mission runs used temporary per-game Mesa 26.0.3 with LLVM 21 and `GALLIUM_THREAD=0`. The cause is unknown. Neither calibration supported UI timing, with 47 and 46 unreadable markers out of 720 respectively. No general Proton support, response parity, display latency, or gameplay pacing follows. Preserve the [#118 restrictions](#331c--integrated-ui-matrix). No fallback package was qualified.

**Phase 3.4.** [#49](https://github.com/SEARATS/sp-sounding/issues/49) combines [ranking](https://github.com/SEARATS/sp-sounding/pull/211), [distributions](https://github.com/SEARATS/sp-sounding/pull/213), [call trees](https://github.com/SEARATS/sp-sounding/pull/214), [hot paths and invocations](https://github.com/SEARATS/sp-sounding/pull/215), [hitch explanation](https://github.com/SEARATS/sp-sounding/pull/216), and both independent results above. The combined path reproduced measured owners, timings, gaps, and bounded history through reopening. The private [#126](https://github.com/SEARATS/sp-sounding/issues/126) handoff covers the scenario, references, limitations, recording recovery, and rollback. Guide capture and release remain separate decisions under the [preview schedule](../preview-schedule.md).

## 3.5 · Interface rework and performance views

[#225](https://github.com/SEARATS/sp-sounding/issues/225) is open. The owner rejected the layout in the private investigation. The [design reviews and implementation checks](planned-tests.md#interface-rework-and-performance-views) have no accepted result yet. Retain the measured findings and limitations of phases 3.3.1 and 3.4. Apply [separate approvals for designs, merges, and task closures](../../AGENTS.md#phase-35-and-36-approvals) in 3.5 and 3.6.

<a id="35a--offline-pdf-layout"></a>

## 3.6a · Offline PDF layout

[#125](https://github.com/SEARATS/sp-sounding/issues/125) · [PR #219](https://github.com/SEARATS/sp-sounding/pull/219) · [Tested source c1d72c0](https://github.com/SEARATS/sp-sounding/commit/c1d72c00b59aa2662ae741ec47ade78fca5f9e61) · [Reproduction and page checks](../guides/pdf-editions.md#regenerate-the-layout-proof)

On Windows 10 build 19045, `python docs/guides/pdf/proof.py` produced `Sounding-Preview-0.3.20.3-proof.pdf` (91,139 bytes, SHA-256 `4a32f759aa860ae6ef2124bca772d627dd7042b657834ff8655621f577f214e6`). Two clean copies of the guide inputs, one with LF and one with CRLF, reproduced the same bytes using only Python 3.12.14 and the four pinned packages. Generation used [Markdown at 18fc399](https://github.com/SEARATS/sp-sounding/tree/18fc3995a7925767ed8dd13d5cd1202a0a2c9bfa/docs/guides), an illustrative graph, and a sanitized screenshot of the [0.3.20.3 Windows CLI](../guides/pdf/proof.json) from [a348567](https://github.com/SEARATS/sp-sounding/commit/a348567ce215556eb18cdb90ba70d3a89d7cfa42).

All five A4 pages passed visual review in color and grayscale with Poppler 26.11.0. The corrected peak marker stays visible, the frame scale reads in order, and the two-page table keeps all 20 descriptions with their commands and inline options intact. Both numbered callouts, the enlarged detail, and all three captions match. pypdf 6.21.4 verified both embedded Vera fonts and Unicode maps, searchable text order, five bookmarks, the printed references, twelve internal links, and the pinned guide URL. PDFium and pdfplumber recovered both command lines intact. Running the copied examples returned `0.3.20.3` and all 17 lines of help, both with exit code 0.

This result covers the shared layout and offline generation only. No plugin or package changed. The [investigation](#36b--illustrated-investigation) and reader walkthroughs have separate checks under [#123](https://github.com/SEARATS/sp-sounding/issues/123). No invitation or distribution is approved.

<a id="35b--illustrated-investigation"></a>

## 3.6b · Illustrated investigation

**Reopened.** [#126](https://github.com/SEARATS/sp-sounding/issues/126) remains blocked by [#225](https://github.com/SEARATS/sp-sounding/issues/225). The private editions below depict the rejected UI. Verify fresh permission, a matching build, and new figures on both platforms before acceptance. [#127](https://github.com/SEARATS/sp-sounding/issues/127) waits for the approved replacement and closure of #126.

### Original private guide

[#126](https://github.com/SEARATS/sp-sounding/issues/126) · [PR #220](https://github.com/SEARATS/sp-sounding/pull/220) · [Tested generator b0c922d](https://github.com/SEARATS/sp-sounding/commit/b0c922d35555d3954fdef5bc6631694d721a48d1) · [Original regeneration and page checks](https://github.com/SEARATS/sp-sounding/blob/b26026b6f0664a064a41a9955ce6e4f9e4adc1f3/docs/guides/pdf-editions.md#regenerate-the-private-investigation)

**Internal review only.** `python docs/guides/pdf/investigation.py` produced `Sounding-Preview-0.3.20.3-investigation.pdf`, 18 A4 pages, 28 figures, 1,914,593 bytes, SHA-256 `95812bc5d58de928adc2ca3b4b6a8ba5e82d2c623e8bea1f94b7988cf4a7213b`. The [quick start at abd7c4d](https://github.com/SEARATS/sp-sounding/blob/abd7c4d79733bc01b229c2307d3a0687334891ce/docs/guides/preview.md) and private Markdown use new captures of [0.3.20.3 at a348567](https://github.com/SEARATS/sp-sounding/commit/a348567ce215556eb18cdb90ba70d3a89d7cfa42). Both guests matched the six files, including Sounding.dll SHA-256 `d172a83761cf20da4c1c4ceec9c769352ffa3a5628f1bddb3b9e3f68c465b3bd`. Keel 0.9.1 reported Sounding and bundled Controls 0.4.0 running on Sea Power 0.9.3-261116, 1920 × 1080, with neither optional UI mod. The existing BepInEx Unity log writer error appeared on both. The plugin logs, reports, and recording checks were available.

**Worked example.** On Windows 11 build 26300 at 100% scaling, pause Intro 01 Red Sea Breakout near three mission seconds with Yorktown and the starting camera. Use the same two sample mods and trigger one deliberate delay in each manual Continuous recording. Check the indicator, overlay spike, phase, bookmark, and slowest frame. Both selections are P0001 Inclusive, segment 1, main thread 1, lane 0, and revision 1. These are fresh examples of the [known workload](#mission-walkthroughs-on-03203), separate from the sealed #52 result. Match IDs only within their own files.

| Recording | Frame | Frame ms | Parent inclusive / observed self ms | Hot path ms | Unexplained ms | Reopened call / parent |
|---|---:|---:|---:|---:|---:|---|
| Broad S0001-C0001 | 469 | 149.0306 | 140.6933 / 115.1243 | 128.2873 | 8.1975 | 4775 / 4772 |
| Focused S0002-C0001 | 367 | 147.4839 | 140.7076 / 140.7076 | 140.7076 | 6.7763 | 367 / root |

Figures 1–12 cover installation through frame choice. Bookmark 530 followed the hitch. Figures 13–18 show one eligible, instrumented, and observed method per sample owner and the same edge in Callers and Callees. Of 56 broad definitions, 54 installed and two reported `RecorderBoundary`. Three complete child calls took 4.0366, 8.3694, and 13.1630 ms. Subtract their 25.5690 ms total once for parent self. Add only the largest child to self for the hot path. The median is 8.3694 ms. Both upper percentiles are the maximum of just three observations.

Figures 19–23 show a failed export caused by a file blocking a disposable directory. Finish stayed disabled. Removing that file and retrying the same frozen capture published the ZIP. A renamed copy failed to reopen. Keeping the original basename and verifying the digest recovered the selection before Finish returned to Idle. Figures 24–28 follow a saved batch into a fresh process with one match and zero stale. The unmeasured peer can now contribute to parent self. Each native CLI returned strict Valid for both ZIPs. The [development reader](../building.md#check-a-selected-hitch) on Windows and independent reconstruction agreed on both calls, timings, and zero trace loss. The final pages give limits, feedback, and rollback.

**Document checks.** Clean LF and CRLF builds reproduced the exact PDF and preserved the separate five-page proof. Missing inputs and changes to the manifest, Markdown, or image were rejected. Enlarged the version detail, corrected crop edges and spacing, masked the destination, grouped the settings, and quoted paths. Checked all pages in color and dense pages in grayscale. Poppler 26.11.0 on Windows 10 build 19045 and 26.01.0 on Ubuntu 26.04.1 rendered identical pixels at 870 pixels high. All 51 internal links, 18 bookmarks, embedded images and fonts, captions, page references, and copied examples checked out.

**Limits.** The fresh GE-Proton11-16-x86_64 capture stops at the menu. Ubuntu verified the PDF and both Windows recordings with its native CLI. In the separate #52 walkthrough, two stock Mesa 26.2.4 mission loads stalled before Arm. Both successful missions used temporary per-game Mesa 26.0.3 with LLVM 21 and `GALLIUM_THREAD=0`. UI timing was unscored. Preserve the [#118 restrictions](#331c--integrated-ui-matrix). No fallback, general Proton support, display latency, or pacing was established. [#127](https://github.com/SEARATS/sp-sounding/issues/127) owns independent first-time reader checks. No invitation, publication, or distribution was authorized.

### Private guide revision 2

[Generator 4ad9bba](https://github.com/SEARATS/sp-sounding/commit/4ad9bba94ea22f9c0eced1e51bb961ab5b7f5c7c) · [Regeneration and review](../guides/pdf-editions.md#regenerate-the-private-investigation)

On Windows, `python docs/guides/pdf/investigation.py` produced `Sounding-Preview-0.3.20.3-investigation-r2.pdf`, 16 A4 pages, 25 figures, 1,878,980 bytes, SHA-256 `38afe050e66ade4bc80b92186af6233ab28b17e516e78026546548ff51cbe555`. The cover counts as page 1. Page 2 starts with overlay placement and has one current-page footer. Recovery on page 10 uses callouts 1 through 4 across the figures. Page 15 explains how the cost of repeated probes can change the result. The six-file and startup checks are outside the walkthrough.

The two recordings, selected calls, and retained 0.3.20.3 screenshots match the original private sources. Strict Windows CLI validation and the development reader reproduced both selections. Clean LF and CRLF builds matched byte for byte. The separate five-page #125 proof stayed identical. Altered input checks rejected substitutions. Reviewed every page in color and dense pages in grayscale. Verified physical numbering, callout and instruction pairs, captions, 15 contents links, 16 bookmarks, and command extraction. No new game capture or Ubuntu PDF check took place for revision 2. The original platform results apply only to the original edition. No release or reader testing is authorized.

### Private guide revision 3

[PR #228](https://github.com/SEARATS/sp-sounding/pull/228) merged revision 2 and the approval rules at `9004f58`. The approved page 14 layout now applies to all 25 figures in the [private investigation](../guides/pdf-editions.md#regenerate-the-private-investigation). On Windows, `python docs/guides/pdf/investigation.py` produced `Sounding-Preview-0.3.20.3-investigation-r3.pdf`, 16 A4 pages, 1,885,375 bytes, SHA-256 `2fe8166de7a04f2b83b1f0db8ad7fb015b7f13d9f7646cfeaa49d37ff564ed1b`. All 37 target and instruction pairs matched. Checked centered labels and captions, uniform spacing, page numbers, contents, bookmarks, unchanged screenshots, and command text. The [documentation standard](../documentation-design.md) applies across the project. The pictured UI remains rejected. No new game capture, Ubuntu run, reader approval, or task closure.
