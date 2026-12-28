# Illustrated PDF guides

**The [private investigation](#regenerate-the-private-investigation) is historical.** The owner rejected the pictured UI. The replacement guide needs a new build and fresh captures. The first-time reader checks and the three v1.0.0 editions remain open. Keep the four [Markdown guides](../../README.md#start-here) useful online. Generate a PDF edition of each from the same instructions. Match every edition to the build pictured and the commands it runs. [Preview schedule](../preview-schedule.md) · [Build sequence](../implementation-plan.md) · [Acceptance checks](../verification/planned-tests.md#illustrated-pdf-guides)

| Edition and source | Reader’s goal | What to illustrate | Worked examples |
|---|---|---|---|
| [First preview](preview.md) · [#126](https://github.com/SEARATS/sp-sounding/issues/126) | Reproduce a slowdown and send useful evidence | Aim for 12–16 screenshots, from the overlay to a focused trace and reopened frame. | Find an unknown suspect, repeat with focused probes, and recover from a failed save. |
| [Player quick start](quick-start.md) · [#128](https://github.com/SEARATS/sp-sounding/issues/128) | Make a first recording in one sitting | Aim for 8–12 screenshots with one clear action per figure. | Catch a hitch automatically, then record a longer session and save it safely. |
| [Complete user guide](user-guide.md) · [#129](https://github.com/SEARATS/sp-sounding/issues/129) | Choose the right view, setting, or command and interpret the results | Aim for 30 or more screenshots covering every shipped tab, key dialogs, graphs, and recovery states. | Follow at least one investigation per major workflow and show a runnable example for each of the 20 commands. |
| [Developer and integrator guide](integrators.md) · [#130](https://github.com/SEARATS/sp-sounding/issues/130) | Drive a recording from another tool and use the data | Aim for 8–12 screenshots of the running integration, recorded state, imported data, and diagnostics. | Script a timed capture, build a .NET consumer, recover a lost reply, and import a recording into a third-party tool. |

These counts guide planning. Choose images that answer a question. A second picture of the same panel earns its place when the reader needs to see what changed. Track coverage by workflow and flag missing steps during review.

## First preview

[Phase 3.6](https://github.com/SEARATS/sp-sounding/issues/123) retains the completed layout proof and the investigation scenario from [#52](https://github.com/SEARATS/sp-sounding/issues/52). Resume [#126](https://github.com/SEARATS/sp-sounding/issues/126) after the [UI rework](https://github.com/SEARATS/sp-sounding/issues/225). Confirm the exact build and obtain fresh permission before capture on Windows and Ubuntu/Proton. The original clearance covers only private guide captures of 0.3.20.3. Follow the [approval rules](../../AGENTS.md#phase-35-and-36-approvals). Invitations remain a separate decision.

1. **Check the shared layout** in [#125](https://github.com/SEARATS/sp-sounding/issues/125). [Regenerate the five-page proof](#regenerate-the-layout-proof) with a full view, enlarged detail, numbered callouts, a graph, a multi-page table, and copyable commands.
2. **Follow one investigation** in [#126](https://github.com/SEARATS/sp-sounding/issues/126). Use the same scenario, mod versions, camera, and workload for the broad and focused runs. Label each run and its own capture, segment, and frame. Keep the answer out of the opening walkthrough so readers can try finding the suspect.
3. **Check the finished guide** in [#127](https://github.com/SEARATS/sp-sounding/issues/127). Give a new tester on each platform the PDF and exact package. Without prompting, can they find the suspect, identify a measured method, explain one coverage limit, reopen the right frame, and prepare a useful report? Record where they hesitate, revise the steps, and repeat the affected checks.

### Screenshot sequence

| Scene | Pair the picture with an action and an observable result |
|---|---|
| Place the overlay | Show the panel command, unlocked handles, and locked graph beside the mission. Point out the recording indicator, reference line, and a real spike. |
| Record the event | Show the continuous mode and discovery preset, a named phase, a bookmark, and the transition to Frozen. Make the capture reference readable. |
| Find a lead | Show the chosen interval, slowest retained frame, expandable mod ranking, per-mod and per-caller trends, and eligible, instrumented, and observed counts. Mark any unexplained time. |
| Check the lead | Show the saved focused selection, a fresh run, and the method detail. Locate thread, calls, inclusive time, observed self time, and worst call. |
| Trace the call | Expand a cross-mod path, switch between callers and callees, and follow the hot path to one invocation. Explain the valid sample count, a percentile, and an instrumentation gap. |
| Save and reopen | Show successful publication, the same frame and retained call in the reopened result, and what changes after Finish. Include a separate failed export and retry with the original recording still present. |
| Report and roll back | Explain how measurement can distort timing. Provide a filled-in, sanitized feedback example, limitations, and instructions to preserve recordings while restoring the previous install. |

**Example of a timing explanation.** A measured parent takes 8 ms, including a 3 ms child. Its observed self time is 5 ms. Show which row is the parent, where to find the child, and why adding 8 and 3 would double-count work. These are illustrative numbers. Use the actual values from the pictured run in the published walkthrough. State whether missing probes could change the interpretation.

## Full release

[Phase 4.3.1](https://github.com/SEARATS/sp-sounding/issues/124) follows the [4.3 qualification](https://github.com/SEARATS/sp-sounding/issues/62). Use the verified procedures, examples, and support limits from [#65](https://github.com/SEARATS/sp-sounding/issues/65). Produce the three guides in parallel. Finish their combined review in [#131](https://github.com/SEARATS/sp-sounding/issues/131) before [#67](https://github.com/SEARATS/sp-sounding/issues/67) pins the release candidate documentation.

- **Quick start.** Pair each step with the next visible result. Include the graph before and after a hitch, the difference between Freeze and Stop now, the published path, and the reopened selection. Show when it is safe to Finish and arm again.
- **User guide.** Demonstrate a change in call frequency versus cost per call, a changed hot path, and a withheld comparison using [#189](https://github.com/SEARATS/sp-sounding/issues/189). Include annotated tours of Capture, Phases, Mods, Methods, Memory, Compare, Options, and other shipped views. Contrast a single expensive call with many inexpensive ones. Compare the same workload with different mod versions, explain an unavailable counter, and show how to spot incomplete coverage. Walk through keyboard remapping, storage selection, manual takeover, and recovery. Show the corresponding CLI steps where supported. Give every command a purpose, invocation, expected result, and likely failure. Use disposable recordings to demonstrate destructive commands.
- **Integrator guide.** Show a script beside the live recorder, a complete buildable Sounding.Client example, the pending request and recovered outcome, and a chart produced from the same saved recording. Include commands for both shells, representative JSON and CSV, validation, and expected exit codes. Trace the same capture GUID from command result to import. Label the time axis, missing samples, and segment boundaries.

Use the qualified [caller analysis](../design/later-milestones.md#167--method-and-caller-analysis) evidence for the integrator example. Verify retained parent links, unavailable detail in older recordings, and the limits of checkpoint recovery.

## Production and review

### Regenerate the layout proof

This offline sample exercises the page design. The private investigation has its own inputs and output. Keep this sample available for layout checks. No game, plugin build, package, or network connection is needed to generate the proof.

Use a clean Python 3.12 environment at the repository root. Install the [pinned dependencies](pdf/requirements.txt) once with `python -m pip install -r docs/guides/pdf/requirements.txt`. For disconnected setup, supply the four matching wheels with `--no-index --find-links <wheel-directory>`. The verified environment used CPython 3.12.14, ReportLab 4.4.9, Pillow 13.0.0, charset-normalizer 3.5.2, and pypdf 6.21.4. ReportLab supplies Bitstream Vera Sans regular and bold. Both fonts are embedded.

Run this command from the repository root.

```text
python docs/guides/pdf/proof.py
```

The [generator](pdf/proof.py) prints the checked filename and SHA-256. Expect `artifacts/guide-proofs/Sounding-Preview-0.3.20.3-proof.pdf`. Compare two clean runs with the [recorded digest](../verification/milestone-3.md#36a--offline-pdf-layout). Keep proofs and review renders under ignored `artifacts/`, outside the Workshop package.

| Page | Source and review |
|---|---|
| 1 | Check the edition, build, audience, platform, and revisions against [proof.json](pdf/proof.json). Follow all four contents entries and the running **Contents** links. The sole online link identifies the Markdown source at a fixed revision. |
| 2 | [Preview action](preview.md#find-a-slowdown) and [graph explanation](user-guide.md#read-the-overlay-and-the-panel). Figure 1 uses illustrative data. Frame 8 exceeds the dashed 20 ms budget by 18 ms. |
| 3 | [Version command](integrators.md#check-the-installed-and-running-versions) and [help command](user-guide.md#cli-reference). Figures 2 and 3 use the same [sanitized screenshot](pdf/help.png) of standalone Windows help in a text control. Check both callouts and the enlarged line against the captions. Copy each command on one line. With the matching tool on PATH, expect `0.3.20.3` and the help text including `No controller or game installation required.` |
| 4–5 | [CLI reference](user-guide.md#cli-reference). Check the repeated header, ten rows per page, unbroken inline options, continuation link, and return to the examples. |

The [shared layout](pdf/layout.py) numbers figures, derives page references from the ordered destinations, and keeps code, table rows, and captions together. Each edition supplies its page order, selected Markdown, figures, and metadata. When inputs change, review the excerpts and pixel coordinates, update the build and guide revisions, set `source_date_epoch` to the guide commit time in Unix seconds, and check the image and tool digests. Never put private originals into the layout, even behind a crop. The PDF retains the full image.

The [offline checks](pdf/review.py) reopen the generated bytes before writing the file. They verify text order, embedded fonts and Unicode maps, page references, bookmarks, links, captions, commands, and table cells. After a successful run, [inspect every page](#generate-and-inspect). For example, with Poppler 26.11.0, use `pdftoppm -r 100 -png <pdf> artifacts/guide-proofs/page` and `pdftoppm -gray -r 96 -png <pdf> artifacts/guide-proofs/gray`, substituting the output path for `<pdf>`. Fix issues in the source, regenerate, and repeat the checks.

### Regenerate the private investigation

[Task #126](https://github.com/SEARATS/sp-sounding/issues/126) uses the [shared layout](pdf/layout.py) and [preview quick start](preview.md) to follow a hitch across two recordings. The [verification record](../verification/milestone-3.md#36b--illustrated-investigation) pins the generator, build, PDF, scope, and limitations. The guide is for internal review only. Its creation gives no permission to distribute the package or PDF.

Use the [proof environment](#regenerate-the-layout-proof) and the retained, reviewed `artifacts/task-126/revision-3/inputs/` folder. This private folder contains `edition.json`, the illustrated Markdown, and 25 sanitized PNGs. Write each numbered instruction as a bold action followed by an explanation. Use the same spacing, type sizes, and padding throughout the document. Keep raw images and recordings separate. A public checkout alone cannot generate the investigation. Do not substitute the proof, the sealed assignment, or earlier diagnostics.

```text
python docs/guides/pdf/investigation.py
```

The [generator](pdf/investigation.py) checks the manifest digest, both Markdown sources, the shared instructions, the command list, and each image before accepting the edition. The cover identifies the package source and quick-start revision. The manifest pins the private text and figures and supplies the quick-start commit time for reproducible PDF dates. The generator reopens the bytes, compares complete embedded images with their reviewed inputs, and checks fonts, captions, reading order, commands, page references, links, and bookmarks. Expect `artifacts/task-126/revision-3/Sounding-Preview-0.3.20.3-investigation-r3.pdf` and its SHA-256. Leave the package and proof directories alone.

| Pages | What to check |
|---|---|
| 1 | Follow each contents link. Count the cover as page 1. Check the first numbered footer against physical page 2. |
| 2–5 | Place the overlay, arm manually, mark the interval, and distinguish the bookmark from the slowest frame. Stop here to record a prediction. |
| 6–9 | Compare the ranking with coverage, follow both directions across owners, and account for three complete calls. Check the parent, the costliest branch, and the inspected child. |
| 10–11 | Check failure, the retained recording, successful retry, and Idle. The path is masked. Validate the final and reopen the selection with the [separate development reader](../building.md#check-a-selected-hitch) before Finish. |
| 12–14 | Save a batch and restart. Match the new recording to its own focused method and reopened root. Explain the effect of omitting child probes. |
| 15–16 | Check measurement overhead, platform limits, a filled report, data preservation, and rollback. The [first-time walkthroughs in #127](https://github.com/SEARATS/sp-sounding/issues/127) remain separate. |

The 25 figures include enlarged details and short state sequences so readers can distinguish changes such as a failed write, a locked destination, and a successful retry. To review a change, repeat the [page checks](#generate-and-inspect) on the matching edition. Never replace a reviewed digest simply to pass a failed check.

### Shared page design

Apply the [documentation design standard](../documentation-design.md) to all editions. Use the same typography, figure numbering, and navigation. Show the exact version on the cover and in the running footer. Mark the early-access edition **Preview** in both places. Use a clear distinction between an action, the result to check, and advice for recovery.

Count the cover as page 1. On subsequent pages, use a single footer with one physical page number, starting at **Page 2**. Use the contents on the cover and bookmarks for navigation. Number yellow callouts consecutively across all figures in one demonstrated task. Restart at 1 only for a new task. Pair every callout with its numbered instruction.

For a typical walkthrough, start with the question the reader is trying to answer. Center each figure label and caption above the image with equal insets. Put the matching yellow circles and bold actions in the shaded area directly beneath it. Separate that group from the next figure. Enlarge the important detail, such as the selected method’s self time. Close with the expected result and a short explanation of what to try if the reader sees something different. Keep the figure, caption, and related steps together. Use a full-width layout for code and dense screens.

### Capture the evidence

- Use real screenshots of the exact build. Record the build number, source revision, OS, display scaling, enabled mods, scenario, figure ID, and related recording or command for each image. Show platform differences where they affect a step. Recheck both platforms even when they look the same.
- Keep raw captures, proof copies, and review renders under ignored `artifacts/` according to the [evidence rules](../../AGENTS.md#verification-evidence). Retain the sanitized inputs needed to regenerate each edition. Exclude account details, private paths, save names, personal labels, and private logs from images, text, metadata, and links. Inspect the finished files again after redaction.
- Begin each unfamiliar view with enough context to locate it. Follow with a sharp crop at readable size. Use consistent numbered callouts tied to the steps, never cover the relevant value, and give each figure a caption that explains what to notice. Include a text equivalent for each key observation. Distinguish states with labels as well as color.
- Use live text for every command, shortcut, code block, output excerpt, and table. Pair screenshots of a terminal or editor with selectable examples. Show expected output and explain which identifiers or paths a reader should replace.

### Generate and inspect

1. Keep the build instructions, guide sources, figure references, and shared styles together. Document a repeatable command, tool versions, fonts, metadata inputs, and output names. Keep PDF generation independent of game packaging. From a clean setup, regenerate each edition without hand-editing the PDF.
2. Give each edition its audience, build version, platform scope, and revision. Use consistent headings, page numbers, margins, and captions. Add linked contents, PDF bookmarks, internal cross-references, and a command index for the long reference. Embed fonts and preserve searchable text, sensible reading order, and usable links. The core walkthrough must work offline.
3. Render **every page** to an image and inspect at normal reading size. Check UI labels, figure placement, caption breaks, contrast, glyphs, tables, code wrapping, links, and page numbers. Check representative dense pages in a grayscale print preview. Correct clipped or overlapping elements in the source and render again.
4. Open the PDFs on Windows and Linux. Follow the steps from the PDF. Copy and run the examples, build the sample consumer, and compare the results with the documented outputs. Verify internal navigation and external links. Record the tested build, source revision, PDF filename and SHA-256, reader, platform, corrections, and pass or outstanding gaps for each edition.

### Deliver the right edition

| Stage | Required handoff |
|---|---|
| First preview | Keep the four-component build number in the filename and on the cover. Supply the approved PDF with the invitation through the same restricted channel. Keep notes about unavailable features visible. |
| Optional refresh | Repeat the affected walkthroughs, replace changed screenshots, and issue a newly versioned preview guide. Keep the previous edition paired with its original build. |
| Release candidate | [#67](https://github.com/SEARATS/sp-sounding/issues/67) reconciles all three PDFs against the candidate before tagging. Regenerate affected pages after any build or UI change and repeat visual and workflow checks. |
| Tagged build | [#68](https://github.com/SEARATS/sp-sounding/issues/68) checks the edition labels, examples, installed files, links, and hashes against the tag. Correct any drift and repeat the affected checks before publication. |
| Stable release | [#69](https://github.com/SEARATS/sp-sounding/issues/69) publishes the three versioned PDFs as separate documentation assets on the approved GitHub Release. Link each guide from the release notes and Workshop description, then download and open each linked file. Keep the [approved mod package](../design/client-tasks.md#152--combined-sounding-distribution) unchanged. |
