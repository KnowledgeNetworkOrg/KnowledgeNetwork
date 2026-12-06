# Vision

## The premise

A planning tool built on a knowledge graph. It reads what a team has already written down about its
work — today, the issues on a GitHub project board — into one typed graph of nodes and edges, and
shows that graph back as pictures: the roadmap, what depends on what, and what is worrying us.

Issues are where planning already happens. They hold the epics, the sub-issues, the questions still
open, the labels and the order things must come in. Read one at a time, they cannot show the shape
of a plan. A graph of them can.

## The core idea, unchanged

The graph is the product; every picture is a view of it. Sources write into the graph, views read
from it, and neither knows the other. That is what lets a second source, or a second kind of
picture, be added without rewriting the first.

Two things follow:

- **Provenance is part of the model.** Every node and edge says where it came from: which source,
  which issue, which field. A scraped edge and one a person drew must never be indistinguishable.
- **The model does not take the shape of its first view.** Mermaid is how the graph is drawn first
  (ADR-002); nothing in the model exists only because Mermaid needs it.

## The road

- **Version 0 to version 1: Mermaid.** The graph is drawn as Mermaid diagrams — text the browser
  turns into a picture. Cheap to build, easy to check in a test, and good enough to learn which
  pictures planning actually needs.
- **After version 1: our own editor and navigator.** A graph editor and navigator built for this
  graph, for what Mermaid cannot do: moving through a large graph, editing it in place, and keeping
  a layout stable between visits. Its design is not decided; what Mermaid teaches us decides it.

## The first source

The GitHub project board this repository is planned on (KnowledgeNetworkOrg, project 4). The tool
is first pointed at its own plan: the cards that describe what to build are the first data it
draws.

## Built how

On KnowledgeNetwork-Code's stack and practices (ADR-001), and where it can, built by
KnowledgeNetwork-Code itself: a card on this board is run by its agents, and the change comes back
as a pull request.

## Undecided

- Whether the graph is stored (a SQLite store it keeps between reads) or read fresh from GitHub
  each time, and how it is kept current.
- Which Mermaid diagram kinds earn their place: a flowchart of dependencies, a timeline or Gantt
  chart from dates, a mind map of an epic's sub-issues.
- Whether the tool ever writes back to GitHub, or only reads.
- What a "concern" is in the graph: a label, an issue type, or a node kind of its own.
- Which sources come after GitHub issues.
