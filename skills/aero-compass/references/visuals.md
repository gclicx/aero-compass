# Icons, motion, graphics and sound

Microsoft guidance, paraphrased from the 2010 guide.

## Design an icon family (pp. 635–649)

Make the object's silhouette distinctive. Use realistic materials with restrained saturation and consistent light from above, forward and left. Simplify detail and perspective as sizes shrink. Compare optical weight beside actual peers in the toolbar, tree and shell. Favor content thumbnails when small previews differentiate files.

- For applications and Control Panel, supply ICO representations at 16, 32, 48 and 256 px square. The Classic set uses 16, 24, 32, 48 and 64. Use 32-bit alpha and legacy palette variants for smaller images. Compress only the 256 image, supplied in 32-bit.
- Use flat front views for toolbar glyphs at 16, 24 and 32. Inspect the smallest drawing independently. Prepare 32 and 48 for dialogs and wizards.
- Place one annotation at bottom right. Reserve bottom left for shell overlays. Aim for a quarter of the area, except a 10 × 10 mark on a 16 × 16 icon.

## Select a standard icon (pp. 650–658)

Read the main instruction first. Match the event described and the decision the reader faces.

| Situation | Treatment |
| --- | --- |
| A problem already occurred | Use an error icon for in-place errors, including independent field errors at submission. Omit it for balloons, banners and ordinary user input dialogs. Reserve standard dialog and notification error icons for critical failures (p. 655). In a task dialog place the error icon in the content only. See [Messages](messages.md) for channel-specific exceptions. |
| An action risks significant harm | For a consequential question or warning, use a warning icon. In task dialogs choose either content or a footnote describing risky consequences. Never repeat the warning icon in both. |
| Routine question | Usually omit the icon. Reserve question marks for Help. |
| Useful fact | Use an information icon to draw attention to an informational banner. Omit it in dialogs, ordinary inline text, notifications and balloons. |

Use 32 px for dialog content and error pages. Use 16 px for footnotes, ordinary inline icons, notifications, balloons and banners.

## Motion (pp. 659–683)

- Identify what the transition communicates, such as a destination, manipulation, preview or state change. Use a consistent effect for related actions. Start or end a relationship animation at the selected object. Match direction to spatial and reading conventions.
- Target a start within 50 ms. Most effects last 100–300 ms. Keep blocking waits within 200 ms, allow interruption or overlap unavoidable work. For hover use a brief fade under 50 ms. Use natural acceleration and deceleration for travel.
- Avoid looping attention cues when ignored. Keep reading text still. Offer a skip command for animated introductions beyond three seconds. Stop idle or display-off motion and release high-resolution timers.
- Ensure users can determine the final state with animations disabled, obscured or missed. Respect animation preferences and drop effects when performance suffers.

## Graphic elements (pp. 684–691)

Remove decoration that contributes no information. Use proximity first and labeled separators where relationships need words. Avoid decorative arrows or frames that look actionable. Pair banners with a 16 px icon, test text contrast at every point on a gradient and keep localized strings outside bitmaps. Inspect scaling for blur, overlap and clipping.

## Sound (pp. 692–700)

Use a cue only where attention or feedback merits interruption. Give the same information visibly. Prefer a meaningful system event and respect the user's sound scheme, mute and mixer settings. Register custom events so users can change them. Favor unobtrusive, nonverbal, nonrepeating cues under one second, mostly 600 Hz–2 kHz. Distinguish application feedback from media playback, which can warrant its own volume controls.
