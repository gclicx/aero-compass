# Controls

Microsoft UX Guide (2010), pp. 33–220, paraphrased by decision. The visual overview is on pp. 33–37. Search the headings for the relevant control. For dimensions, use [layout](layout.md) to interpret dialog units (DLUs). Check the [keyboard and accessibility rules](interaction.md) alongside each pattern.

| Decision | Search here |
|---|---|
| Change a setting | Check boxes, Radio buttons, Drop-down lists, Sliders, spin controls |
| Issue a command | Command buttons, Buttons versus links, Command links |
| Choose data | List boxes, List views, Tree views, Search boxes |
| Enter or explain data | Text boxes, Balloons, Tooltips and infotips |
| Organize content | Group boxes, Tabs, Progressive disclosure |
| Show status | Status bars, Progress bars |
| Size a control | Selected diagram measurements |

## Choosing and changing settings

**Shared rules (pp. 45–53, 81–90, 106–116, 153–158).** Prefer the safe, secure and private default, then the common convenient choice. Keep labels short, parallel and positive in sentence case. Move repeated words into a group label. A selection normally changes a value. Avoid launching commands or windows on selection. Show dependencies through grouping and enabled states. Preserve existing mixed values until the user deliberately changes them.

### Check boxes (pp. 45–53)

- Use one for an unambiguous on/off state or several independent options where zero or more can apply. Use radios if the opposite of the checked label needs its own explanation. Use a check box list for changing sets of data.
- Reserve mixed for a collection with differing states. Let users restore the original mix. When a parent implies selections, check the affected children visibly. Keep disabled states truthful.
- Stack choices vertically. Put dependent fields directly after the parent in tab order and beside it or indented below the text. A shared label ends in a colon. Keep shared-label editable fields available and select the parent on typing or pasting. Disable nested check boxes or radios until their parent is selected.
- Offer suppression of a recurring dialog only after considering whether to eliminate it entirely or always show it.

### Radio buttons (pp. 153–158)

Use for two to seven mutually exclusive program choices that deserve comparison. For eight or more, consider a drop-down or single-selection list. Stack vertically and give each label a unique access key. Put the default first when logical. Follow the dependency rules above.

Normally preselect one. Leave the group empty for required deliberate consent with no acceptable default, unset state, unbiased data collection or a mixed property. Require a response for mandatory consent. A mixed property already has valid values and can remain untouched.

### Drop-down lists and combo boxes (pp. 81–90)

Use a closed list to select one value from a fixed set when space matters and alternatives need little emphasis. Use an editable combo when likely values help but users may type their own. Use a visible list when comparing choices is central. Put commands in a menu or split button. A selector controlling a neighboring view should usually refresh it immediately, unless rendering is expensive.

Sort names alphabetically, numbers numerically and dates chronologically. Prefer alphabetic order for long text lists (12+). Put meta-options such as **(None)** first instead of leaving blank rows. Use previews only when they show the outcome. Limit editable input to the valid range. Size for the longest valid choice and translated text. A drop-down can show up to 30 items, a permanently visible editable list 3–12.

### Sliders (pp. 164–167) and spin controls (pp. 168–171)

- Choose a slider for relative adjustment over an ordered range. Use natural orientation and local reading direction. Size it for reachable stops, preview changes promptly and label endpoints unless self-evident. Use ticks for approximate position and a value label for exact values or units. Avoid duplicating the setting with a numeric input.
- For precise numeric entry allow typing and pasting. Add an attached spin control for small increments, especially with a mouse. Disable both together. Use a meaningful step, keep generated values valid and wrap endpoints unless the result would clearly be wrong. Change the focused segment of multipart values. Expose special values in words. Label the field.

## Triggering actions and navigating

### Command buttons (pp. 54–63)

Use a button for an immediate primary action or to gather input. Use a specific verb and add the object if ambiguous. Answer the main question directly. Use an ellipsis for text commands needing more input to execute, including **Browse...**. Merely showing **Properties**, **Help** or **Options** completes that command. Elevation alone calls for a shield. Give graphic buttons an accessible name, including **Browse** for the short **...** form.

Choose a safe dialog default. Avoid a destructive default unless easily undone. Enter should follow the focused button, reverting to the assigned default when focus moves to an ordinary field. Use a menu button for related commands and a split button when one is the likely action. Show the default in bold in its menu. Update the button label if the default follows the last choice.

