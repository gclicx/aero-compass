# Build an Aero application

Project implementation guidance interpreting the 2010 guide, especially WPF (pp. 24–32), frames (pp. 481–487), layout and typography (pp. 589–624) and color (pp. 625–634). The framework choices and example are independent project work.

## Choose the application shape

| Task | Starting structure | Complete the flow |
| --- | --- | --- |
| Manage files or records | Standard resizable frame, command band, optional navigation tree, details list with column headers, status strip | Open real data, select, act, refresh selection and counts. Keep recovery available when a path disappears. |
| Edit documents | Document title, menu and compact toolbar, expanding editor | Wire New, Open, Save and Save As to actual storage. Resolve unsaved edits on closing or switching. |
| Change preferences | Owned property sheet with related controls aligned in groups and a bottom command row | Stage values, validate, persist on acceptance and test reopening. Use Apply only for evaluable changes. |
| Perform a small calculation | Compact utility window with labeled inputs, selectable result and a named default action | Handle valid, invalid and locale-specific input. Clear stale results after edits. |

Pick only the commands the requested product needs. Connect mouse, keyboard and context-menu paths to the same operation. Omit placeholder commands. Keep long operations off the UI thread, report real progress and preserve completed work.

## Reproduce the period

- Retain standard window chrome, system menus and resizing. Keep glass confined to frame-adjacent areas where supported. A modern host can supply a modern title bar. Disclose that difference. Never change the user's desktop theme.
- Start with a compact Segoe UI 9 pt interface (12 WPF device-independent units), white work surfaces, system text, understated separators, rectangular controls and a restrained command area. Use the [layout metrics](layout.md) as starting minima. Grow controls for translated text and scaling. Keep the work surface dominant.
- Use familiar list headers, tree expanders, check marks, selection highlights and small functional icons. Put file commands next to the file view and use the status strip for counts and routine results. Prefer a compact command band over a large introductory header in a working window. A wizard or task dialog can still use a prominent main instruction.
- Implement normal, hovered, pressed, disabled, selected and keyboard-focused states where applicable. Keep focus distinct from selection. Respect system high contrast and user preferences. Verify the app remains operable without transparency or color.
- Define the Aero accent once for the application or window. Derive shared gradient stops from that base color and bind the chosen surfaces to the resulting brush or theme variables. Use the [accent recipe](accent.md) for user-selected colors and event-driven changes.

## Adapt to the stack

**WPF on Windows.** The [sample](../assets/converter/Converter.xaml) loads the framework's Aero resource dictionary locally in the window. Its [application](../assets/converter/Converter.cs) skips that override in high contrast. Run [build.cmd](../assets/converter/build.cmd) from the sample directory on Windows with .NET Framework 4.8 and its C# compiler, then launch `.\Converter.exe`. Use `.\Converter.exe --self-test` to exercise the controls without displaying a window. Adapt the event handlers to the project's usual command model. Check theme availability on the target runtime.

**WinForms or Win32.** Use themed common controls, shell pickers and system fonts. Native rendering follows the host. For a faithful older appearance on a newer host, scope any custom rendering to the application, retain accessibility semantics and compare rendered controls to the requested era.

**Web or cross-platform.** Keep native semantic fields and buttons. Translate the layout into scalable units, use system font fallbacks and implement tab order, shortcuts and modal focus restoration. Use a single application frame. A simulated desktop window needs functioning window commands or should omit them. Treat platform-specific features such as taskbar integration as optional capabilities.

## Check the rendered client area for modern defaults

These are project review criteria for applying the historical guidance across toolkits.

| Look for | Use in an Aero application |
| --- | --- |
| Large title block, artwork or cards above a file list | A narrow command band, compact tabs where functions share a window, and a white content pane with visible headers and dividers |
| Browser accent blue in check boxes, rounded search fields, modern select arrows or overlay scrollbars | Shared control styles with modest bevels, square checkbox indicators, simple arrow glyphs and visible scrollbar tracks where the toolkit permits. Preserve the controls' semantic roles and keyboard behavior. |
| Different spacing or focus treatments in each view | Reuse the same font, spacing, borders and focus indicator. For a 96 dpi baseline start with Segoe UI 9 pt, 11 px panel margins, 7 px between related controls and 23 px minimum command-button height. Scale or grow for content. |
| Detached preview card or thumbnail shadows | A divided preview pane and files aligned in a details list or icon grid. Use a checkerboard only where it communicates image transparency. |
| Routine success shown as a warning or toast | A plain status message with counts. Use visible warnings for meaningful risks and explain failures with a recovery action. |

Inspect at least the main view and one secondary state. Compare idle, focused, selected and disabled controls, and check error and progress surfaces when present. In a WebView, list the surfaces rendered by the browser or host, including the opened select list and native file picker. Record remaining host-dependent appearance in the delivery notes. Keep system colors and controls available in forced-colors mode.

## Acceptance pass

Launch from a clean working directory. Complete one real task and inspect its output. Repeat using the keyboard. Trigger a recoverable failure, correct it and try again. Resize and inspect at 100%, 125% and 150% where available. Compare the rendered result with the requested era and identify host-controlled differences. Claim original-OS compatibility only after verifying dependencies and testing on that OS.
