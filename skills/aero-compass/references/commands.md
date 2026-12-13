# Command surfaces

Microsoft guidance, paraphrased from the 2010 guide, PDF pp. 221–297. The worked example is original.

## Pick the presentation (pp. 222–227, 239–247, 261–264, 293–297)

Start with what the user acts on, how often, and whether invoking a command needs more input.

- A small utility, configuration page or task dialog can expose commands directly beside their objects. Prefer this when a catalog would add hunting.
- A document editor with many categories can offer a comprehensive menu bar plus a fast toolbar. A viewer with only a few categories can fit menus on the toolbar. A tab menu makes sense when each workspace has its own command category.
- Consider a ribbon for a primary window with many hard-to-find commands, especially when visual choices and direct manipulation replace visits to dialogs. Check that the work area can spare the height. A few commands, extensive user customization or an interface dominated by nested menus weakens the case.
- A context menu accelerates work on the selection. Keep an alternative route that users can discover without right-clicking.

## Menu structure and states (pp. 227–243)

For document programs start with familiar File, Edit, View, Tools and Help categories, retaining only those that fit. For other tasks prefer short, distinct names users can predict. Reconsider a bar with three or fewer categories. Stay within ten categories. If the toolbar covers ordinary work, keep a hidden bar restorable via Alt and a persistent Menu bar option.

- Group up to seven close relatives between separators. Keep a level within 25 items and the hierarchy within three levels total. Keep frequent commands at the top level. Avoid changing names with context.
- In the ordinary menu, disable temporarily unavailable actions so their location remains learnable. For a context menu omit irrelevant commands but keep expected standard items and complete pairs or sets visible, disabling them when necessary.
- Keep a context menu within 15 items and avoid submenus. Order by primary actions, secondary actions, transfers, settings, object operations, then Properties. Bold the default action, preferably first, and match Enter and double-click.
- Mark independent toggles with checks, mutually exclusive choices with bullets. Separate sets. Reserve icons for commands that benefit from recognition. Show the drop-down cue outside a normal menu bar.
- Give every item a mnemonic unique at its level, including numeric keys for dynamic lists when useful. Preserve familiar shortcuts. Show them in the main menu, omit them in context menus. The standard command sequences are on pp. 234–237.
- Prefer short goal verbs in sentence case. Add an ellipsis when completing the command requires more information. A submenu arrow already indicates another choice. Leave off the ellipsis there.

## Toolbar and palette (pp. 244–260)

Place the toolbar above content, under any menu bar. Favor frequent actions with a direct effect. A primary toolbar must also lead to less common commands when it replaces the visible menu. A supplementary toolbar can be selective.

- Choose a button for one action, a split button for a frequent default with variants, a menu button when no action dominates. Distinguish the two hit regions and their effects. Keep labels stable. Disable commands that have no effect.
- Put frequent groups first, arrange logically within them, and separate destructive neighbors. Keep important actions visible as the window shrinks. Expose overflow with a chevron.
- Use recognizable, distinct icons. Label unfamiliar commands beside the icon. Give unlabeled buttons a tooltip with the command name and shortcut. For labeled buttons explain the effect in an infotip when useful. Check icons against the actual background and high contrast.
- For multiple customizable rows, supply good defaults, lock against accidental movement, expose customization and Reset, and remember changes per user. For floating palettes use a short caption matching the invoking command, window management via context menu and a remembered position and size.

## Ribbon design process (pp. 261–277, 289–297)

Inventory commands, labels, usage and existing shortcuts. Separate document-level operations. Map remaining actions to standard task tabs and groups before inventing new ones. Move frequently sought settings out of dialogs. Compare task paths and keyboard efficiency before and after the migration.

1. Supply the Application button and customizable Quick Access Toolbar. Omit a parallel conventional menu bar or toolbar. Initially show the expanded ribbon on the first tab, usually Home. Preserve the user's minimized state.
2. Keep at most seven core tabs and seven groups per tab. Use Home for frequent commands, Insert for content, Page Layout for the page, Review for collaboration and View for display. Provide Help separately. Group related actions under specific names such as Clipboard or Font.
3. Put a command on one tab. A contextual tab may repeat a few Home or Insert commands to spare repeated switching. Show object-specific tabs only in context. If the active contextual tab disappears, restore Home or the first tab. For temporary modes give the last command an explicit Close plus mode name and make window Close exit that mode.
4. Give important groups prominent positions. Scale controls as space changes, keeping a single-button group as a button. Prefer direct controls over menus. Use a group launcher for infrequent related settings in a matching dialog, never to execute an action.

## Ribbon details (pp. 278–288)

- A gallery presents related, visually distinguishable results applied in one click. Show at least three choices for an in-ribbon gallery at typical size. Otherwise use a drop-down. Keep thumbnail sizes consistent. Clicking outside dismisses without changing the document.
- Use live preview when changes are interruptible and preview and restoration fit the 500 ms budget. Otherwise illustrate the effect with a static preview. Distinguish icons by shape and test high contrast. Most commands need both 32 and 16 pixel artwork at baseline.
- Use title case for tabs and sentence case for groups and commands. Keep group names distinct from tabs. Omit ellipses on ribbon command labels. In the Application menu use an ellipsis for required input and “Quick” for an immediate variant.
- Put the command and shortcut in the enhanced tooltip title and explain the result briefly. Describe the two parts of split buttons separately. Assign KeyTips to tabs and commands, including F for the Application button and H for Home. Check reserved sequences on pp. 281–282.
- Seed Quick Access with frequent commands. Offer up to 12 in its customization menu and broader choice in its dialog. Keep file operations such as Open and Save in the Application menu even when accelerated by Quick Access.

## Project example

A photo viewer has Rotate, Zoom, Print and a handful of file actions. Use a compact toolbar with direct Rotate and Zoom. Put Print… in the file menu if it needs printer choices. Keep an optional immediate Quick print action distinct. Check that shrinking the window leaves a visible path to every displaced action.
