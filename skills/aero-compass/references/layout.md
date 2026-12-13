# Layout, type and color

Microsoft guidance, paraphrased from the 2010 guide. All dimensions below describe that desktop environment.

## Arrange for the task (pp. 588–612)

- Start with the first decision or editable value. Put the elements needed most often on the initial surface, in reading order. Give one clear focal point priority through placement and space. Reserve strong emphasis for exceptions.
- In left-to-right layouts align peers on a common left edge and text on baselines. Indent dependents, align columns of numbers on the right, and place commit buttons at the right. Keep label and field together. Avoid inserting a field mid-sentence inside another control's label, since translation and keyboard navigation both break down.
- Prefer proximity and whitespace, then separators and headings, before adding group boxes. Aim for seven or fewer obvious groups. Expose relationships programmatically when layout or shading is the only cue. Remove redundant borders and unify button widths.
- Fit fixed windows inside the work area. For lists, trees, documents and other variable content, anchor the upper-left origin, resize meaningful content, cap unwieldy widths and set a functional minimum. Remove optional controls cleanly when space runs out. Aim for up to 80 characters per document line.
- Target 1024 × 768 effective pixels for resizable layouts. Support 800 × 600 effective, or 640 × 480 for critical safe-mode UI. Allow 48 vertical relative pixels for a visible taskbar. Test the guide's physical combinations of 800 × 600 at 96 dpi, 1024 × 768 at 120 dpi and 1200 × 900 at 144 dpi. Check clipping, unreachable commands and stretched assets.

## Measure (pp. 610–619)

Baseline recommendations for Segoe UI 9 pt at 96 dpi, in relative pixels.

| Item | Recommendation |
| --- | --- |
| Dialog margin, unrelated groups, paragraphs | 11 |
| Related controls or adjacent buttons | 7 |
| Label to field | 5 |
| Hit regions | At least 16 × 16 for general input. Touch requires separate sizing. Let adjacent targets touch or leave at least 5 between. |
| Standard command button | 75 × 23, widen for content |
| Text field, combo or drop-down | 23 high, add 16 per extra text line |
| Check box or radio row | 17 high |
| Command link | 41 high for one line, 58 for two |
| List box or tree | Whole rows, at least 3 or 5 respectively |

Measure expected input and the longest choice. Budget about 30% more width for localized English strings, potentially up to 200% extra for short labels. Numbers generally need no translation allowance.

A horizontal dialog unit is a quarter of average glyph width, a vertical one an eighth of font height. Use the actual dialog font. Relative pixels scale with dpi from a 96 dpi baseline. The printed DLU and pixel recommendations on pp. 612–614 do not always agree with the conversion factors on p. 618.

**Project recommendation.** Pick the target toolkit's native unit system. For example, treat the table's 50 × 14 DLU button and 75 × 23 relative pixel button as separately published baselines. Avoid converting one into a promise of the other. Measure the rendered result with the target font and locale.

## Typography (pp. 620–624)

Microsoft recommends respecting the user's system font, size and colors. The period default for ordinary UI is Segoe UI 9 pt. Main instructions can use 12 pt. Use bold sparingly to support scanning, keep editable values recognizable as fields, and aim for lines of about 65 characters or fewer in UI copy.

## Color (pp. 625–634)

Microsoft recommends starting in monochrome. Pair a state with text or a distinct silhouette before adding color. Use theme or system foregrounds with their corresponding backgrounds by role. Avoid mixing a hardcoded background with a variable foreground. Repaint custom controls after theme changes.

- Preserve familiar associations such as red for a recoverable blockage, yellow for paused or impeded progress, green for ongoing work and blue for links. For an unrecoverable failure, leave the bar green and display an error message ([Progress bars](controls.md), p. 138). Refer to a control by name in instructions.
- Give chart series distinct hues and labels, check contrast, and allow changes to assignments. Preserve data colors through system palette changes.
- Test default and alternate themes, Classic, both black and white high contrast, grayscale and simulated color deficiencies. Inspect immediately after changing modes.
