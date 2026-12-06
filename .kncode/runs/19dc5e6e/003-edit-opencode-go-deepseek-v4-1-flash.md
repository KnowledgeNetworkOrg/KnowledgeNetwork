Implemented the card:

- Added the graph model under `KnowledgeNetwork.Graph/Model/`: `Graph`, `Node`, `Edge`, `Origin`, and the `NodeKind`, `EdgeKind`, `NodeState` enums. `Graph` exposes read-only collections.
- Added the GitHub source under `Sources/GitHub/`:
  - `IGhCliRunner` / `GhCliRunner` run `gh` with separate arguments, return stdout, enforce a 60-second limit, and raise `GitHubCliException` with an actionable sentence while keeping raw detail for logs.
  - `BoardOptions`, `BoardItem`, and `BoardIssue` hold the read shape.
  - `BoardReader` runs one paged GraphQL query, reads the `Status` field value, issue content, parent, and blockers, and skips non-issue content.
  - `BoardGraph` builds nodes and edges, deduplicates issues, creates off-board nodes once, and gives every node and edge an origin.
- Added `GET /api/graph` in `GraphController`. It returns the graph, maps `gh` failures to `502` with `{ "error": ... }`, and treats a missing board configuration as an actionable `502`.
- Registered the board options, runner, and reader in `Program.cs`, and added the `Board` section to `appsettings.json`.
- Added the recording and unit tests for the reader, graph building, paging, and controller failures, plus csproj copying of `Recordings/`.
- Built `KnowledgeNetwork.Graph.UnitTests.csproj` successfully with no warnings or errors.

Assumptions: `gh` cannot be run in this sandbox, so `Recordings/GitHub/board-items.json` was assembled from the board’s public GitHub issue data in the query’s response shape rather than captured from a real `gh api graphql` call; it should be replaced with a real capture when `gh` is available. Status comes from the single-select field named `Status`; the first on-board status for a duplicated issue wins; an off-board node’s origin is the card that named it; on-board node origins use the field `"issue"`; and a blank or missing `Board` section is reported as a `502`.