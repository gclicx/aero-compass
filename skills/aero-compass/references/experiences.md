# Experiences across the product lifecycle

Microsoft guidance, paraphrased from the 2010 guide.

## Branding (pp. 701–707)

Build recognition through consistent graphics, voice and interaction quality. Reserve overt identity for selected moments, such as the main window or first encounter. Place small static logos away from work. Preserve familiar controls and keep the desktop and Start menu free of promotions. Avoid animated splash screens. If a launch sound genuinely helps, synchronize it with a user-initiated launch.

## Setup (pp. 708–725)

1. Identify who installs and who uses the software. Separate a consumer installing for themselves from factory, administrator, managed and update scenarios.
2. Collect decisions before download and installation. Detect the machine state and check prerequisites and privilege needs early. Offer a way to resolve missing prerequisites. Minimize elevation and restarts. Eliminate purely ceremonial welcome and recap screens.
3. Choose safe, private defaults. Include necessary machine-wide decisions, leave optional extras unchecked and explain any required registration. Make license terms printable and avoid forced scrolling. Validate entries early. Use **Install** on the last decision page.
4. Let the unattended phase proceed through downloading and installation. Show overall progress and avoid technical file-by-file clutter. Honor cancellation without another confirmation. Support resumption when much time or input is at stake.
5. Give a practical remedy for a blocking failure. Turn recoverable issues into follow-up tasks. For a single application installed by its intended user, consider opening it directly. Suppress automatic launch for managed deployments, IT installs and automatic updates. Use completion pages for substantive next steps or a suite.

## First use (pp. 726–732)

| Decision | When to present it |
| --- | --- |
| Required by all users or needs elevation | Setup |
| Essential personal choice with no suitable default | First run |
| Specific to an occasional feature | When that feature is first used |
| Optional customization | Discoverable settings outside the critical path |

Make personalization prominent when it is central to the experience. Explain requests for personal information. Start with simple goals, defer advanced settings, and avoid stacking unrelated first-run dialogs. Label genuinely recommended or advanced choices where that helps selection.

## Printing (pp. 733–748)

- Scale support to the task. A publishing tool needs accurate pagination, extensive options and fast preview. A utility may need only basic output. Check whether paper adds value before adding print UI.
- Offer **Print…** through the File menu for settings. With a menu bar, a toolbar's immediate print action sends one copy to the default printer. Name the printer in its tooltip. Without a menu bar, use a split button offering immediate printing on the main face and settings, preview and page setup under the arrow. Put ribbon printing in the application menu.
- Extend the standard dialog only for missing options. Respect printer capabilities, preserve document-specific settings with advanced documents and otherwise prefer per-user settings. Offer relevant page range, copies, collation and double-sided choices.
- Reflow text to printable width. Remove navigation, ads and ink-heavy backgrounds. Preserve link meaning and readability on monochrome printers. Scale, rotate or tile large objects when the application controls formatting. Avoid empty pages and allow useful headers and footers.
- Preview should support inspecting breaks and margins, browsing all pages and printing directly. Aim to render a preview page within a second. Identify user-correctable issues before spooling and finish spooling before exit.
