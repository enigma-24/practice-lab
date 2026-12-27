# Workflow

## Backlog

GitHub Issues mirror `docs/backlog/v1-tickets.md`. One ticket per branch.

## Context and cold start

Agent context is git-tracked Markdown in three layers:

- **Entry point** — `AGENTS.md` is canonical; `CLAUDE.md` is a pointer so Claude Code loads it. Read order, non-negotiables, commands.
- **Knowledge** — `docs/`: brief, charter, architecture, constraints, cost, glossary, backlog, decisions (ADRs), incidents, AI logs, templates. One owner per fact.
- **Index and state** — `docs/context-map.md` maps every decision to its source and lists what is open; `docs/status.md` records the current ticket, branch, PR and blockers.

Rules:

- One owner per fact; other documents link, they do not copy.
- Settled decisions change only through a superseding ADR.
- `docs/status.md` records state, never decisions.
- Anything not committed to git is not part of the project's context.
- Update `docs/status.md` at the end of every session, and commit it with the session's work.

**Cold-start drill:** once per ticket, and at the weekly review, start a fresh session with only this folder and `docs/prompts/cold-start.md`. It must answer the cold-start questions and state the current ticket before any code. If it cannot, fixing the docs is part of that ticket.

### Session prompts

Do not restate project context in a new-session prompt. The prompt should:

- point the agent at `docs/status.md` and `docs/prompts/cold-start.md`; Claude Code loads `CLAUDE.md`, which points to `AGENTS.md`; other agents should be pointed at `AGENTS.md` explicitly;
- state the current task;
- add only personal or working context that is deliberately not stored in the repository — for example, unfamiliarity with a language, or who commits.

`docs/status.md`, `docs/backlog/v1-tickets.md`, the ADRs and `git status` / `git log` own the state and history. Duplicating them in the prompt creates a second source of truth that goes stale.

A longer prompt is justified only when the agent cannot read the repository, or when the repository is missing context. In that case, fix the repository as part of the work.

## Session slices and context hygiene

One session = one slice. A slice is one `Next action` from `docs/status.md` with an explicit done criterion. The boundary is the unit of work, not the token count: a new task, a new concept, or a different file set is a new session even when the ticket is the same.

At session start, agree the contract using [`templates.md`](templates.md) — Session contract: goal, done when, out of scope, stop if. Work only inside the slice; do not start an adjacent concern without explicit approval.

End the session when the slice is done:

- Build and tests green; working tree clean.
- Work committed.
- `docs/status.md` updated with the next action, in order.
- Decisions recorded in an ADR; open questions written in full; links, not copies.

Start a new session when:

- the next item is a new unit of work or a different concept;
- the same issue has been corrected twice;
- the agent is circling (same hypothesis, smaller edits, fixes undoing fixes);
- the context references stale files or rejected approaches;
- a compact would mostly describe a dead end.

Use compaction (`/compact` in Claude Code) only when one work item is running long and still making progress. Prefer a fresh session with a handoff once the item is done. Token usage is a warning, not the trigger.

Use sub-agents for research and review so their output does not flood the main context.

Why: context is finite in practice, not just in tokens. Longer inputs degrade recall ("context rot"); irrelevant history causes distraction and confusion; a summary written at the least-capable point can preserve a dead end. Durable state belongs in files, not the transcript. Evidence and sources: [`references/context-engineering.md`](references/context-engineering.md).

## Ticket decomposition

A ticket may be split into sub-tickets (`2a`, `2b`, ...) when it exceeds roughly one to three practice sessions. Each sub-ticket is its own branch and PR, leaves the system testable, and has explicit acceptance criteria. The parent closes when all children merge. Splitting must not change scope. Sub-numbering avoids renumbering later tickets.

## Mentoring mode

The author is practising, not only shipping. Default to mentoring, not autopilot.

- At the start of each work item, agree who drives: the agent takes plumbing and boilerplate, the author takes core logic; either side can take a whole slice on request.
- Brief before building: what, why, and the two or three concepts involved. One concept at a time.
- Explain the why before the how; narrate decisions and diffs.
- Explain unfamiliar framework types and APIs before using them. Do not assume the author shares the agent's familiarity with a library: define the term first, then use it.
- Show a worked example with the value it produces — a short snippet plus the object, tree or output that results — rather than only describing behaviour.
- Walk one method, test or concept per step, and stop for the author's go-ahead before the next.
- Ask clarifying questions about the depth of explanation and the author's prior familiarity instead of guessing.
- When the author asks the agent to implement, do it with a short design note and a walkthrough; the author reviews before commit.
- Review together: the author explains the change back; the agent flags what a senior reviewer would.
- One decision at a time; recommendation first; no quizzes on untaught material.
- Fade the scaffolding as competence grows.
- If the author says "too much", cut to one point.

## Skill gates

External skill packs are **checklists, never policy**. Precedence:

`docs/constraints.md` and `AGENTS.md` non-negotiables > `docs/charter.md` > `docs/decisions/` ADRs > this file > ticket acceptance criteria > external skills.

On conflict the repository wins; record the deviation in the plan and PR. If a skill exposes a genuine gap, that becomes a ticket or ADR — never a silent adoption. A skill may not modify files outside the ticket's approved paths; document changes are proposed for approval.

