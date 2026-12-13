# Interruptions and recovery

Microsoft guidance, paraphrased from the 2010 guide, PDF pp. 326–397. The example is original.

## Choose a channel (pp. 327–343, 357–364, 369–376, 384–390)

1. Can the application prevent the problem, retry safely or provide undo? Prefer that. An ordinary empty result belongs in the work area.
2. Has a problem occurred? Describe the failure and recovery. If trouble is only possible, warn only when the consequences matter and the information could change the user's behavior.
3. Is a real decision needed before continuing? Clarify alternatives or confirm the specific consequence. If virtually everyone will proceed, remove the question.
4. Is this a useful asynchronous event that can be ignored for now? A notification may fit. Required immediate action needs a more reliable surface.

## Errors (pp. 343–356)

| Condition | Presentation |
| --- | --- |
| Minor single-field problem during text entry or just after focus leaves | One contextual balloon at a time, no error icon |
| Independent local errors detected on submission | Place text and a small 16 × 16 error icon beside each affected field. Keep feedback until successful validation. Avoid this pattern for immediately committed settings. |
| Cross-field conflict, nonlocal problem or other blocking failure | Use a task dialog where suitable. Omit the error icon for user input errors. Reserve the standard content error icon for critical failures (p. 655). |

Scroll to and focus the first incorrect field. Select its text so the user can replace it. Preserve invalid input for correction except incorrect masked passwords or PINs, which should be cleared.

- Identify the source feature in the title. State what could not happen in the main instruction, using a short object name. Put a necessary full path in supporting text.
- Give the known cause and a feasible next action, including valid values where relevant. Distinguish detectable causes. When uncertain, prioritize likely solutions and avoid pretending to know the cause. Never blame the user.
- Offer recovery directly when possible. Keep diagnostics and codes behind genuine details. Provide targeted Help for additional troubleshooting. A code alone gives no practical recovery. Avoid beeps, exclamation marks and title-bar error icons.

## Warnings (pp. 357–368)

Explain the condition, what is at stake and when to act. Prefer nearby advice at the choice point or a banner for a task-wide condition. A balloon can explain an unexpected input state. Reserve modal warnings for decisions that must happen now. Avoid repeated interruptions for the same condition. Escalate as urgency changes.

Use a content warning icon for actual risk, with a feature overlay where appropriate. Avoid title-bar warning icons, redundant danger words and unnecessary sounds. A sound may help when immediate response is essential. Keep the consequence visible when details are collapsed.

## Confirmations (pp. 369–383)

| Decision | Default | Content cue |
| --- | --- | --- |
| Routine, justified question | Proceed | No warning icon |
| Risky action or security decision | Safe response | Warning icon |
| Unintended side effect | Stop if significant, otherwise proceed | Warning for risk, otherwise feature icon if useful |
| Clarification | Most likely choice | Relevant document thumbnail or feature icon if available |

- Name the affected object and make permanence explicit for irreversible changes. Explain unexpected consequences before asking. Use specific answers when the reason is clear. Otherwise pair Yes and No for an unambiguous question. Avoid OK/Cancel as confirmation answers. Name program exit and restart actions explicitly.
- Use command links for alternatives needing explanation. Preserve a safe way back. Ask about saving only for meaningful user changes. Automatic reformatting alone does not warrant a prompt.
- Avoid repeated prompts in batches. Collect exceptions and allow a decision covering the entire operation. Never let a “do not show again” option suppress necessary risk information. Eliminate prompts that exist only to teach the interface.
- If the action independently warrants confirmation, ask before elevation (p. 381). A User Account Control prompt cannot establish intent for the underlying operation.

## Notifications (pp. 384–397)

Assume notifications can be missed or suppressed, especially during initial Windows use, full-screen work or absence. Provide a reliable alternative if action eventually becomes necessary. Avoid advertising and routine success chatter.

- Success can matter after recent failure, for security operations or when unexpected timing affects users. Report useful completion or informational events once, in real time, to avoid stale queues. Avoid adding a completion notification to a task already using a progress dialog (p. 498).
- Report asynchronous failure once. Allow transient problems a chance to resolve first. For an ongoing noncritical event remove obsolete notices promptly. Repeat at most daily if resolution requires user action. For optional tasks limit reminders to once daily, three times total.
- Clicking opens a window for the action or additional information. Never perform the consequential action on click. Reserve the standard error icon for critical action failures. Use a warning icon for noncritical system events indicating a potential problem. Otherwise prefer a recognizable subject icon. See [standard icons](visuals.md) for the context-specific limits on pp. 655–656.
- For English notifications keep the title within 48 characters, sentence case without ending punctuation. Use up to 200 characters of complete, nonrepetitive body text. Explain why acting matters and what clicking makes possible.

## Project example

A scheduled export cannot find its external drive. If the drive reconnects within seconds and recovery succeeds, suppress the transient alert. Otherwise show “Export paused” with “Reconnect the archive drive. Click to review the destination.” Opening the notice leads to the destination controls. Keep the paused state visible in the application for users who miss the notice.
