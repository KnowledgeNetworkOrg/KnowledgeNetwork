# Project history

What came before, kept so a reader knows why the repository looks as it does. It decides nothing.

## Before 2026-12-06: the Python era

A Python LangGraph engine ran design sessions and gated build slices; a TypeScript core
(`core/src/ingest.ts`, `types.ts`, `walk.ts`, `lens.ts`) turned the DocHub markdown corpus into a
typed graph written to `graph.json`; a React console drew it as several experimental perspectives
(Atlas, Walk, Lens, StageTree). The repository was briefly named `KnowledgeNetwork-Docs` and took
the plain name on 2026-08-01.

All of it, with its issues and pull requests, is kept in the private archive repository
`KnowledgeNetwork-python-era`. Its planning issues were closed as not planned when the project
restarted. This repository's history begins at the restart.

## 2026-12-06: the restart

Restarted on KnowledgeNetwork-Code's C# and React stack (ADR-001), with GitHub issues as the first
source and Mermaid as the first view (ADR-002). What carried over is the idea, not the code: a
typed graph many sources write into, provenance in the model, and views that never shape it.
