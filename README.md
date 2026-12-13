# Aero Compass

Build working software that looks and behaves like a Windows 7 or Vista Aero application. This independent [Agent Skill](https://agentskills.io/specification) guides an AI coding agent from a feature request to a runnable application, including real actions, keyboard navigation, validation and recovery.

> Use $aero-compass to build a Windows 7 Aero text editor in C# and WPF. Implement Open, Save, Save As, keyboard shortcuts and unsaved changes handling. Build it, test a save and reopen cycle, and tell me how to launch it.

Use the existing project stack or specify one. A modern Windows host can retain its own frame while the client area uses an older theme. Running on original Windows 7 or Vista hardware is a separate compatibility requirement.

## Try the included application

![Rendered WPF converter client area showing 100 meters in feet](docs/converter.png)

The [C# and XAML sample](skills/aero-compass/assets/converter) converts lengths using the current locale. It loads the framework's Aero theme unless high contrast is active. The image shows the client area with German number formatting.

From the repository root in PowerShell on Windows with .NET Framework 4.8 and its C# compiler, run

```powershell
Set-Location skills/aero-compass/assets/converter
.\build.cmd
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
.\Converter.exe
```

The executable embeds the XAML. The agent can reuse the layout and behavior independently of this particular utility. See the [build workflow](skills/aero-compass/references/build.md) and [additional scenarios](docs/examples.md).

Launch with `.\Converter.exe '--accent=#8040C0'` to set the base gradient to violet. A successful conversion temporarily shows the completion accent. Editing either input restores the chosen base color. See the [Aero accent recipe](skills/aero-compass/references/accent.md) for runtime integration in WPF and WebView.

## Install

Clone the repository and copy the **entire** [aero-compass folder](skills/aero-compass) into the skill directory your agent scans. The installed path should end in `aero-compass/SKILL.md`. The Markdown workflow works offline without Python or a copy of the PDF.

For a new installation in a client that reads project skills from `.agents/skills`, run this PowerShell example from your target project. It stops before replacing an existing skill.

```powershell
git clone https://github.com/gclicx/aero-compass.git
if ($LASTEXITCODE -ne 0) { throw 'Clone failed' }
$destination = '.agents/skills/aero-compass'
if (Test-Path -LiteralPath $destination) { throw 'Skill already installed' }
New-Item -ItemType Directory -Force -Path '.agents/skills' | Out-Null
Copy-Item -LiteralPath 'aero-compass/skills/aero-compass' -Destination $destination -Recurse
Test-Path -LiteralPath "$destination/SKILL.md"
```

Refresh the client's skill list or start a new session. Invoke `$aero-compass` where supported, or ask the agent to read the installed `SKILL.md` and apply it. Include the OS, user goal, current behavior and any constraints. A screenshot supports a visual review. For keyboard behavior and persistence, supply a running build, source or an interaction trace.

## How it works

The [entry point](skills/aero-compass/SKILL.md) routes each decision to a [reference](skills/aero-compass/references). Agents open only relevant sections, then add related topics when the task crosses boundaries. This lets a label review stay small while a setup flow can also consider elevation, cancellation and shell integration.

| Looking for | Start here |
| --- | --- |
| Source topics and one-based page ranges | [Coverage](docs/coverage.md) |
| Sample requests, responses and expected behavior | [Examples](docs/examples.md) |
| Quality checks and their limits | [Validation](docs/validation.md) |
| Edition-specific text lookup | [Optional reader](skills/aero-compass/scripts/source.py) |

## Check an original passage

With Python 3.10+ and a local copy of the indexed edition, run from the **skill folder** in an environment of your choice.

```sh
python -m pip install pypdf
python scripts/source.py "path/to/guide.pdf" 569-570
```

The reader verifies the file's SHA-256 digest and accepts one to eight consecutive pages. A re-saved PDF may fail verification even with identical content. In that case check the pagination manually. Always inspect the original for illustrations, table alignment and visual comparisons.

## Contribute

Describe the affected task and target version, cite the source pages, and include a reproducible scenario with the expected result. From the repository root, run the package checks in a Python environment.

```sh
python -m pip install skills-ref==0.1.1
python -m unittest discover -s tests -v
```

## Source and scope

The historical source is Microsoft Corporation, *User Experience Interaction Guidelines for Windows 7 and Windows Vista* (2010), 882 pages. The [coverage map](docs/coverage.md) indexes the edition. The references condense decisions and exceptions. Consult the original for complete wording and figures. For modern interfaces, request an explicit historical comparison and verify current platform requirements separately.

Aero Compass is independent of Microsoft. The [MIT license](LICENSE) covers original project material. Microsoft retains rights in its document and illustrations, which are excluded from this repository.
