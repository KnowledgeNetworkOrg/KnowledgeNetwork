# KnowledgeNetwork

A planning tool built on a knowledge graph. It reads the issues on a GitHub project board into one
typed graph and draws it — the roadmap, the dependencies, the open concerns — first as Mermaid
diagrams, later in an editor and navigator of its own. The premise and the road are in
`docs/VISION.md`.

## Rules

- The graph is the product; a picture is a view of it. A source writes into the graph and a view
  reads from it, and neither knows the other.
- Every node and edge records where it came from. A scraped edge and an authored one are never
  indistinguishable.
- Mermaid is a view, not the model: nothing in the graph exists only because Mermaid needs it. The
  backend writes the Mermaid text and the page only draws it (ADR-002).
- GitHub is reached through the `gh` command-line tool, signed in as the person running the tool.
  The tool keeps no token of its own (ADR-001).
- Do not reinstate the deleted Python era (kept in a private archive repository), and do not start an unbuilt part
  of the vision, without saying so.
- An ADR wins over a card, and an ADR is never rewritten. Which document wins, and how a decision
  changes, are in `docs/README.md`.
- The files in `.kncode/locked-files` are locked: an agent in a KnowledgeNetwork-Code run changes
  one only where its card names the file and asks for that change, and an ADR only by a dated mark
  or addendum. Otherwise it names the change it would make instead.

## Review rules

Claude Code does not read `AGENTS.md` by itself, so it is loaded here:

@AGENTS.md

## Where to look

- `CONTRIBUTING.md` — how code is written; follow it in every change.
- `docs/README.md` — what each document is, which one wins, and an index of the ADRs.
- `docs/VISION.md` — the premise, the road, and what is undecided.
- `docs/ADR-*.md` — the decisions, one file each.
- `docs/PROJECT_HISTORY.md` — the Python era and the restart.
- `.kncode/settings.json` — the board KnowledgeNetwork-Code runs this repository's cards from.
- `.kncode/locked-files` — the files a run does not keep a change to without the person's Allow.

## The board

Work is planned as issues on the KnowledgeNetworkOrg project board number 4
(https://github.com/orgs/KnowledgeNetworkOrg/projects/4), columns Backlog, Ready, In progress,
In review and Done. A card's text holds every decision an agent needs to build it.

## Commands

```powershell
.\start.cmd                     # the whole project: checks the machine, builds, starts both halves, opens the page
dotnet build src/KnowledgeNetwork.sln
dotnet run --project src/backend/KnowledgeNetwork.Api            # http://localhost:5100
dotnet test src/tests/KnowledgeNetwork.Graph.UnitTests            # unit tests, seconds

cd src/frontend; npm ci; npm run dev     # Vite on http://localhost:5180, /api proxied to 5100
cd src/frontend; npm run build           # tsc -b && vite build
cd src/frontend; npm run lint
cd src/frontend; npm test                # Vitest, src/**/*.test.ts
```

The ports are not KnowledgeNetwork-Code's (5000 and 5173), so both run at once. Its backend has the
same process name, `KnowledgeNetwork.Api`, so stop a server by its process id or by the process on
port 5100 or 5180, never by name — stopping by name stops KnowledgeNetwork-Code's too.

## Session start

1. Read `docs/VISION.md` for the frame.
2. Read the board and open issues for current work.
3. Assume everything in `docs/` but the ADRs is stale until checked.
