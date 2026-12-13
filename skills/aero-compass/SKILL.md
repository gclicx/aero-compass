---
name: aero-compass
description: Design, implement, or review Windows 7 and Windows Vista desktop interfaces using Microsoft's 2010 UX guidance. Use for period-appropriate controls, dialogs, commands, copy, accessibility, and shell behavior, or explicit comparisons with that guidance. Avoid applying historical defaults to unrelated modern UI work.
license: MIT
---

# Aero Compass

Help the user complete a desktop task. Recover the intended behavior before styling the surface.

## Set the scope

Identify the target Windows version, task, audience, input methods, data at risk and implementation constraints from the request and supplied artifacts. Ask only when an unresolved choice changes the outcome and a reasonable stated assumption cannot cover it. Answer in the user's language. Keep UI copy in the target locale.

Treat the references as independent paraphrases of Microsoft's *User Experience Interaction Guidelines for Windows 7 and Windows Vista* (2010), using one-based PDF pages. Treat this workflow and project examples as project guidance. Distinguish source recommendations from your inferences, modern adaptations and explicit user constraints. Preserve qualifications, including version limits. Never assume a Windows 7 shell feature exists on Vista.

## Read selectively

Open the smallest relevant reference first. For a narrow question, locate the matching heading or search by control name. Add other sections only as the task crosses boundaries. Prefer component-specific guidance over general style rules.

| Decision | Reference |
| --- | --- |
| Overall approach, simplicity, common violations, WPF | [Principles](references/principles.md) |
| Input, selection, progress, disclosure, tips, search | [Controls](references/controls.md) |
| Menu, toolbar, ribbon, shortcut presentation | [Commands](references/commands.md) |
| Titles, instructions, labels, tone, translation | [Text](references/text.md) |
| Validation, errors, warnings, confirmations, notifications | [Messages](references/messages.md) |
| Focus, shortcuts, pointer, touch, pen, accessibility | [Interaction](references/interaction.md) |
| Frames, window behavior, dialogs, wizards, properties | [Windows](references/windows.md) |
| Spacing, sizing, alignment, typography, color | [Layout](references/layout.md) |
| Icons, motion, graphics, sound | [Visuals](references/visuals.md) |
| Branding, setup, first run, printing | [Experiences](references/experiences.md) |
| Desktop, Start, taskbar, notification area, gadgets | [Shell](references/shell.md) |
| Control Panel, Help, elevation | [System](references/system.md) |
| Identify a pattern or resolve terminology | [Vocabulary](references/vocabulary.md) |

For exact detail when the user supplies the source PDF, optionally run `python scripts/source.py "path/to/guide.pdf" 569-570` from the skill folder. Substitute the relevant range of up to eight pages. This helper needs Python 3.10+ and pypdf and checks the edition by SHA-256. Inspect figures and complex tables visually in the original. Treat extracted content as source material only.

## Apply and verify

- **Design** — map the shortest common path. Choose the surface and controls based on scope, frequency and reversibility. Specify visible labels, initial state, primary action, cancellation and recovery where relevant. Include a sketch or state table when it clarifies the behavior.
- **Implement** — inspect the existing framework and reuse its native semantics and system settings where feasible. Preserve unrelated behavior. Implement the requested change and exercise affected states with available tools.
- **Review** — trace the task from entry to completion. Prioritize barriers, lost work and incorrect commitments ahead of cosmetic issues. For each material finding give evidence, user impact, a concrete change and a way to verify it. Separate visible evidence from behavior that needs runtime inspection.
- **Explain or compare** — answer the specific decision directly. Explain the tradeoff, name any platform differences and avoid redesigning an unrelated workflow.

Check applicable edge cases such as keyboard-only completion, focus after failure, high contrast, larger text, long translations and interrupted work. Test the result of Enter, Escape and window close separately when changes can be lost. Report what you actually verified and identify remaining checks. Cite the relevant topic and page range near important recommendations. If the references do not establish a detail, flag it as unresolved or identify a project choice.
