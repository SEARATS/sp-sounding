# Sounding | Offline PDF checks
# Purpose: catch regressions in the layout proof before saving it.
# Responsibilities: read the final PDF objects, text streams, and link destinations.

import re
from io import BytesIO

from pypdf import PdfReader


def require(condition, message):
    """Keep failures visible even when running Python with optimizations."""
    if not condition:
        raise ValueError(message)


def ordered(text, expected):
    """Check the reading sequence while allowing soft wraps in prose."""
    rest = " ".join(text.split())
    for part in expected:
        _, found, rest = rest.partition(part)
        require(found, f"Missing or out of order: {part}")


def check_pdf(data, meta, sections, commands, rows, url):
    """Reopen the proof and check text, fonts, figures, navigation, and examples."""
    pdf = PdfReader(BytesIO(data), strict=True)
    titles = list(sections.values())
    require(len(pdf.pages) == len(titles) == 5, "Unexpected proof length")
    require([entry.title for entry in pdf.outline] == titles, "Bookmark names")
    require([pdf.get_destination_page_number(entry) for entry in pdf.outline] == list(range(5)),
            "Bookmark destinations")
    require(meta["revision"] in pdf.metadata.subject and meta["guide_revision"] in pdf.metadata.subject,
            "Missing revision in document properties")
    printed = []
    page_ids = {page.indirect_reference.idnum: n for n, page in enumerate(pdf.pages, 1)}
    targets = [[2, 3, 4, 5, url], [3, 1], [4, 1], [5, 1], [3, 1]]
    for n, page in enumerate(pdf.pages, 1):
        text = page.extract_text()
        printed.append(text)
        fonts = page["/Resources"]["/Font"].get_object()
        require(len(fonts) >= 2, "Missing font")
        for ref in fonts.values():
            font = ref.get_object()
            require("/FontFile2" in font["/FontDescriptor"] and "/ToUnicode" in font,
                    "Missing embedded font or Unicode map")
        links = []
        for ref in page["/Annots"]:
            link = ref.get_object()
            require(link["/Subtype"] == "/Link", "Unexpected annotation")
            if "/Dest" in link:
                links.append(page_ids[link["/Dest"][0].idnum])
            else:
                links.append(link["/A"]["/URI"])
        require(links == targets[n - 1], f"Page {n} link destinations: {links}")
        references = [f"Page {p}" for p in links if isinstance(p, int) and p != 1]
        ordered(text, [titles[n - 1] if n > 1 else "CONTENTS", *references,
                       meta["edition"] + " " + meta["version"], f"{n} / 5"])
    ordered(printed[0], [meta["title"], meta["edition"] + " " + meta["version"],
                         meta["audience"], meta["platform"], *titles[1:]])
    ordered(printed[1], ["Action", "Frame time (ms)", "Budget", "38 ms",
                         "1 2 3 4 5 6 7 8 9 10 11 12", "Frame number",
                         "Figure 1", "Frame 8", "Expected result", "If the spike"])
    require("\n".join(commands) + "\n" in printed[2], "Broken command block")
    ordered(printed[2], [*commands, "Figure 2", "Usage", "Figure 3", "No controller",
                         "Read Usage", "Check the line", "If the version differs"])
    require(len(pdf.pages[2].images) == 1, "Expected one shared screenshot")
    for part, page in enumerate(printed[3:]):
        cells = []
        for name, description in rows[part * 10:part * 10 + 10]:
            cells.extend([name, description.replace("`", "")])
            for literal in re.findall(r"`([^`]+)`", description):
                require(literal in page, f"Broken code in {name}: {literal}")
        ordered(page, ["Table 1 (continued)" if part else "Table 1", "Command", "Purpose", *cells])
    print("Checked 5 pages, embedded fonts, reading order, 5 bookmarks, 13 links, "
          "page references, 3 captions, 2 commands, and 20 table rows.")
