# Sounding | Shared PDF layout
# Purpose: give the illustrated guides common page furniture and typography.
# Responsibilities: measure text, number figures and pages, and link each edition.

from pathlib import Path

import reportlab
from reportlab.lib.colors import HexColor
from reportlab.lib.pagesizes import A4
from reportlab.lib.utils import simpleSplit
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen.canvas import Canvas

WIDTH, HEIGHT = A4
LEFT, RIGHT = 46, WIDTH - 46
SPAN = RIGHT - LEFT
INK, TEAL, MUTED = "#102938", "#006962", "#425D69"
PAPER, MIST, RULE, GOLD = "#FFFFFF", "#EDF5F4", "#BFCFCE", "#FFC459"
BODY, BOLD = "Vera", "VeraBold"


def description_lines(source, width):
    """Balance two lines at a word boundary, keeping inline code intact."""
    plain = source.replace("`", "")
    if pdfmetrics.stringWidth(plain, BODY, 10.5) <= width:
        return [plain]
    options = []
    for i, char in enumerate(source):
        if char != " " or source[:i].count("`") % 2:
            continue
        pair = [source[:i].replace("`", ""), source[i + 1:].replace("`", "")]
        lengths = [pdfmetrics.stringWidth(line, BODY, 10.5) for line in pair]
        if max(lengths) <= width:
            options.append((not pair[0].endswith("."), max(lengths), pair))
    if not options:
        raise ValueError(f"Description needs more than two lines: {source}")
    return min(options)[2]


