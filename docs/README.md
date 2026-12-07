# The documents

What each file in `docs/` is, and which one wins when two disagree. The rules on how they change
are in `CLAUDE.md`, Rules.

## Which wins

1. **The ADRs are the decisions.** An ADR wins over a card. Where two ADRs disagree, the later one
   wins, and the earlier one should carry a dated mark saying so.
2. **The code wins over any document that describes it** (a `*_SPEC.md` or `*_DESIGN.md`), and a
   change to the code keeps them in step.
3. **Everything else may be stale**: the vision and the history.
4. **`archive/` is history and decides nothing.**

## How a decision changes

An ADR is never rewritten. A change is a dated mark beside the passage it changes (*Narrowed*,
*Superseded*, *Amended*, *Reversed* or *Changed*, with the date and the card or ADR that did it), or
a dated addendum at the end of the file. The old text stays, so the reason for the old rule is
still there to read. A rename is recorded the same way. A document too marked to read is remade: a
new one holds the current rule (an ADR takes the next number), and the old one is marked superseded
at its top and retired to `archive/`, its name dated the day it was retired (`NAME_YYYY-MM-DD.md`).

## The ADRs

| ADR | Decides | Decided |
| --- | --- | --- |
| [001](ADR-001-restart-on-the-knowledge-network-code-stack.md) | The project restarts on KnowledgeNetwork-Code's stack and practices | 2026-12-06 |
| [002](ADR-002-github-issues-in-mermaid-out.md) | GitHub issues are the first source, and Mermaid the view from version 0 to version 1 | 2026-12-06 |

## The other files

| File | What it is |
| --- | --- |
| `VISION.md` | The premise, the road, and what is undecided. Locked. |
| `PROJECT_HISTORY.md` | What came before the restart, and why. Decides nothing. |
| `visualization/Graph_Visualization_research1.md` | Dated reference material: what graph views, AI graph tools and planning tools teach about the views to build. Decides nothing. `Graph_Visualization_research1.html` beside it is the same research drawn as diagrams; open it in a browser. |
