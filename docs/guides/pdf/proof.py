# Sounding | Offline guide proof
# Purpose: exercise the shared layout with representative Markdown and a safe image.
# Responsibilities: read the guide excerpts, compose the proof, and verify the saved PDF.

import json
import os
import re
from hashlib import sha256
from io import BytesIO
from pathlib import Path

from reportlab.lib.utils import ImageReader

from layout import BOLD, GOLD, HEIGHT, INK, LEFT, MIST, MUTED, PAPER, RIGHT, SPAN, TEAL, WIDTH, Guide
from review import check_pdf

HERE = Path(__file__).resolve().parent
OUTPUT = HERE.parents[2] / "artifacts" / "guide-proofs"
SECTIONS = {
    "cover": "Contents",
    "graph": "Which frame ran long?",
    "help": "Can I use help offline?",
    "commands": "Commands from start to sessions",
    "more": "Commands from captures to export",
}


def section(file, heading):
    """Select one level-two Markdown section and fail on missing or duplicate matches."""
    source = (HERE.parent / file).read_text(encoding="utf-8-sig")
    _, rest = source.split(f"\n## {heading}\n")
    return rest.split("\n## ")[0]


def excerpt(pattern, source):
    """Require a unique source match so edits cannot silently drop an example."""
    result, = re.findall(pattern, source, re.MULTILINE)
    return result


def inputs(meta):
    """Read live prose, literal commands, the reference table, and the reviewed image."""
    preview = section("preview.md", "Find a slowdown")
    overlay = section("user-guide.md", "Read the overlay and the panel")
    cli = section("user-guide.md", "CLI reference")
    versions = section("integrators.md", "Check the installed and running versions")
    action = excerpt(r"Watch the frame-time graph [^.]+\.", preview)
    result = excerpt(r"^- \*\*Game FPS\*\* (.+)$", overlay)
    commands = [excerpt(r"Use `(sounding-cli --version)` for the CLI number", versions),
                excerpt(r"`(sounding-cli help help)` to learn the syntax", cli)]
    rows = re.findall(r"^\| \[`(\w+)`\]\([^)]+\) \| ([^|]+) \|$", cli, re.MULTILINE)
    if len(rows) != 20 or len(dict(rows)) != 20:
        raise ValueError("Expected 20 distinct commands in the guide")
    for offset, key in [(0, "commands"), (10, "more")]:
        if not SECTIONS[key].endswith(f"{rows[offset][0]} to {rows[offset + 9][0]}"):
            raise ValueError("Update the command ranges in the contents")
    image = (HERE / meta["help"]["file"]).read_bytes()
    if sha256(image).hexdigest() != meta["help"]["sha256"] or commands[1] != meta["help"]["command"]:
        raise ValueError("Recheck the help figure and command together")
    return action, f"Game FPS {result}", commands, rows, ImageReader(BytesIO(image))


def cover(g, meta, url):
    """Put the audience, source revisions, and linked contents on the cover."""
    g.begin("cover")
    g.box(0, 0, WIDTH, 306, INK)
    g.text(LEFT, 56, "SEARATS     /     SEA POWER", 11, BOLD, GOLD)
    g.text(LEFT, 140, meta["title"], 52, BOLD, PAPER)
    g.text(LEFT, 181, f"{meta['edition']} {meta['version']}    /    {meta['purpose']}", 17, BOLD, PAPER)
    # A depth scale and a single sweep echo the graph on the next page.
    for i in range(61):
        x = LEFT + i * SPAN / 60
        g.line(x, 291, x, 273 if i % 5 == 0 else 285, "#739DA5")
    for i, height in enumerate([3, 6, 11, 7, 3, 9, 16, 34, 61, 31, 13, 7, 5, 2]):
        x = LEFT + (i + 35) * SPAN / 60
        g.line(x, 264, x, 264 - height, GOLD if i == 8 else "#7DD6C5", 4)
    g.text(LEFT, 356, "Frame time and offline help", 23, BOLD)
    g.text(LEFT, 384, f"{meta['audience']}    /    {meta['platform']}", 12, color=MUTED)
    g.text(LEFT, 412, "This sample uses illustrative timings. No preview has been issued.", 11)
    g.text(LEFT, 473, "CONTENTS", 10, BOLD, TEAL)
    for index, key in enumerate(list(g.sections)[1:]):
        g.link(key, 514 + index * 41)
    g.text(LEFT, 708, "SOURCE REVISIONS", 9, BOLD, MUTED)
    g.text(LEFT, 730, f"Build   {meta['revision'][:12]}     /     Guides   {meta['guide_revision'][:12]}", 10)
    g.text(LEFT, 756, "Open the Markdown user guide online", 10, BOLD, TEAL)
    g.line(LEFT, 759, LEFT + 214, 759, TEAL)
    g.pdf.linkURL(url, (LEFT, HEIGHT - 763, LEFT + 214, HEIGHT - 744), relative=0)
    g.end()


