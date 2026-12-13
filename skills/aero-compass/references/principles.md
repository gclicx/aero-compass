# Design principles

Microsoft UX Guide (2010), pp. 1–32, paraphrased. The opening pages establish a Windows 7 and Vista desktop baseline. The detailed articles qualify the overview.

## Audience and lifecycle (pp. 3–8)

- Identify the target users and the task they should recognize immediately. Use one familiar concept consistently across the entry point, work area and result. Keep a second term or workflow only when the distinction matters to those users.
- Give the core task visual priority. If people miss it, examine competing commands, wording and placement before adding a tour, notification, desktop icon or first-run prompt. Fix small recurring annoyances even when each costs only a moment.
- Deliver value before asking for configuration. Use reasonable defaults, ask once, consolidate related questions and reuse prior choices where appropriate. Let people express preferences through existing personalization features where possible.
- Consider setup, first use, routine work, maintenance, upgrade and removal. Revisit with a year's worth of realistic data. Check speed on small screens, interrupted work, disconnection and return. A polished main window cannot rescue a confusing installer or a slow restart.
- Start with standard Windows controls, frames, dialogs, fonts, system colors and recognizable imagery. Check whether a departure measurably helps the intended task. Watch representative users work through it.

## Frequent violations (pp. 9–18)

Use the overview as a diagnostic sequence. Follow the relevant detailed article for exceptions.

1. Can people reach every essential command at the minimum effective resolution and with larger text? Check ownership and initial placement, the space gained on resize, truncated list columns and localized labels ([layout](layout.md), [windows](windows.md)).
2. Is the next action clear from the main instruction and control labels? Check for redundant prose, hidden dependencies, unsafe defaults and misleading feedback ([text](text.md), [controls](controls.md)).
3. Can users work without a mouse and see what will receive input? Check tab groups, access keys, pointer targets and keyboard equivalents ([interaction](interaction.md)).
4. Does each interruption justify the lost context? Check modal questions, wizard exits, property changes, error recovery and the severity implied by the icon ([windows](windows.md), [messages](messages.md), [visuals](visuals.md)).

## Preserving capability (pp. 19–23)

Judge simplicity by effort across the task. A first-time user may benefit from guided steps while an expert needs direct, flexible access. Inventory the decisions the user must actually make. Remove unnecessary features, infer predictable settings, separate distinct tasks and surface occasional details on demand. Prefer direct editing when it removes intermediate work. Keep meaningful choices discoverable in the user's own vocabulary. If hiding a step creates a mystery about the result, restore the useful cue.

## WPF and custom interaction (pp. 24–32)

- Keep the Windows theme for productivity applications. Subtle consumer branding or a familiar real-world model can support recognition. Avoid custom controls solely for branding, animated logos and decorative 3D. A visual metaphor should predict actual behavior.
- Explain one thing at a time with an illustration. Keep effects close to the object in use. Anchor a relationship animation to the selected object and make transitions follow the direction of the state change. The WPF discussion limits relationship and transition animations to half a second. Apply [animation-specific guidance](visuals.md) for individual patterns. Feedback must distinguish completion, failure and stalled work.
- Make a disclosure affordance visible at rest. Indicate the current state and how to reverse it. Give directly manipulated objects visible cues, an alternative way to perform the action, and a way to unlock locked objects.

## Project example

A photo organizer asks for the catalog layout before showing any pictures. Open the current folder using the last view or a useful default, expose **Import** beside the collection, and offer layout changes in **View**. Test with an empty folder, a large existing library and a disconnected drive. Check that the selected folder and next action stay clear in each case.
