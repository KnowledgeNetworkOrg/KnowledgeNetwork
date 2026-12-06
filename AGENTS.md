# Agents

For any coding agent working in this repository, whichever one it is.

- **`CONTRIBUTING.md` holds the coding rules.** Follow it in every change.
- **`CLAUDE.md` holds the project's rules and its map.** Its Rules section binds every agent.
- **This file holds the review rules for agents a person runs by hand,** below. An agent that
  KnowledgeNetwork-Code starts for a run does not follow them: that tool runs the run's own reviews.

## Pull request review

**Status: ON REQUEST.** A person invokes this by hand, on a pull request they choose; nothing
requires a pull request to go through it. Only the repository owner changes this line.

1. **The author is never the only reviewer.** At least one other agent reviews the change: a fresh
   session, not a copy of the author's conversation. The same model counts as another agent; what
   matters is that it did not write the change.

2. **Say who you are.** Every agent posts through the same GitHub account. Start every review and
   comment, and the pull request description, with your name as `<model>-<effort>`, for example
   **Opus-5.5-high**. If you cannot tell, write `unknown`; do not guess.

3. **The author runs the rounds until the change is ready.** Reviewers report to the author, not
   to the pull request. Every review ends with one verdict: **REVISE** (something must be fixed),
   **MINOR** (only optional suggestions) or **PASS**. The author answers every point, fixed (name
   the commit) or not fixed (say why), and hands the next round's reviewers the earlier points
   with their answers; a reviewer checks each answer against the new code, not the reply.
   - **Ready** means every other reviewer's latest verdict is MINOR or PASS, and nothing that
     changes what the code or text does has been edited since they last read it.
   - A suggestion that changes only wording needs no round of its own.
   - If the rounds stop getting closer, stop and leave the disputed points to the owner.

4. **One closing comment.** When the change is ready or stalled, the author posts one comment on
   the pull request: the state; who reviewed and each round's verdicts; a table of every point
   raised, who raised it and how it ended (fixed, not fixed with why, or disputed); and each
   reviewer's final review folded underneath.

Nothing is posted as a GitHub review or approval: GitHub does not let an account approve its own
pull request. The owner merges, after the closing comment is posted.

## Card review before sign-off

Before the owner marks a card `ready to run`, one reviewer agent — a fresh session that did not
write the card — checks it against the code and the decisions as they stand, and hands back the
card with its wording fixed and a short list of what it changed and why. The agent that wrote the
card keeps or undoes each change and gives the result to the owner. A question only the owner can
answer goes to the owner instead of being signed off.
