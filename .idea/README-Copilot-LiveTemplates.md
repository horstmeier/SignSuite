JetBrains Live Templates for Copilot Prompt
---

This folder contains live templates that provide quick insertion of the repo-specific Copilot system prompt.

Files
- `copilot-prompt.xml` — two templates:
  - `copilot-prompt` (full, multi-line prompt)
  - `copilot-prompt-short` (short one-liner)

How to use
1. Rider/IntelliJ loads `.idea/liveTemplates/*.xml` automatically if the IDE is configured to use project-level settings. If you don't see them, import the file:
   - Preferences | Editor | Live Templates | Click the gear icon | Import templates
2. To insert in the editor: type the template abbreviation (`copilot-prompt` or `copilot-prompt-short`) and press Tab (or your configured expansion key).

Notes
- These templates are plain text prompts; copy them into Copilot Chat as the System message, or paste into an issue/PR comment.
- Keep the templates in sync with `/copilot.md` if you update the guidance.