Manual pilot only: no plugin, no hooks, no auto-invocation. Load at most one or two skills at ticket start from the pinned commit.

**Primary pack:** `addyosmani/agent-skills`, commit `e997ac5b9a74eab332d5e9793bb38a38c8cfdd74` (v0.6.18), MIT.

- `test-driven-development` — tickets 1, 2a, 2c, 3, 4, 5.
- `security-and-hardening` — 2b, 2d, 5.
- `code-review-and-quality` — every non-docs PR; independent reviewer for 2b, 4, 5.
- `documentation-and-adrs` — ADRs.
- `context-engineering` — session start.
- `api-and-interface-design` — 2a, 2b, 3, 4.
- `ci-cd-and-automation` and `git-workflow-and-versioning` — ticket 1.
- `frontend-ui-engineering`, `browser-testing-with-devtools`, `accessibility-engineering` — UI tickets.
- `observability-and-instrumentation`, `shipping-and-launch` — platform and deploy.

**Secondary reference:** `mattpocock/skills`, commit `fe3b143d813e0d9f0b22531e4e4c5f239745d643`, MIT.

- `domain-modeling` — one session before 2b/3; write to `docs/glossary.md` and `docs/decisions/`.
- `to-tickets` — tracer-bullet and blocking-edge thinking; keep the combined backlog (deliberate deviation).
- `code-review` — borrow the Standards/Spec split into one repo-owned review checklist; do not load two review skills.
- `writing-for-agents` — audit `AGENTS.md`, `CLAUDE.md` and `docs/prompts/cold-start.md`.

Skip `/build auto`, `/ship`, `implement-spec`, `improve-codebase-architecture`, `triage`, `setup-matt-pocock-skills`, and `grill-me` as a default. One owner per gate; never install both packs.

Pinned fetch pattern: `https://raw.githubusercontent.com/<owner>/<repo>/<sha>/skills/<name>/SKILL.md`. If the URL is unreachable, proceed with our definition of done and note the gate as unavailable; do not invent the checklist.

**Evidence:** name the gates applied and any findings in the plan and the PR description.

## Branch and PR

- Branch: `<prefix>/<ticket>-<slug>` with `feat`, `fix`, `docs`, `chore`, `refactor`, `test`, `ci` or `perf`. `main` is trunk.
- One PR per ticket. CI is the merge gate: branch protection requires the CI checks to pass before merge.
- PR description: what changed, why, how it was tested, screenshots for UI, risks.
- Self-review the diff before opening the PR.

### Branch updates and force-pushes

The rule: **rebase local, merge published.**

- Commits that have not been pushed may be rebased, amended, squashed or reordered freely.
- Once a branch is pushed, treat it as shared: reviewers may fetch it, CI builds it, and review comments attach to commits.
- With an open PR, update the branch by merging `main` into it (GitHub's "Update branch" or `git merge main`). Do not rebase commits under review.
- Rebase a pushed branch only when it has no PR, no other author and no one has built on it. Announce it and push with `--force-with-lease`.
- Never force-push `main`. Never force-push without `--force-with-lease`.
- Keep branches short-lived — roughly one to three days of work — and merge `main` in regularly rather than letting divergence grow.

## Environments

- **local** — Docker Compose.
- **staging** — deployed on merge to `staging` (or a manual workflow).
- **production** — deployed on merge to `main`; promote deliberately from staging.

## CI

- Build, lint, unit tests, integration tests (Testcontainers), AI tests.
- Image build and push on main.
- Deploy on merge.

### Required check names

When configuring required checks in a GitHub ruleset, use the exact check-run `name` reported by the GitHub Actions API for the commit. For this repository, the required names are the job names: `.NET build and test`, `AI tests`, `Compose config`, and `Web lint, build and tests`. Do not include the workflow display prefix (`CI /`) or the event label (`(pull_request)`) shown in the pull request UI. If a required check stays pending while the UI shows successful runs, inspect `GET /repos/{owner}/{repo}/commits/{sha}/check-runs` and compare each run's `name`, `app.slug`, and `conclusion` with the ruleset. The commit-status endpoint (`/status`) reports a separate kind of status and does not list Actions check runs.

## ADRs

Significant decisions get a numbered ADR in `docs/decisions/`. Settled decisions are not re-litigated without a new ADR that supersedes the old one.

## Weekly review (15 minutes)

- What shipped?
- What is next?
- What is cut?
- Any incident, and what did it teach?
- Any skill-gate deviations, and do the gates stay?

## Incident drills

Run one per milestone and write it up in `docs/incidents/YYYY-MM-DD-<slug>.md`:

- Duplicate webhook delivery.
- Worker killed mid-reconciliation.
- Two concurrent bookings for one slot.
- Deposit succeeds after cancellation.
- DST boundary.

Use the note shape in [`templates.md`](templates.md) — Incident note.

## AI prompt/review log

For each AI feature, keep `docs/ai/<feature>-log.md` using the shape in [`templates.md`](templates.md) — AI feature log.

## Definition of done per ticket

Code + tests + docs + (where relevant) deployed + PR merged. `docs/status.md` is updated. Skill gates applied and any deviations recorded. No ticket is done with failing or skipped tests.
