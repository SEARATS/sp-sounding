# Preview quick start

**For invited testers once a preview is issued.** This is a draft for the first attribution build. If you have the Milestone 1 build, use [Record your first hitch](quick-start.md) instead. The [schedule](../preview-schedule.md) lists what each round covers.

## Before you start

Check the four-part build number, file hashes, game version, and supported setup on your invitation’s build sheet. Keep your prior mod folder, configuration, and recordings backed up outside the game. Include `BepInEx/Sounding/`, any custom capture folder, and older `BepInEx/PerformanceAnalyzer/Captures/` recordings.

With the game closed, install the supplied complete `Sounding` folder under `Sea Power_Data/StreamingAssets/` in the active Steam library. Keep the files on the build sheet together, including the supplied Controls.dll when listed. Use the listed Keel version (at least 0.9.0), the only separately required mod. Enable Sounding, restart, and check Keel’s report. On Linux, the game runs through Proton. Use the native Linux executable for optional automation. Start with the in-game controls.

## Set up the first recording

The development build reads probe settings at startup. With the game closed, open `BepInEx/config/dev.sewerlabs.sounding.cfg`. If it does not exist, start the game with Sounding enabled once, wait for discovery, and exit normally. Keep a copy of the configuration and any existing `dev.sewerlabs.sounding.focused.json`. Under `[Recording]`, set `BroadDiscovery = true` and `FocusedAction = Off`. Restart the game. Use manual Arm for both runs. External Start records baseline measurements.

Leave the suspect and method names out of the exercise until you have written down your own findings.

## Find a slowdown

1. Load a repeatable mission. Close Keel’s report and use your [panel shortcut](user-guide.md#keyboard-reference) (**Backslash+H** on a fresh development profile). Show the overlay. Use **Move displays** and **Lock displays** to place it clear of your controls. Watch the frame-time graph as you repeat the action.
2. Open **Capture**, choose **Continuous**, and arm once. Wait for **Installing** to finish and **Armed** to appear before starting the action. Note the recording ID and the indicator. A continuous recording keeps running after a hitch. Hide the panel to play.
3. Press **Backslash+Semicolon** as you begin the action. Press **Backslash+V** at the hitch, then **Backslash+Quote** as the action ends. Stop promptly to retain nearby frames. Sampling ends at Stop. Wait for **Removing** to finish and **Frozen** to appear.
4. In **Phases**, select the interval. To check a bookmark, use **Next marker** and **Go to frame**. For the slowest frame in the interval, open **Capture** and choose **Slowest**. In **Mods**, choose **Selected frame** on the main thread. Check that the frame number matches. If the view still shows an earlier frame, choose **All frames**, then **Selected frame** again. Write down the capture, phase, scope, frame number, boundary, leading mod GUID, observed self time, calls, and unexplained time. Record eligible, instrumented, and observed counts. A mod with no probes could still matter. If the recording lost history or cannot support a winner, report the gap.
5. Once you have a lead, open **Methods** and **Call tree**, then follow **Hot path**. In **Callers** and **Callees**, check both owners and the child’s calls, inclusive time, and observed self time. A measured parent can hide intervening code. Inspect one retained call in **Invocations**. Record its thread, sequence, parent, entry, exit, and frame range.
6. Leave the call open, export, wait for publication, save any notes, and choose **Finish**. Keep the ZIP or directory and any notes file. If writing fails, keep the game open, correct the problem, and retry the same recording.

## Check the suspected mod

**Profile this mod next run** queues one manual Arm in the current session. For a new game process, save a [whole-mod batch](../building.md#check-whole-mod-batches) instead.

1. Exit normally. In the same recording settings, set `BroadDiscovery = false`, `FocusedAction = SaveBatch`, `FocusedModGuid` to your recorded GUID, and `FocusedBatch = 1`. Start the game. Check the batch count and the saved preset message in `BepInEx/LogOutput.log`, then exit.
2. Set `FocusedAction = Use` and restart. Check the log for matched and stale methods. Recreate a stale selection before comparing runs. If more than 256 methods are eligible, each numbered batch needs its own recording.
3. Match the mission, speed, camera, and mod set. Arm in Continuous mode, wait for **Armed**, note the new recording ID, repeat the action and markers, and stop promptly. Wait for **Frozen**. Select this run’s own hitch. In **Methods**, record the method, its calls, valid samples, worst call, and timing distribution. Compare inclusive and observed self time on the main thread. Keep worker times separate. [Interpret the numbers](user-guide.md#investigate-a-slow-frame)
4. Inspect a call, export with it selected, and wait for success. Use the [offline review procedure](../building.md#check-a-selected-hitch) on each final. Compare each saved call with its own frame, thread, parent, timing, and coverage. A checkpoint has no invocation history. The focused batch omits other owners, so an unmeasured child can now contribute to its parent’s observed self time. Use the broad recording to check the cross-mod edge.

Finish the recording and exit. Restore the original configuration and saved preset, or return to ordinary manual recording with `BroadDiscovery = false` and `FocusedAction = Off`.

## Send useful feedback

Use the feedback route in your invitation. Include the build, platform, mission, reproduction steps, mod versions, capture reference, frame, suspected method, and any missing coverage. Explain whether it happened again. Report installation or data loss problems immediately. Review names and notes before sharing, and send captures only when needed.

**To go back**, finish saving, exit the game, set the preview folder aside, and restore your previous installation and matching settings. Keep newer recording data separately. Never overwrite your only copy or ask an older reader to rewrite newer files. If Keel reports a failure, keep the preview disabled and include the relevant report excerpt with your feedback.

[Known scope by round](../preview-schedule.md) · [Recording and recovery](user-guide.md) · [Automation](integrators.md)