class Guide:
    """Draw in points from the top left, in the order the reader should hear."""

    def __init__(self, stream, meta, sections):
        """Bind ordered section IDs and titles to stable page destinations."""
        fonts = Path(reportlab.__file__).parent / "fonts"
        for name, file in [(BODY, "Vera.ttf"), (BOLD, "VeraBd.ttf")]:
            pdfmetrics.registerFont(TTFont(name, str(fonts / file)))
        self.pdf = Canvas(stream, pagesize=A4, invariant=1, initialFontName=BODY,
                          pageCompression=1, lang="en")
        self.label = f"{meta['title']}   /   {meta['edition']} {meta['version']}"
        self.purpose = meta["purpose"]
        self.pdf.setTitle(f"{self.label}   /   {self.purpose}")
        self.pdf.setAuthor("SEARATS")
        self.pdf.setCreator("Sounding guides")
        self.pdf.setSubject(f"{meta['audience']} | {meta['platform']} | "
                            f"Build {meta['revision']} | Guides {meta['guide_revision']}")
        self.sections = sections
        self.page = self.figure = 0

    def box(self, x, top, width, height, color):
        """Fill a rectangle using the page's top-down coordinates."""
        self.pdf.setFillColor(HexColor(color))
        self.pdf.rect(x, HEIGHT - top - height, width, height, fill=1, stroke=0)

    def line(self, x, y, x2, y2, color=RULE, weight=0.8):
        """Draw a divider, leader, or plot segment."""
        self.pdf.setStrokeColor(HexColor(color))
        self.pdf.setLineWidth(weight)
        self.pdf.line(x, HEIGHT - y, x2, HEIGHT - y2)

    def text(self, x, y, value, size=11, font=BODY, color=INK, *, width=None, align="left"):
        """Keep each baseline selectable and reject overflow, including long code."""
        length = pdfmetrics.stringWidth(value, font, size)
        start = x - length * {"left": 0, "right": 1, "center": 0.5}[align]
        if ("\n" in value or length > (width if width is not None else SPAN)
                or start < LEFT - 0.1 or start + length > RIGHT + 0.1 or y > HEIGHT - 25):
            raise ValueError(f"Page {self.page}, text outside its column: {value}")
        self.pdf.setFont(font, size)
        self.pdf.setFillColor(HexColor(color))
        self.pdf.drawString(start, HEIGHT - y, value)

    def paragraph(self, x, y, value, width=SPAN, size=11, leading=16, lines=3, color=INK):
        """Wrap prose within its allotted lines, never through the next block."""
        parts = simpleSplit(value, BODY, size, width)
        if len(parts) > lines:
            raise ValueError(f"Page {self.page}, paragraph needs {len(parts)} lines: {value}")
        for part in parts:
            self.text(x, y, part, size, color=color, width=width)
            y += leading

    def link(self, key, y, label=None):
        """Derive printed page references and clickable areas from the same key."""
        page = list(self.sections).index(key) + 1
        self.line(LEFT, y - 20, RIGHT, y - 20)
        self.text(LEFT, y, label or self.sections[key], 11, BOLD, TEAL, width=SPAN - 65)
        self.text(RIGHT, y, f"Page {page}", 10, BOLD, TEAL, align="right")
        self.pdf.linkRect("", key, (LEFT, HEIGHT - y - 6, RIGHT, HEIGHT - y + 17),
                          relative=0, thickness=0)

    def begin(self, key, category=None):
        """Bookmark a page and add a running header after the cover."""
        if list(self.sections)[self.page] != key:
            raise ValueError(f"Unexpected page {key}")
        self.page += 1
        self.pdf.bookmarkPage(key)
        self.pdf.addOutlineEntry(self.sections[key], key)
        if category:
            self.text(LEFT, 46, category.upper(), 10, BOLD, TEAL)
            self.text(RIGHT, 46, self.purpose.upper(), 9, BOLD, MUTED, align="right")
            self.line(LEFT, 59, RIGHT, 59, TEAL, 1.5)
            self.text(LEFT, 103, self.sections[key], 24, BOLD)

    def end(self, *, single_folio=False):
        """Use one current-page label for the guide and retain the proof's navigation sample."""
        self.line(LEFT, 786, RIGHT, 786)
        self.text(LEFT, 806, self.label, 9, BOLD, MUTED)
        if single_folio:
            if self.page > 1:
                self.text(RIGHT, 806, f"Page {self.page}", 10, BOLD, align="right")
        else:
            if self.page > 1:
                self.text(416, 806, "Contents", 9, BOLD, TEAL)
                self.pdf.linkRect("", next(iter(self.sections)), (412, HEIGHT - 811, 470, HEIGHT - 794),
                                  relative=0, thickness=0)
            self.text(RIGHT, 806, f"{self.page} / {len(self.sections)}", 9, BOLD, align="right")
        self.pdf.showPage()

    def caption(self, y, value):
        """Keep the numbered caption on the same page as its figure."""
        self.figure += 1
        self.text(LEFT, y, f"Figure {self.figure}", 10, BOLD, TEAL)
        self.paragraph(LEFT + 61, y, value, SPAN - 61, 10, 14, 2, MUTED)

    def code(self, top, commands):
        """Give each command one full-width, prompt-free line."""
        self.box(LEFT, top, SPAN, 18 + 21 * len(commands), INK)
        for index, command in enumerate(commands):
            self.text(LEFT + 14, top + 23 + index * 21, command, 12, BODY, PAPER,
                      width=SPAN - 28)

    def callout(self, number, x, y):
        """Mark the margin or the matching step without covering the image."""
        self.pdf.setFillColor(HexColor(GOLD))
        self.pdf.circle(x, HEIGHT - y, 10, fill=1, stroke=0)
        self.text(x, y + 3.5, str(number), 10, BOLD, align="center")

    def screenshot(self, image, top, markers, *, width=SPAN - 45, first_step=1):
        """Center the image and continue the current task's callout sequence."""
        if not 0 < width <= SPAN - 45:
            raise ValueError("Screenshot outside figure column")
        x = LEFT + 35 + (SPAN - 45 - width) / 2
        w, h = image.getSize()
        scale = width / w
        self.box(x - 10, top - 10, width + 20, h * scale + 20, INK)
        self.pdf.drawImage(image, x, HEIGHT - top - h * scale, width, h * scale)
        for number, row in enumerate(markers, first_step):
            y = top + row * scale
            self.line(LEFT + 10, y, x - 10, y, INK, 1.5)
            self.callout(number, LEFT + 10, y)

    def illustrated_group(self, top, caption, image, width, steps):
        """Keep a centered caption, source-row markers, and paired actions in one group."""
        if not steps or not 0 < width <= SPAN - 56:
            raise ValueError("Invalid illustration or empty instruction group")
        self.figure += 1
        label = f"Figure {self.figure}"
        gap = pdfmetrics.stringWidth(label, BOLD, 11) / 2 + 12
        mid = WIDTH / 2
        baseline = top + 9
        self.line(LEFT + 64, baseline - 3.75, mid - gap, baseline - 3.75, "#A8C6C3", 0.9)
        self.line(mid + gap, baseline - 3.75, RIGHT - 64, baseline - 3.75, "#A8C6C3", 0.9)
        self.text(mid, baseline, label, 11, BOLD, TEAL, align="center")
        for line in simpleSplit(caption, BODY, 10.5, SPAN - 128):
            baseline += 14
            self.text(mid, baseline, line, 10.5, BODY, MUTED, width=SPAN - 128, align="center")

        y = baseline + 8
        w, h = image.getSize()
        scale = width / w
        x = LEFT + 46 + (SPAN - 56 - width) / 2
        pad = 7
        self.box(LEFT, y, SPAN, h * scale + 2 * pad, INK)
        self.pdf.drawImage(image, x, HEIGHT - y - pad - h * scale, width, h * scale)
        previous = y - 12
        for number, row, _, _ in steps:
            position = y + pad + row * scale
            if not 0 < row < h or position - previous < 22 or position + 10 > y + 2 * pad + h * scale:
                raise ValueError(f"Check marker {number} on figure {self.figure}")
            self.marker(number, LEFT + 18, position)
            self.line(LEFT + 28, position, x - 4, position, "#FFCA60", 1.5)
            previous = position
        y += h * scale + 2 * pad
        for index, (number, _, lead, detail) in enumerate(steps):
            y = self.instruction(y, number, lead, detail, index > 0)
        self.line(LEFT, y, RIGHT, y, "#D1DFDE")
        return y

    def marker(self, number, x, y):
        """Use the same badge in the screenshot margin and the matching explanation."""
        self.pdf.setFillColor(HexColor("#FFCA60"))
        self.pdf.circle(x, HEIGHT - y, 10.2, stroke=0, fill=1)
        self.text(x, y + 3.75, str(number), 10.8, BOLD, INK, align="center")

    def instruction(self, top, number, lead, detail, divider):
        """Wrap the explanation after the bold action and keep a hanging indent."""
        size, pitch, pad = 10.5, 14, 7
        x = LEFT + 59
        width = RIGHT - 16 - x
        prefix = pdfmetrics.stringWidth(lead + " ", BOLD, size)
        lines = [""]
        for word in detail.split():
            candidate = (lines[-1] + " " + word).strip()
            if pdfmetrics.stringWidth(candidate, BODY, size) > width - (prefix if len(lines) == 1 else 0):
                lines.append(word)
            else:
                lines[-1] = candidate
        height = max(32, 2 * pad + pitch * len(lines))
        self.box(LEFT, top, SPAN, height, "#F0F5F5")
        if divider:
            self.line(LEFT + 27, top, RIGHT - 27, top, "#C6D8D6")
        center = top + max(15, pad + pitch / 2)
        self.marker(number, LEFT + 38, center)
        self.text(x, center + 3.5, lead, size, BOLD, width=width)
        for i, line in enumerate(lines):
            offset = 0 if i else prefix
            self.text(x + offset, center + 3.5 + pitch * i, line, size, width=width - offset)
        return top + height

    def detail(self, image, top, region):
        """Clip a pixel rectangle in the PDF, keeping the same reviewed source."""
        x, y, width, height = region
        w, h = image.getSize()
        if min(x, y) < 0 or x + width > w or y + height > h:
            raise ValueError("Detail outside screenshot")
        scale = (SPAN - 20) / width
        self.box(LEFT, top, SPAN, height * scale + 18, INK)
        self.pdf.saveState()
        crop = self.pdf.beginPath()
        crop.rect(LEFT + 10, HEIGHT - top - 9 - height * scale, SPAN - 20, height * scale)
        self.pdf.clipPath(crop, stroke=0)
        self.pdf.drawImage(image, LEFT + 10 - x * scale, HEIGHT - top - 9 - (h - y) * scale,
                           w * scale, h * scale)
        self.pdf.restoreState()

    def table(self, top, headers, rows):
        """Draw a two-column table with an unsplit, two-line allowance per row."""
        if top + 32 + 49 * len(rows) > 755:
            raise ValueError("Split this table before the footer")
        self.box(LEFT, top, SPAN, 32, INK)
        self.text(LEFT + 12, top + 21, headers[0], 11, BOLD, PAPER, width=106)
        self.text(LEFT + 130, top + 21, headers[1], 11, BOLD, PAPER, width=SPAN - 142)
        top += 32
        for i, (name, description) in enumerate(rows):
            if i % 2 == 0:
                self.box(LEFT, top, SPAN, 49, MIST)
            self.text(LEFT + 12, top + 20, name, 11, BOLD, width=106)
            for line, text in enumerate(description_lines(description, SPAN - 142)):
                self.text(LEFT + 130, top + 20 + line * 15, text, 10.5, width=SPAN - 142)
            top += 49
        self.line(LEFT, top, RIGHT, top)

    def save(self):
        """Require every scheduled page before resolving forward references."""
        if self.page != len(self.sections):
            raise ValueError("Missing pages")
        self.pdf.save()
