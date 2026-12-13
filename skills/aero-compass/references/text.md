# Interface writing

Microsoft guidance, paraphrased from the 2010 guide, PDF pp. 298–325. English punctuation and casing rules describe English UI. The worked example is original.

## Information hierarchy (pp. 299–305, 311–315)

Assume users scan for the next action. Read just the title, main instruction and action labels together. If the important distinction is missing, put it in that path. Remove repeated openings, long explanations and text that merely describes how a familiar control works.

- In a document window put the document before the application name. Other main windows can show the application name alone. Identify the source feature or command in a dialog title. Use the task name for a wizard without adding “wizard”.
- When needed, give one short instruction or question. Lead with the specific action. A progress instruction can name the work in progress. For failures and warnings describe the actual condition. Omit an instruction that only restates the obvious.
- Reserve supplemental sentences for information that changes a decision or enables the next step. Keep explanations close to the affected controls. Put shared wording in a group label and parallel, positively phrased distinctions on the choices.
- Identify each control or clearly labeled group. Avoid redundant labels when context already identifies a field unambiguously. Specify units when needed. Assign unique access keys to eligible interactive controls.

## English mechanics and localization (pp. 304–310)

Use title case for titles and sentence case elsewhere unless a component has a more specific convention. An existing interface may retain title case for buttons, menus and column headers to stay consistent. Preserve proper names and standard key spellings. Avoid capitals for emphasis.

- Omit final periods on control labels, main instructions and Help links. Keep question marks for questions. End complete supplemental sentences with punctuation. Use colons on external field labels. Use one space between sentences.
- Use an ellipsis for required further input, clipped data or continuing activity. Simply opening a window does not justify one. Provide resizing or disclosure to expose clipped text. Keep the ellipsis itself passive. Check component exceptions such as ribbon labels.
- Use bold sparingly for important distinctions and italics for literal terms or prompts. Reserve underline for links. Preserve meaning even without styling.
- Respect regional date and time preferences. Choose the long form when the extra information helps. Accommodate the longest valid data and allow roughly 30% additional room for translated text, up to 200% extra for short strings.
- Translate whole sentences. Avoid constructing them around embedded fields, units or concatenated fragments. Make linked sentences independently translatable, with inline glossary terms as an exception.

## Commit language (pp. 315–318)

| Intended effect | Label |
| --- | --- |
| Perform one named task | Specific verb such as Export |
| Accept general settings and dismiss | OK |
| Respond to a binary question with unambiguous opposites | Prefer explicit actions, otherwise pair Yes and No |
| Discard pending edits or roll back work, including side effects | Cancel |
| Halt ongoing work with partial effects retained | Stop |
| Dismiss read-only or completed work | Close |
| Commit changes for evaluation while an owner property sheet stays open | Apply |
| Advance reversibly without committing | Next |

After Apply, Cancel discards only later pending edits. An owned property sheet returns edits to its parent for commitment. Avoid Apply there. In a wizard prefer a specific commit verb or Close after completion. Reserve Finish for settings or when a more specific label would still be generic.

## Tone (pp. 319–325)

Write as a knowledgeable colleague. Use familiar, concrete words consistently, active verbs and direct address. Use first person for choices expressed in the user's voice. Prefer what the user can do. Avoid blame, promotional claims, jargon, jokes at the user's expense and unnecessary apologies. Reserve “please” for inconvenience and “sorry” for serious failures. Break complex instructions into parallel steps.

## Project example

A backup destination page titled “Archive Setup” asks “Where should backups go?” Label the field “Folder:” and the adjacent picker “Browse…”. Use Next if Back can reverse the navigation. Use Start backup at the point that begins copying.
