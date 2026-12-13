# Windows and task flow (pp. 472–587)

Microsoft guidance paraphrased from the 2010 guide. Page numbers refer to the PDF.

## Select a surface (pp. 472, 488–494, 519–529, 540–547, 558–560)

| What the user needs | Choose | Reconsider when |
|---|---|---|
| Act on the current selection repeatedly | Direct manipulation, toolbar or inline controls | Rare options can stay behind disclosure |
| Continue interacting with a document while issuing a command | Modeless tool such as Find, docked if frequently used | A result must be supplied before the owner can proceed |
| Resolve a prerequisite or make one consequential choice | Modal dialog owned by the initiating window | A menu handles a short, simple choice |
| Supply parameters for a single action | Choice dialog with a named action | Separate dependent decisions require guidance |
| Work through interdependent steps | Wizard | Users need random access to independent options |
| Inspect or change attributes | Property sheet, inspector or options dialog | A task-specific verb better describes the commitment |
| Track work lasting longer than five seconds | Consider a progress dialog if a separate surface is justified | Routine status fits in the working window |

Avoid chains of questions, repeated modal prompts for frequent work and dialogs whose sole function is to acknowledge routine success.

## Size, placement and activation (pp. 473–480)

- Size for effective resolution and the available work area. Use the [layout test matrix](layout.md) for the period's taskbar allowance, safe-mode minimum and resolution/dpi combinations (p. 474).
- Give extra space to content that benefits, such as a file list. Set a functional minimum or simplify the presentation before important controls disappear. Match frame commands to actual resizing, taskbar and minimization behavior.
- Respect remembered positions that still work. For a new owned window, start over the owner, with roughly 45% of spare vertical space above it. Keep the whole window on the target monitor, shrinking it if resizable. Anchor transient surfaces near their launch point where appropriate.
- Keep owned windows discoverable over their owner. Leave unrelated instances in their chosen stacking order. Restore associated secondary windows with their primary window. Avoid system-wide topmost behavior for ordinary dialogs.
- Only when immediate intervention is necessary to continue work, flash the affected window's taskbar button three times and leave it highlighted. Let the user activate it. For a secondary window without its own button use the primary window's button. Leave routine status changes quiet (pp. 479, 768).

## Frames and immersion (pp. 481–487)

Prefer the standard frame and familiar caption controls. Reserve custom framing for a compelling immersive experience. Offer full screen for content that benefits from it. Expose a visible toggle and F11 in both directions. Esc can exit when otherwise unused. Keep extra glass small, contiguous with the frame and free of text. Check readability against varied backgrounds.

## Dialog contract (pp. 488–518)

1. **Orient.** Identify the task or program in the title. Give one short main instruction in sentence case. End a question with a question mark and omit the period on a statement. Put only necessary context immediately below it. Use a body icon when it helps identify the object or conveys the message type (pp. 500–502, 515–518).
2. **Collect.** Prefer safe useful defaults. Keep essential consequences visible. Reserve footnotes for secondary information. Label controls before adding explanations or targeted Help. Mark the minority of fields consistently, e.g. explain leading asterisks for required fields or append “(optional)” to optional ones. If all are required, say so once when needed (pp. 509–516).
3. **Navigate.** Start focus where the task begins and order Tab stops by use. Give interactive controls unique access keys where possible, including selectable read-only text. Reserve Enter for the default and Esc for dismissal. Omit mnemonics on OK, Cancel and Close. Use Tab for links, Ctrl+Tab and Ctrl+Shift+Tab for pages and F1 for general Help (pp. 495–496).
4. **Recover.** Constrain invalid choices early. Bring the first erroneous field into view and focus it. Distinguish field feedback from a contextual failure discovered on submission (pp. 513–514).
5. **Commit.** Separate local commands from the right-aligned closing row. In left-to-right layouts order the applicable actions as affirmative, negative, Cancel, Apply, Help. Prefer specific answers. Use Yes/No only for an unambiguous binary question. For one question with long alternatives, use command links ordered by likely use, with an all-inclusive action first where applicable (pp. 502–509).

| Action | Observable result (pp. 503–508) |
|---|---|
| OK | Accept settings and dismiss a modal dialog. Avoid for questions, errors, warnings and modeless tools. |
| Cancel | Abandon pending work, including uncommitted nested choices. A negative answer may have a different effect. |
| Close | Dismiss while preserving effects. Use for modeless tools and completed work. Provide an explicit exit in the body. |
| Esc or title-bar X | Follow the applicable Cancel or Close path. Never silently commit pending settings. |
| Find next or another modeless action | Operate on the target and keep the tool available. |

For progress (pp. 496–499), gather prerequisites up front. Offer Cancel while rollback is possible and switch to Stop when partial results will remain. Limit unavailable cancellation to genuinely noninterruptible periods. Consider Pause for prolonged disruptive work. Continue past recoverable problems and collect them for resolution together when practical. Close the progress dialog automatically on clearly apparent success. Avoid a duplicate completion notification.

## Common dialogs (pp. 530–539)

Use the system Open, Save As, folder picker, Find/Replace, Print, Page Setup, Font and Color dialogs. Extend them where necessary. Keep fast paths such as dropping a file, saving a named document in place or repeating Find with F3.

- For an unnamed file, Save opens the save picker. Suggest a unique name from content, then a user naming pattern, then a type-based sequence. Reuse an existing file's name and location. Preserve its creation date on replacement.
- Order up to five file types by likely use and six or more alphabetically. Include recognized extension variants with the common one first so a valid alternate suffix does not gain a second extension.

## Wizards (pp. 540–557)

- Start with a useful choice. Skip ceremonial welcome and congratulations pages. Use two or more meaningful pages, keeping the frame stable unless content varies enough to justify resizing. Fit each page without page-level scrolling. Let a large list scroll internally and grow with the window (pp. 550–552).
- Preserve answers across navigation. Next must be reversible with Back. If the next action commits, name it explicitly, such as **Import**. Prefer one commitment. Finish can apply a group of settings. Keep the action enabled for explainable validation unless the reason for disabling it is obvious.
- Allow cancellation without routine reconfirmation. Consider confirmation for significant lost effort or consequences that are hard to fix. Explain what survives a stop.
- Use one overall progress range across phases. For long operations, place a concise current activity above it. Give results when they convey an outcome, recovery or a useful next action. Link detailed assistance to the relevant page.

## Property windows (pp. 558–587)

- Separate object properties from application options. Use an inspector for repeated selection changes. For multiple objects show shared meaningful properties, mark differing values as mixed and apply explicit edits across the selection. Show inherited effective settings read-only when they cannot be edited here (pp. 583–587).
- Group by user goal. Put General first and Advanced last where present. Keep dependencies together, avoid scrolling pages and avoid disabling entire tabs. Consider vertical navigation for eight or more categories. Keep page-local actions on the page. Put global actions below the pages (pp. 560–569, 575–582).
- On an owner sheet, OK applies pending changes and exits. A child sheet's OK stages its changes for the owner. Offer Apply only on an owner property sheet with effects worth evaluating while open. Disable it until something changes. Omit Apply from child sheets and options dialogs. Prefer a preview where useful (pp. 569–573).
- Cancel discards changes since opening or the last Apply. When pending effects cannot be abandoned, label the exit Close. Avoid routine discard confirmations (pp. 569–570).

**Project example.** On a wallpaper property sheet, apply a blue background, select green, then press Esc. Blue remains. Repeat with a child color picker and accept green there without applying it on the owner. Cancel on the owner must still leave blue.
