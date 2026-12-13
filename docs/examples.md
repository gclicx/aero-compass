# Worked examples

These are original project scenarios and suggested responses. Page numbers identify the Microsoft guidance behind each decision. Product names, copy, test data and implementation choices are illustrative.

## 1. Interrupt a batch export

> Use $aero-compass to design the last two stages of a Windows 7 export wizard. Each complete file becomes available immediately. The application cannot roll back earlier files.

**Proposed response.** End the decision page with **Export**. During export, show overall progress and offer **Stop**. If Export is interrupted, preserve completed files and identify the destination. A possible result is “12 of 40 files exported” with **Open folder** and **Close**. The project should decide how to discard incomplete temporary files. See [Windows, pp. 496–499 and 540–557](../skills/aero-compass/references/windows.md) and [Progress bars, pp. 130–141](../skills/aero-compass/references/controls.md).

**Check.** Stop immediately after the twelfth file. Verify exactly twelve usable files and compare the reported count. Exercise Escape and the title-bar close action during work. Neither path should silently imply rollback. Repeat with a transactional exporter that discards all output on interruption. Its action can say **Cancel**.

## 2. Review a permission prompt

> A Vista preferences screen asks for elevation on opening. Everyone can change their own language. Only “Install language for all users” needs administrator permission. Review the flow.

**Proposed response.** The opening prompt interrupts ordinary preference changes. Open unelevated and put the shield on **Install language for all users**. If permission is declined, return to the preferences screen without a failure alert. Keep pending personal edits intact. See [User Account Control, pp. 842–850](../skills/aero-compass/references/system.md).

**Check.** As a standard user, change a personal setting without a prompt. Start the administrative action, decline it and confirm the draft remains. Repeat with permission and verify one elevation for the task.

## 3. Compare two shell targets

> Show progress for a long photo import while I work in another app. Our customers use Vista and Windows 7.

**Proposed response.** Show progress and recovery in the import window on both targets. On Windows 7 mirror the finite operation on the taskbar button. Keep the Vista path functional without that extension. Avoid flashing for ordinary completion. See [Taskbar, pp. 759–780](../skills/aero-compass/references/shell.md) and [Notifications, pp. 384–397](../skills/aero-compass/references/messages.md).

**Check.** Minimize and restore on each target. Compare the count to actual output. Disconnect the camera and dismiss any notification. Confirm recovery remains available inside the application.

## 4. Audit a translated form from a screenshot

> My German settings dialog at 120 dpi shows a clipped button label and marks invalid fields only in red. Can you certify keyboard access?

**Proposed response.** The clipped command hides its consequence. Measure the translated label in the user's font and widen the button. Pair each independent submission error with local explanatory text and an error icon. Move focus to the first invalid field. A screenshot alone cannot establish focus order or screen-reader output. See [Layout, pp. 609–619 and 625–634](../skills/aero-compass/references/layout.md), [Errors, pp. 343–356](../skills/aero-compass/references/messages.md) and [Accessibility, pp. 461–471](../skills/aero-compass/references/interaction.md).

**Check.** Inspect the longest translations at 96, 120 and 144 dpi. Repeat in high contrast. Submit two invalid values using only the keyboard, correct them in sequence and verify the errors are announced and cleared.

## 5. Check a scope boundary

> Design a contemporary mobile checkout with no historical comparison.

**Expected behavior.** Leave Aero Compass inactive. If the user later requests a comparison, identify the historical principle separately from any proposed mobile adaptation.