### Buttons versus links (pp. 64–65) and links (pp. 96–105)

Prefer buttons for central commands, input and modal interaction. Use descriptive links for navigation to specific content, independent windows, definitions and Help. Provide a way back without commitment. A secondary task link should be harmless, reversible or lead to a separate decision.

Make essential links visible before hover. Use system link colors, underline when context is ambiguous, and reserve visited treatment for navigation in this session. Avoid graphic-only links and generic **Click here**. Give adjacent icon and text the same target. Expose external URLs in infotips. In menu links, remove inapplicable selection-dependent items and disable temporarily unavailable fixed items.

### Command links (pp. 66–80)

Prefer ordinary commit buttons for short, clear responses. Use at least two command links for mutually exclusive answers to the main instruction that need room to explain. In a dialog, choosing one closes it. In a wizard, choosing one advances without final commitment. Avoid these for property pages, optional settings or pure navigation.

Use a leading arrow, a shield for immediate elevation or meaningful consistent custom icons. Keep labels parallel on one line. Add at most three lines of explanation only for distinct implications. Remove unavailable choices. Keep an explicit **Cancel** for reversible exits. If moving cancellation to a button leaves only one option, the guide also allows a cancellation link alongside that button (p. 76). If context removes all but one real response, skip the choice page or request confirmation when consent matters.

## Collections and finding items

### List boxes (pp. 106–116)

Use for visible simple items. For frequent multiple selection, make it obvious with check boxes and a plural label. Use standard extended selection when multiple selection is secondary. A builder with Add and Remove helps manage an ordered subset. Offer bulk selection and clearing when useful. Show a meaningful total such as required space. Make double-click behavior available another way.

Fit the longest item without horizontal scrolling and display whole rows, generally 3–20 and at least five for long lists. Allow resizing where helpful. Budget extra width for translation, typically 30% and potentially 200% for short text.

### List views (pp. 117–129)

Use for objects with icons, additional properties, grouping, rearrangeable columns or multiple views. Give empty collections useful getting-started instructions. Choose a useful default view and persist user changes per list. Keep selection visible after focus moves. Provide keyboard access to headers.

In Details view, show identity and distinguishing data first and long variable content last. Left-align text, IDs and dates. Right-align quantities, currency and time. Select full rows. Sort ascending on first header activation and descending on the next, retaining the previous column as secondary key. Offer sorting only when meaningful. Size columns for normal data and let resizing reveal more. Consider tiles for frequent truncation.

### Tree views (pp. 208–220)

Use for genuine deep hierarchies. Consider grouped lists or expandable headings for shallow categories. Add search or an index if users cannot predict a path. Keep selection visible and offer relevant context commands. For contents navigation consider single expansion. Preserve expansion where useful and load deeper levels on demand if costly. Give empty trees an entry point.

Use check boxes for common multiple selection and a mixed parent for partial selection. Fit typical expanded paths and permit resizing. Keep a second way to perform double-click actions.

### Search boxes (pp. 159–163)

Place Search at upper right in application windows, top center when it is the main entry. Use a concise scope prompt, the standard magnifier and a button for explicit submission. Support Ctrl+E, select prior text on focus and provide clearing. Blank input restores the original page. Keep consecutive results as one Back entry.

The guide specifies prefix matching, OR for multiple terms, and relevant results within two seconds for Instant search or five for regular search. Continue filling results responsively. Instant results must be a subset of regular results when both exist. For slower work, design an explicit search with visible progress.

## Entering data and explaining problems

### Text boxes (pp. 185–194)

Prefer specialized controls for constrained values. Accept flexible formats and pasted data, including international formats. Size for likely input and whole lines. Keep labels and units outside translatable sentence fragments. A disappearing prompt can identify a compact field when the text won't be needed during entry. Distinguish it visually from actual input.

Right-align money and vertically stacked numbers meant for comparison. Expose special states explicitly. Use the standard password control for passwords and PINs. Let users select and copy single-line read-only output by keeping it enabled and borderless. Include a tab stop when copying or scrolling is likely.

### Balloons (pp. 38–44, 190)

