# Sounding | Illustrated preview investigation
# Purpose: build the private, versioned walkthrough independently of the plugin and layout proof.
# Responsibilities: admit only reviewed inputs, lay out the Markdown, and verify the finished bytes.

import json
import os
import re
from hashlib import sha256
from io import BytesIO
from pathlib import Path

from PIL import Image
from pypdf import PdfReader
from reportlab.lib.utils import ImageReader, simpleSplit

from layout import BODY, BOLD, GOLD, INK, LEFT, MIST, MUTED, PAPER, SPAN, TEAL, Guide
from review import ordered, require

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2] / "artifacts" / "task-126" / "revision-2"
INPUTS = ROOT / "inputs"
EDITION = "d16b88b78a8e6335121b4c939538672a1efd9daa36a4fcf72968630879149cad"


def read_source():
    """Bind the reviewed figure set and the guide text to this edition."""
    path = INPUTS / "edition.json"
    require(path.is_file(), "Private #126 inputs required. See docs/guides/pdf-editions.md.")
    manifest = path.read_bytes()
    require(sha256(manifest).hexdigest() == EDITION, "Unreviewed edition manifest")
    meta = json.loads(manifest)
    source = (INPUTS / "investigation.md").read_text(encoding="utf-8")
    quick = (HERE.parent / "preview.md").read_text(encoding="utf-8")
    for key, content in [("source", source), ("quick_start", quick)]:
        require(sha256(content.encode()).hexdigest() == meta[key], "Guide source changed")
    for token, literal in meta["excerpts"].items():
        require(literal in quick and source.count(token) == 1, f"Check excerpt {token}")
        source = source.replace(token, literal.replace("**", "").replace(chr(96), ""))
    require(re.findall(r"^    (.+)$", source, re.MULTILINE) == meta["commands"],
            "Check command list")
    chapters = {}
    for section in source.strip().split("\n## "):
        title, *paragraphs = section.removeprefix("## ").splitlines()
        require(title and title not in chapters, "Duplicate or empty title")
        chapters[title] = [p for p in paragraphs if p]
    return meta, chapters


def screenshot(key, meta):
    """Reject substituted, transparent, or metadata-bearing inputs before embedding any pixels."""
    require(re.fullmatch("[a-z]+", key), "Figure name")
    data = (INPUTS / f"{key}.png").read_bytes()
    require(sha256(data).hexdigest() == meta["images"][key], f"Review {key}")
    with Image.open(BytesIO(data)) as im:
        require(im.format == "PNG" and im.mode in ("RGB", "RGBA") and im.n_frames == 1,
                f"Unexpected image format for {key}")
        require(not im.getexif() and not im.text and not im.info.keys() - {"dpi", "gamma", "srgb"},
                f"Unexpected metadata in {key}")
        if im.mode == "RGBA":
            require(im.getchannel("A").getextrema() == (255, 255), "Transparent pixels")
        return ImageReader(im.convert("RGB"))


def cover(g, meta):
    """Keep the opening exercise blind to the reader and all navigation local."""
    g.begin("cover")
    g.box(LEFT, 40, SPAN, 149, INK)
    g.box(LEFT, 40, 6, 149, GOLD)
    g.text(LEFT + 21, 71, g.label, 12, BOLD, PAPER)
    g.text(LEFT + 20, 115, "Trace a hitch", 34, BOLD, PAPER)
    g.text(LEFT + 22, 145, meta["audience"], 12, BODY, PAPER)
    g.text(LEFT + 22, 170, meta["platform"], 10, BOLD, GOLD)
    g.text(LEFT, 216, "INTERNAL REVIEW    /    " + meta["purpose"].upper(), 10, BOLD, TEAL)
    g.paragraph(LEFT, 239, meta["intro"])
    g.text(LEFT, 292, "CONTENTS", 10, BOLD, MUTED)
    others = list(g.sections)[1:]
    pitch = min(34, 412 / len(others))
    require(pitch >= 24, "Split the contents")
    for index, key in enumerate(others):
        g.link(key, 323 + pitch * index)
    for i, field in enumerate(("revision", "guide_revision")):
        g.text(LEFT, 743 + 17 * i, ("Build  " if i == 0 else "Quick start  ") + meta[field],
               9, BODY, MUTED)
    g.end(compact=True)


