# Input and accessibility

Microsoft guidance, paraphrased from the 2010 guide, PDF pp. 398–471. Sizes below describe the historical baseline. Obtain actual dimensions from system metrics. The worked example is original.

## Keyboard and focus (pp. 399–413)

Distinguish focus (where keyboard input goes), selection (what the command affects) and default action (what Enter normally invokes). Check these independently.

- Start focus on the most likely first interaction. Keep focus visible and move it before disabling its control. Show a caret only in a focused text input. An unexpected window with serious consequences may need no default, no access keys and focus away from commit buttons.
- Give each interactive control a Tab stop, including read-only fields that allow copying. A radio group gets one stop. Arrow keys move within the group in reading order and wrap. Tab and Shift+Tab traverse the whole dialog in both directions. Avoid triggering validation or changing untouched values merely by moving focus.
- Order commit buttons as affirmative, negative, Cancel and Apply where present. Default to the safest choice if data or access is at risk. Otherwise prefer the likely action. Keep the default distinct from the first button when necessary.
- **Access keys** are visible mnemonics. Assign standard letters when possible (pp. 408–409). Reserve keys for commit actions and wizard or property controls before distributing the rest. Pick early, distinctive letters with visible underlines. Check uniqueness per menu level or dialog, including after translation.
- Every menu item gets an access key. Number dynamic entries. In dialogs omit mnemonics for literal OK, Cancel and Close, generic Help, links, tab labels, unlabeled controls and static text unrelated to interactive fields. Give specifically named alternatives their own keys. If letters run short, use one mnemonic for a group instead of one per member.
- **Shortcuts** accelerate common actions. Preserve system and familiar application assignments. Avoid Windows-logo combinations, Alt plus letters reserved for access keys, Ctrl+Alt collisions with AltGr and distinctions between left and right modifier keys. Offer another visible path. Never make a shortcut the sole route.

## Shortcut checks (pp. 414–420)

| Context | Expected behavior |
| --- | --- |
| List view | Home/End select boundaries. Ctrl+Home/End moves focus without selection. Ctrl+arrows and Space support discontinuous selection. Typing finds a label prefix. |
| Tree | Left collapses or moves toward the parent. Right expands. Ctrl+Up/Down scrolls while preserving selection. |
| Search box | Ctrl+E targets search. Distinguish this from Ctrl+F for Find. |
| Drop-down or combo box | F4 or Alt+Down/Up toggles the list. |
| Tabs | Ctrl+Tab and Ctrl+Shift+Tab cycle forward and back. |
| Context menu | Support the Application key and Shift+F10. |

For a new binding check the source tables for Windows controls, shell commands, accessibility features, input languages and browser shortcuts before assigning it.

## Mouse and pointers (pp. 421–433)

- Make the entire apparent target clickable and communicate its affordance before activation. Reserve the hand pointer for links. Use at least 16 × 16 pixels for mouse targets and five pixels for splitters.
- Single-click selects or activates. Right-click targets the object and opens its context menu. Double-click performs the object's default action. Keep Shift for ranges and Ctrl for independent selection. For controls often double-clicked by mistake, avoid duplicate activation.
- Normally commit on release, so moving away cancels. Allow small spatial errors, use system double-click timing and capture the mouse during manipulation. Escape should abandon a drag, resize or split. Avoid multi-button chords and hover-only paths.
- Route wheel input to the most specific applicable surface beneath the pointer without moving focus. Respect system scroll increments. Use Ctrl+wheel for zoom where available.
- For waits beyond a second use the busy pointer when blocked or the working-in-background pointer when still responsive and no other feedback is available. Avoid combining activity pointers with progress bars or progress animations.

## Touch (pp. 434–450)

Prefer constrained choices, appropriate defaults, completion suggestions and the touch keyboard. For important multiple-selection tasks offer check boxes so selecting several items does not require modifiers.

- Aim for at least 23 × 23 pixels (13 × 13 dialog units) for touch targets. For important or frequent command buttons use at least 40 × 40 pixels (23 × 22 dialog units) when practical. Enlarge the active region of a small icon. A smaller redundant affordance can share functionality with a larger label.
- Place controls near their use. Let adjacent targets touch or preferably leave at least five pixels (three dialog units) of separation. Consider more vertical room for touch. Show feedback outside the area covered by a finger.
- Preserve standard gesture meanings. Keep the underlying contact point under the finger during responsive pan and zoom. Allow zoom for text editing. Offer undo and tolerate near misses. Describe touch actions as taps.

## Pen (pp. 451–460)

Use familiar controls, short travel and enough space to distinguish neighboring targets. Allow handwriting immediately in ink-oriented applications. In ordinary text boxes support selection. Preserve standard flick meanings and provide zoom for editing.

Place contextual windows near the source without obscuring it. Where possible open to the left for a right-handed pen user and vice versa. Show hover and pen-down feedback. When practical defer execution until movement or lift so the user can correct the target before committing.

## Accessibility (pp. 461–471)

- Prefer common controls. Expose all interface elements and text programmatically, with meaningful names, descriptions and events for changes including focus. Label windows and frames. Keep external field labels identifiable. Avoid drawing text or boxes with graphics or character art.
- Honor system fonts, colors, sizes, timing and accessibility settings. Keep assistive tools such as an on-screen keyboard usable above the application. Provide text alternatives to graphics and redundant cues for color and sound.
- Make Help and all essential actions keyboard accessible. Retain accessible menu routes when simplifying a menu-based program. Offer alternatives to dragging and double-clicking. Derive timeouts from system timing.
- Reduce reading and typing burdens through clear language, disclosure and completion. Limit distracting motion. The guide excludes flashing or blinking in the 2–55 Hz range.

## Project example

Review a sortable attachment list where removal appears only on hover. Provide a persistent Remove action for the selection. Tab into the list, select by keyboard, reach Remove and activate it. Verify the resulting focus and selection with assistive technology. Repeat by touch without relying on hover.
