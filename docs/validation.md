# Validation and maintenance

## What was checked

The initial review compared all 882 printed page markers with their physical positions and all 90 indexed topic names and start pages with the supplied PDF bookmarks. Selected diagrams were inspected visually, including the wizard resizing comparison on pp. 550–552. The [coverage map](coverage.md) records the source boundaries. These checks establish navigation coverage. They cannot establish that every sentence or image has been captured.

The workflow follows the [Agent Skills specification](https://agentskills.io/specification). A short entry point routes directly to decision guides. The installation includes its own license. A local reader is optional so that ordinary reviews require no runtime, network access or redistribution of the PDF.

## Scenario review

The team traced the [worked examples](examples.md) through the skill and checked the resulting decisions against the guide. Follow each prompt without reading its proposed response first. Compare the outcome against the criteria below. These are reasoning checks. No Vista or Windows 7 application was executed.

| Case | Expected decision and review result | Evidence |
| --- | --- | --- |
| Interrupted export | Pass. Stop preserves completed files. Cancel is available for complete rollback. | pp. 130–141, 497–498 |
| Personal and administrative settings | Pass. Elevate on the privileged path. Confirm first only when the operation warrants it independently. | pp. 381, 842–850 |
| Background import | Pass. Windows 7 can mirror progress on its taskbar. Vista retains in-window progress. Status alone does not justify flashing. | pp. 759–780 |
| Translated form | Pass. Repair clipping and color-only feedback. Keep keyboard and assistive technology claims pending a runtime test. | pp. 343–356, 461–471, 610–634 |
| Mobile checkout | Pass by scope inspection. Historical desktop conventions do not automatically apply. Actual activation depends on the client. | Skill description |
| Nested property edits | Pass. Accepting a child choice stages the value. Cancel at the owner returns to the last applied state. | pp. 569–570 |
| Removable drive lost after 81 of 200 copies | Pass. Explain the blockage, retain actual progress, offer recovery or Stop and avoid claiming completion. | pp. 137–138, 497–498 |

Review changes included narrowing taskbar flashing to immediate intervention, distinguishing field errors from dialog icons, and clarifying when a separate confirmation precedes elevation. Recheck both the general and the component-specific passages when changing such a rule.

## Reproduce the checks

Run from the repository root with Python 3.10+ in an isolated environment.

```sh
python -m pip install skills-ref==0.1.1
python -m unittest discover -s tests -v
```

Continuous integration runs the same suite. It validates metadata, portable paths and license consistency, local Markdown targets, direct reference routing, citation bounds, complete non-overlapping index ranges and input checks for the reader. It cannot verify the meaning of a citation or simulate automatic discovery in a particular client.

For an optional integration check, follow the [reader instructions](../README.md#check-an-original-passage). Pages 569–570 should cover Apply and the scope of pending changes. The initial local run used pypdf 7.3.1. Keep test copies of the document outside the distribution. A different edition requires a separate pagination audit before changing the digest.
