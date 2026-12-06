# ADR-002: GitHub issues in, Mermaid out, from version 0 to version 1

**Decided:** 2026-12-06, by the owner.

## Context

The restart (ADR-001) needs a first source and a first way to draw the graph, both cheap enough to
reach a working planning tool quickly, and neither allowed to bend the graph model out of shape.

## Decision

1. **The first source is the GitHub issues on a project board.** An issue becomes a node; its
   sub-issues, its parent, the issues it is blocked by, its labels, milestone, status and dates
   become edges and fields. The first board read is this repository's own (KnowledgeNetworkOrg,
   project 4).
2. **The graph is drawn as Mermaid from version 0 to version 1.** Mermaid is a text language for
   diagrams that a browser library turns into a picture.
3. **The backend writes the Mermaid text; the page only draws it.** Turning the graph into a
   diagram is a rule, and rules are proven by C# unit tests, the diagram text checked as a
   snapshot. The page passes the text to the Mermaid library and shows the result.
4. **Mermaid is a view, not the model.** The graph is served on its own, apart from any diagram,
   and nothing in the model exists only because Mermaid needs it. Replacing Mermaid with our own
   editor and navigator after version 1 changes the views, not the graph.

## Consequences

- What Mermaid cannot do is out of reach until the custom editor: dragging nodes, keeping a layout
  between visits, editing in place, and comfortably drawing a few hundred nodes at once.
- The custom editor and navigator is a later decision with its own ADR.
