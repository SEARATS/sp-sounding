# Sounding documentation design

Use this standard across Sounding. It applies when writing or revising the README, guides, design notes, verification records, release notes, and exports. Preserve historical evidence and the separate [layout proof](guides/pdf-editions.md#regenerate-the-layout-proof).

## Organize around the reader’s task

- Name the question or action in the heading. State any prerequisite once. Start with the first action the reader needs to take.
- Give each step a brief **bold action** followed by the visible result or check. Use the labels the reader sees. Keep recovery instructions beside the failure they address.
- Give explanations, cautions, and limitations their own text block. In PDF, use a teal side rule and a short heading where useful. In Markdown, use a heading or block quote. Keep these separate from the numbered instructions.
- Put comparable values in columns, label units, align numbers to the right, and identify missing measurements. Keep code and commands selectable, with their expected output nearby.

## Keep figures and instructions together

Use this reading order for a screenshot, diagram, graph, or annotated detail.

1. **Label and caption.** Center the bold figure number on its own line above the image, with short rules on either side. Center the caption independently below the label. Inset both sides equally so wrapped lines stay inside the instruction margins. Describe the detail to look for.
2. **Image.** Use a readable view or enlarged detail. Place high-contrast yellow circles in the margin with short leaders to the relevant rows. Keep values and controls visible. Include a text equivalent of the key observation.
3. **Instructions.** Attach a lightly shaded area directly below the image. Repeat each circle once beside its matching bold action. Align wrapped lines with the action text, use fine dividers between steps, and leave a larger gap before the next figure.
4. **Sequence.** Count figures throughout the document. Count steps throughout a demonstrated task, even across figures and page breaks. Restart steps only for a new task. For example, if the first figure shows step 1, its instruction is 1. The next figure in the task can show steps 2 and 3 with instructions 2 and 3.

Use one spacing and type scale for the entire document. Never tighten a single page to make content fit. If a smaller type size is needed, reduce it by one point across the document and review every page again. Move an intact group to the next page if necessary. Split an oversized group into meaningful details, each with its own caption and paired instructions. Keep the image legible. Never separate an explanation from the figure it belongs to.

## Use the format well

**PDF.** Use the [shared layout](guides/pdf/layout.py) and its `illustrated_group` method for walkthroughs. Use dark text on white, teal headings, yellow markers with dark numerals, and pale instruction backgrounds. On A4, inset the centered caption by 64 points on each side of the text area. Use 11-point labels, 10.5-point captions, and 10.5-point instructions on a 14-point baseline. Keep comparable examples at a consistent scale. Count the cover as page 1, use one current-page footer starting with Page 2, and offer linked contents and bookmarks.

**Markdown and web.** Use a centered figure block with the label and caption on separate lines wherever supported. Keep captions short and use descriptive alternative text. Put the matching numbered actions directly underneath. Use explicit numbers and bold actions, including when a renderer strips styling or restarts lists. A left border or block quote can group actions when shading is unavailable. Leave whitespace or a rule between groups. Keep source order meaningful in plain text and on narrow screens.

## Review before handoff

Check each rendered document at reading size. Cover the next image and confirm every step above it still makes sense. Check that every target has one matching explanation, all captions are visibly inset, and the reading order survives grayscale or loss of styling. Check page breaks, links, tables, and copied commands. For illustrated guides, follow the [full page and evidence checks](guides/pdf-editions.md#generate-and-inspect).