def chapter(g, key, lines, meta, figures):
    """Start numbering at the task heading and continue across all of its figures."""
    g.begin(key, lines[0])
    y = 124
    expected = [g.sections[key]]
    steps = []
    next_step = 1
    index = 1
    while index < len(lines):
        line = lines[index]
        index += 1
        if line.startswith("!["):
            require(not steps, "Missing numbered action")
            match = re.fullmatch(r"!\[(.+)\]\(([a-z]+)\.png\) ([0-9,]+)", line)
            require(match, f"Bad figure in {key}")
            caption, item, coords = match.groups()
            image = screenshot(item, meta)
            require(item not in figures, f"Repeated image {item}")
            figures[item] = (g.page, image.getSize(), sha256(image.getRGBData()).digest())
            w, h = image.getSize()
            rows = [int(n) for n in coords.split(",")]
            require(all(0 < n < h for n in rows), f"Callout outside {item}")
            width = min(SPAN - 45, meta["widths"].get(item, SPAN - 45))
            ratio = width / w
            require(all((b - a) * ratio >= 22 for a, b in zip(rows, rows[1:])), "Callout overlap")
            g.screenshot(image, y + 10, rows, width=width, first_step=next_step)
            y += h * ratio + 35
            g.caption(y, caption)
            expected.extend([f"Figure {g.figure}", caption])
            y += 18 + 14 * (len(simpleSplit(caption, BODY, 10, SPAN - 61)) - 1)
            steps = list(range(next_step, next_step + len(rows)))
            next_step += len(rows)
        elif line.startswith("    "):
            commands = [line.strip()]
            while index < len(lines) and lines[index].startswith("    "):
                commands.append(lines[index].strip())
                index += 1
            g.code(y, commands)
            expected.extend(commands)
            y += 26 + 21 * len(commands)
        elif line.startswith("### "):
            g.text(LEFT, y + 12, line[4:], 12, BOLD, TEAL)
            expected.append(line[4:])
            y += 22
        else:
            note = line.startswith("> ")
            numbered = re.match(r"^(\d+)\. ", line)
            if numbered:
                require(steps and steps.pop(0) == int(numbered[1]), "Unmatched step")
                g.text(LEFT + 10, y + 12, numbered[1] + ".", 11, BOLD, TEAL, align="center")
                line = line[numbered.end():]
            if note:
                line = line[2:]
            offset = 35 if numbered else 12 if note else 0
            width = SPAN - offset - (12 if note else 0)
            height = len(simpleSplit(line, BODY, 11, width)) * 15
            if note:
                g.box(LEFT, y, SPAN, height + 14, MIST)
                g.box(LEFT, y, 3, height + 14, TEAL)
            g.paragraph(LEFT + offset, y + (18 if note else 12), line, width, 11, 15, 6)
            expected.append(line)
            y += height + (23 if note else 10)
    require(not steps and y <= 744, f"Review page {g.page}, content ends at {y:.1f}")
    g.end(compact=True)
    return expected, next_step - 1


def verify(pdf, sections, expected, meta, figures):
    """Check every page, bookmark, internal link, font, caption, and copyable example."""
    doc = PdfReader(BytesIO(pdf), strict=True)
    n = len(sections)
    require(len(doc.pages) == n and [p.title for p in doc.outline] == list(sections.values()),
            "Sections do not match the PDF")
    require([doc.get_destination_page_number(p) for p in doc.outline] == list(range(n)), "Bookmarks")
    require(meta["revision"] in doc.metadata.subject and meta["guide_revision"] in doc.metadata.subject,
            "Cover metadata")
    ids = {p.indirect_reference.idnum: i for i, p in enumerate(doc.pages, 1)}
    for i, page in enumerate(doc.pages, 1):
        links = [link.get_object() for link in page.get("/Annots", [])]
        want = list(range(2, n + 1)) if i == 1 else []
        require(all("/A" not in link and link["/Subtype"] == "/Link" for link in links)
                and [ids[link["/Dest"][0].idnum] for link in links] == want, f"Links on {i}")
        for ref in page["/Resources"]["/Font"].get_object().values():
            font = ref.get_object()
            require("/FontFile2" in font["/FontDescriptor"] and "/ToUnicode" in font, "Font")
        # A clip in the viewer can conceal original pixels in the file. Compare the entire image.
        embedded = []
        for ref in page["/Resources"].get("/XObject", {}).values():
            obj = ref.get_object()
            require(obj["/Subtype"] == "/Image" and obj["/ColorSpace"] == "/DeviceRGB"
                    and "/SMask" not in obj and "/Mask" not in obj, f"Unexpected object on {i}")
            embedded.append(((obj["/Width"], obj["/Height"]), sha256(obj.get_data()).digest()))
        approved = [(size, digest) for p, size, digest in figures.values() if p == i]
        require(sorted(embedded) == sorted(approved), f"Check embedded pixels on page {i}")
        text = page.extract_text()
        content, count = expected[i - 1]
        footer = ["Preview " + meta["version"]]
        if i > 1:
            footer.append(f"Page {i}")
            numbers = [str(step) for step in range(1, count + 1)]
            require(re.findall(r"^(\d+)$", text, re.MULTILINE) == numbers, f"Markers on {i}")
            require(re.findall(r"^(\d+)\.$", text, re.MULTILINE) == numbers, f"Steps on {i}")
            require("Contents" not in text and not re.search(r"\d+ / \d+$", text), "Extra footer")
        ordered(text, [*content, *footer])
        require(re.findall(r"Page (\d+)", text) == [str(t) for t in want or [i]], "References")
        for command in meta["commands"]:
            if command in content:
                require(command in text.splitlines(), f"Broken command on {i}")
        require(not re.search(r"(?i)([a-z]:\\|/home/|/users/|@|\.vhdx|\.log:)", text), "Private detail")


def main():
    """Write only the verified private edition, leaving the offline layout proof unchanged."""
    meta, chapters = read_source()
    os.environ["SOURCE_DATE_EPOCH"] = str(meta["source_date_epoch"])
    stream = BytesIO()
    sections = {"cover": "Contents", **{str(i): t for i, t in enumerate(chapters, 1)}}
    guide = Guide(stream, meta, sections)
    cover(guide, meta)
    figures, expected = {}, [(["CONTENTS", *list(chapters)], 0)]
    for i, lines in enumerate(chapters.values(), 1):
        expected.append(chapter(guide, str(i), lines, meta, figures))
    require(set(figures) == set(meta["images"]), "Unaccounted figure")
    guide.save()
    data = stream.getvalue()
    verify(data, sections, expected, meta, figures)
    path = ROOT / f"Sounding-Preview-{meta['version']}-investigation-r2.pdf"
    path.write_bytes(data)
    print(f"{len(sections)} pages, {len(figures)} figures, {len(data)} bytes")
    print(path.name, sha256(data).hexdigest())


if __name__ == "__main__":
    main()
