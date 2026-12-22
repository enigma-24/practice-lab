# Context engineering references

Sources behind the session-slice rules in [`workflow.md`](../workflow.md). Read this when you need the evidence; the rules themselves live in the workflow.

## What the sources say

- **Anthropic — Effective context engineering for AI agents:** context is a finite resource with diminishing returns. "Context rot" degrades recall as tokens accumulate. Keep the smallest set of high-signal tokens; use compaction, structured notes and sub-agents for long-horizon work.
- **Anthropic — Claude Code session management:** "when you start a new task, you should also start a new session." New task → clear; long single task → compact; wrong path → rewind; output-heavy step → sub-agent. Unrelated work bolted onto a long session causes bad compacts.
- **Chroma — Context Rot:** model performance consistently degrades with input length. Even a single distractor hurts. Focused prompts outperform full context.
- **HumanLayer — 12-Factor Agents, Factor 3:** "The context window is your primary interface with the LLM." Curate deliberately; do not blindly carry history; hide resolved errors and failed calls.
- **Simon Willison — How to Fix Your Context:** context poisoning, distraction, confusion and clash. "Context is not free." Prune, quarantine in sub-agents, summarize, and offload state to files.
- **Phil Leggetter — Keeping a Coding Agent's Context Small:** one piece of work per session. Commit before clearing. Keep the restart file small; separate now, design and history; link, don't copy.
- **Gabs — When to clear:** clear on events, not a percentage — a new task, two failed corrections, or circling. A stuck agent stays stuck after compaction.

## The rule in one sentence

Start a new session for a new unit of work, carry continuity in small files, and keep the live context focused on the current slice.

## Sources

- [Anthropic — Effective context engineering for AI agents](https://www.anthropic.com/research/effective-context-engineering-for-ai-agents)
- [Anthropic — Using Claude Code: session management and 1M context](https://claude.com/resources/articles/using-claude-code-session-management-and-1m-context)
- [Claude Code — Best practices](https://code.claude.com/docs/en/best-practices)
- [Chroma — Context Rot](https://www.trychroma.com/research/context-rot)
- [HumanLayer — 12-Factor Agents](https://www.humanlayer.dev/blog/12-factor-agents)
- [Simon Willison — How to Fix Your Context](https://simonwillison.net/2025/Jun/29/how-to-fix-your-context/)
- [Phil Leggetter — Keeping a Coding Agent's Context Small Between Pieces of Work](https://www.leggetter.co.uk/blog/keep-coding-agent-context-small/)
- [Gabs — When should you clear your coding agent's context?](https://www.gabs.app/blog/when-to-clear-coding-agent-context)