def graph(g, action, explanation):
    """Illustrate the budget with synthetic intervals and a labeled numeric equivalent."""
    g.begin("graph", "Reading the overlay")
    g.text(LEFT, 145, "Action", 12, BOLD, TEAL)
    g.text(LEFT, 168, action, 12)
    g.box(LEFT, 196, SPAN, 262, MIST)
    g.text(LEFT + 16, 222, "Frame time (ms)", 11, BOLD)
    g.text(RIGHT - 16, 222, "Illustrative data", 10, BOLD, MUTED, align="right")
    samples = [13, 12, 15, 14, 12, 16, 15, 38, 16, 12, 14, 15]
    budget = 20
    left, right = LEFT + 50, RIGHT - 26
    for tick in range(40, -1, -10):
        y = 403 - 4 * tick
        g.text(left - 10, y + 3, str(tick), 10, color=MUTED, align="right")
        if tick == budget:
            g.pdf.setDash(5, 4)
            g.line(left, y, right, y, INK, 1.4)
            g.pdf.setDash()
            g.text(left + 4, y - 8, f"Budget   {budget} ms", 10, BOLD)
        else:
            g.line(left, y, right, y)
    points = [(left + i * (right - left) / (len(samples) - 1), 403 - 4 * ms)
              for i, ms in enumerate(samples)]
    for start, end in zip(points, points[1:]):
        g.line(*start, *end, TEAL, 2.5)
    for value, (x, y) in zip(samples, points):
        g.box(x - 3, y - 3, 6, 6, TEAL)
        if value > budget:
            g.box(x - 5, y - 5, 10, 10, INK)
            g.box(x - 3, y - 3, 6, 6, GOLD)
            g.text(x + 12, y + 4, f"{value} ms", 11, BOLD)
    # Keep the frame scale contiguous when readers copy the chart text.
    for number, (x, _) in enumerate(points, 1):
        g.text(x, 421, str(number), 10, align="center")
    g.text(WIDTH / 2, 445, "Frame number", 10, BOLD, align="center")
    g.caption(482, "Frame 8 took 38 ms, exceeding the 20 ms budget by 18 ms. "
                   "The other eleven intervals stayed below the dashed line.")
    g.text(LEFT, 547, "Expected result", 12, BOLD, TEAL)
    g.paragraph(LEFT, 570, explanation, lines=4)
    g.text(LEFT, 663, "If the spike is hard to find", 12, BOLD, TEAL)
    g.paragraph(LEFT, 686, "Read the scale in milliseconds. Check that you are looking at frame "
                "time, then compare the same action again. A peak alone cannot identify its cause.")
    g.link("help", 758, "Check the installed command syntax")
    g.end()


def help_page(g, version, commands, image):
    """Pair live commands with numbered callouts and a native-resolution detail."""
    g.begin("help", "Using the CLI")
    g.text(LEFT, 132, "With sounding-cli on PATH, run each line in PowerShell. No arguments need replacing.")
    g.code(149, commands)
    g.text(LEFT, 234, f"Expect {version} on the first line of output, then the help page below.", 11)
    g.screenshot(image, 260, [94, 426])
    g.caption(508, "Windows text view of the complete help output. Locate Usage near "
                   "the top and the offline requirement just above Examples.")
    g.detail(image, 548, (0, 405, 820, 42))
    g.caption(612, "Detail from callout 2. No controller or game installation required.")
    for number, text in [(1, "Read Usage. The command name in brackets is optional."),
                         (2, "Check the line above Examples. Help works with the game closed.")]:
        y = 638 + (number - 1) * 28
        g.callout(number, LEFT + 10, y)
        g.text(LEFT + 32, y + 4, text, width=SPAN - 32)
    g.paragraph(LEFT, 706, "If the version differs, check which copy your shell found. "
                "Use the executable from the matching package before comparing the syntax.", lines=2)
    g.link("commands", 758, "Look up a command")
    g.end()


def table(g, rows):
    """Repeat the header and keep descriptions with their commands across pages."""
    for part, key in enumerate(["commands", "more"]):
        g.begin(key, f"CLI reference    /    {part + 1} of 2")
        g.text(LEFT, 137, "Table 1" + (" (continued)" if part else ""), 11, BOLD, TEAL)
        g.text(LEFT, 158, "Use sounding-cli followed by a command. Some commands require a live recorder.")
        g.table(182, ("Command", "Purpose"), rows[part * 10:part * 10 + 10])
        if part:
            g.link("help", 758, "Return to the copyable examples")
        else:
            g.link("more", 758, "Continue Table 1")
        g.end()


def main():
    """Write only a checked proof under ignored artifacts, independent of packaging."""
    meta = json.loads((HERE / "proof.json").read_text(encoding="utf-8"))
    if not re.fullmatch(r"\d+\.\d+\.\d+\.\d+", meta["version"]):
        raise ValueError("Expected a four-part development version")
    action, explanation, commands, rows, image = inputs(meta)
    url = f"https://github.com/SEARATS/sp-sounding/blob/{meta['guide_revision']}/docs/guides/user-guide.md"
    # Pin both PDF dates and the document ID to the Markdown revision's commit time.
    os.environ["SOURCE_DATE_EPOCH"] = str(meta["source_date_epoch"])
    stream = BytesIO()
    guide = Guide(stream, meta, SECTIONS)
    cover(guide, meta, url)
    graph(guide, action, explanation)
    help_page(guide, meta["version"], commands, image)
    table(guide, rows)
    guide.save()
    data = stream.getvalue()
    check_pdf(data, meta, SECTIONS, commands, rows, url)
    OUTPUT.mkdir(parents=True, exist_ok=True)
    path = OUTPUT / f"Sounding-{meta['edition']}-{meta['version']}-proof.pdf"
    path.write_bytes(data)
    print(f"{path.name}   SHA-256 {sha256(data).hexdigest()}")


if __name__ == "__main__":
    main()
