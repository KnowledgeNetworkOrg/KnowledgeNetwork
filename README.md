# KnowledgeNetwork

A planning tool built on a knowledge graph. It reads the issues on a GitHub project board — epics,
sub-issues, what blocks what, labels, status and dates — into one typed graph, and draws it back as
pictures of the roadmap and of what is worrying us.

From version 0 to version 1 the pictures are Mermaid diagrams. After that, an editor and navigator
of its own. Why, and what is still undecided, is in [`docs/VISION.md`](docs/VISION.md).

Restarted on 2026-12-06 on the stack and practices of
[KnowledgeNetwork-Code](https://github.com/KnowledgeNetworkOrg/KnowledgeNetwork-Code): a C# backend
on .NET 10 and a React, Vite and Tailwind frontend. The earlier Python and TypeScript version is
kept in a private archive ([history](docs/PROJECT_HISTORY.md)).

## Run it

Needs the .NET 10 SDK, Node 22 and the GitHub CLI (`gh auth login`).

**Double-click `start.cmd`** in the root of the repository. It checks those three are installed,
builds the backend, starts the backend and the page side by side in one terminal window, and opens
the page when it answers. Close that window to stop both. Started again while it is running, it only
opens the page.

By hand, in two terminals:

```powershell
dotnet run --project src/backend/KnowledgeNetwork.Api     # the backend, http://localhost:5100
cd src/frontend; npm ci; npm run dev                       # the page, http://localhost:5180
```

## Layout

| Folder | What it holds |
| --- | --- |
| `src/backend/KnowledgeNetwork.Api` | The web API the page calls |
| `src/backend/KnowledgeNetwork.Graph` | The graph: its model, its sources, and the views drawn from it |
| `src/tests/` | The C# tests |
| `src/frontend` | The page |
| `docs/` | The vision, the decisions (ADRs) and the history |

The rules for agents and contributors are in [`CLAUDE.md`](CLAUDE.md),
[`CONTRIBUTING.md`](CONTRIBUTING.md) and [`AGENTS.md`](AGENTS.md).

## License

MIT — see [`LICENSE`](LICENSE).
