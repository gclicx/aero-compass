# Control Panel, Help and elevation

Microsoft guidance, paraphrased from the 2010 guide.

## Choose a settings surface (pp. 807–814, 819–830)

Keep program options in the application. Prefer a feature's own UI for frequent changes. Reserve Control Panel for system configuration, extending a suitable existing item before creating a new one. Use an identifiable feature name without redundant “Settings” suffixes.

- For distinct goals, offer a hub of verb-led task links. Keep wording aligned with the destination's main instruction. For multiple objects, single-click selects the object and double-click opens its default page.
- A hub can expose common properties directly. Changes there take effect immediately. Omit commit buttons, separate destructive actions and make undo accessible in place.
- Use a task page for guided choices and a form for numerous related properties. A lone form can dispense with a hub. Property sheets suit legacy items for experienced users.
- For coordinated sets of settings, provide a named default scheme, a way to inspect it, and ways to save a copy and delete a scheme.

## Commit or abandon a task (pp. 815–818)

Keep a task on one page when feasible. Commit intermediate choices on the final page. Separate independent tasks into windows with their own commit behavior. Keep unrelated links out of the flow.

- For editable spoke pages, right-align the positive action, Cancel and any justified Apply in that order. Apply persists changes while keeping the page open. Avoid completion labels that imply closing the entire Control Panel.
- Preview is temporary. For live previews, offer **Save changes** and **Cancel**. Omit Apply and restore the previous state when the user cancels or leaves without committing, including via Back, Close or the address bar.

## Help (pp. 831–841)

Fix unclear labels, defaults and recovery messages first. Include brief explanations directly in the surface. Where deeper explanation remains useful, put a question near the affected choice and open the specific topic. Make online destinations clear. Avoid generic “Learn more” links and links that sound like actions.

Give Help links and buttons keyboard stops. Reserve the Help icon for Explorer windows and Control Panel hubs. If supporting F1, match the immediate context. Preserve the invoking UI. For larger collections offer search, index and contents. In procedures, describe the common route, emphasizing actual control names in bold.

## User Account Control (pp. 842–850)

1. Keep ordinary viewing and personal choices available without elevation. Separate machine-wide changes into a clear administrative task. Avoid disabling a command solely because the current user lacks elevated privileges.
2. Place the shield on the control that invokes elevation. For a flow whose every path needs elevation, signal it at entry. For a conditional path use a contextual command at the point of need. Base the cue on fully enabled UAC behavior.
3. Group related privileged work into one elevation, then return to least privilege. Avoid advance warning dialogs. If the person declines, return to the originating UI without an error. Distinguish cancellation from a genuine failure.
4. Use plain language about giving permission in user-facing text. Reserve administrator-state terminology for technical discussions.