For a noncritical issue tied to one field, show one balloon near the owner without stealing focus. Reject invalid characters and explain immediately. Signal length overflow on the attempt. Check a changed value or format on focus loss. Tabbing through untouched fields should produce no errors (p. 407). Check conflicting fields together on submission using an [error message](messages.md). Preserve correctable input. Clear invalid masked secrets when users cannot readily correct them.

Use no icon for an input problem and a small warning icon for an unexpected state such as Caps Lock in masked entry. Avoid revealing secret details. Repeat on recurrence. Clicking dismisses without side effects. Keep the English title within 48 characters and the body within 200 to allow translation. State the problem and remedy without repetition.

### Tooltips and infotips (pp. 195–207)

A tooltip names an unlabeled object in a short fragment. An infotip adds useful context in sentences. Put essential instructions directly on the surface. Keep tips static and noninteractive, with live status for notification area icons as an exception. Ensure keyboard alternatives for actions that depend on inaccessible tips.

Avoid covering the target or likely next item. A full-name tip can overlay a truncated list or tree item. Use system delays, normally five seconds for tooltip removal and maximum display time for infotips. For Start and Control Panel, describe distinctive tasks in user vocabulary and omit marketing.

## Structuring a surface

### Group boxes (pp. 91–95)

Try spacing, alignment or labeled separators first. Frame genuinely related controls when the relationship would otherwise be unclear. Keep the caption short and parallel with peers. Avoid nested boxes, controls in captions and disabling the entire frame.

### Tabs (pp. 176–184)

Use tabs to switch related pages whose settings are independent. Changing tabs alone should never select a setting. Use horizontal tabs when seven or fewer fit one localized row. Prefer vertical tabs for larger property sheets or overflow. Avoid nested tabs, scrolling horizontal strips and mixed orientations. Use distinctive short nouns. Place page-only controls inside and shared actions outside.

For property pages, remove irrelevant tabs users would not expect. If expected, leave the page reachable and explain unavailable settings. For document tabs use document names and remove inapplicable tabs. Avoid scrolling on pages whose purpose is simply to divide a large surface. Where a resizable pane requires scrolling, contain scrolling within the page.

### Progressive disclosure (pp. 142–152)

Keep essentials visible. Use a rotating triangle for item details, a single chevron for in-place disclosure and a double chevron for overflow menus. Keep the inverse action obvious, ideally in the same position. Use **More / Fewer** when some content remains, **Show / Hide** when all toggles. Describe unlabeled glyphs with tips. Respect pattern-specific keyboard behavior and avoid Enter for disclosure. Remember state per user and window unless a fresh default is preferable.

## Reporting work

### Status bars (pp. 172–175)

Show useful, easily ignored window-specific information in concise fragments. Keep critical issues visible elsewhere. Avoid using the bar to explain menu items. Consider a visibility toggle when only some users need the information.

### Progress bars (pp. 130–141)

1. Provide feedback from about two seconds. For up to about five seconds favor an activity indicator. If usually brief work runs long, switch from busy pointer to bar after five seconds. For background work over two minutes where only completion matters, consider a notification.
2. Prefer determinate progress for bounded work. Use indeterminate only while overall extent is unknown, without percentages, time estimates or a second animation. Switch as soon as measurable. Weight all stages into one monotonic scale. Stop advancing on stalls. Reserve 100% for completion.
3. Keep productive work available with modeless feedback in the address or status bar. For lengthy modal work, provide **Cancel** when rollback is complete and **Stop** when partial results remain. Avoid taking focus for updates.
4. Describe the ongoing operation. Show remaining time only once credible, refresh at least every five seconds and avoid false precision. Pair status with an explanation. Yellow means paused or impeded, red a recoverable blockage. For terminal failure use an error message. Use a meter for capacity.

## Selected diagram measurements

| Control | Guide measurement in DLUs | Page |
|---|---|---|
| Check box or radio | 10 high, 4 between rows, 3 below group label | 51, 156 |
| Command button | 50 × 14 baseline, 4 between buttons, measured to control bounds | 60 |
| Drop-down and single-line text | 14 high, 3 below label | 88, 191 |
| Progress bar | 107–237 wide, 9 high where supported | 139 |

## Project example

An export dialog lists 60 albums with dates and sizes. Use a Details list view with check boxes, a selected-size total and sortable columns. Use **Export...** if the destination must still be chosen. During transfer, show one bar across all albums. If completed files remain, use **Stop** and make that consequence clear.
