# ADR-001: Restart on KnowledgeNetwork-Code's stack

**Decided:** 2026-12-06, by the owner.

## Context

Until now this repository was a Python LangGraph engine that ran agent pipelines, a TypeScript
library that turned a markdown corpus (DocHub) into a graph, and a React console that drew it. The
idea held up — a typed graph that ingests from many sources and displays them — but the parts
around it did not:

- Running coding agents against cards is now KnowledgeNetwork-Code's whole job, and it does it
  better than the LangGraph engine here did.
- Two stacks across sibling projects meant two sets of practices, and nothing learned in one
  carried to the other.

## Decision

1. **The project restarts.** The old code is deleted from the main branch. Its last state is kept
   in a private archive repository, `KnowledgeNetwork-python-era`, and nothing in it decides
   anything here. This repository's history begins at the restart, so the old commits are not
   published with it.
2. **The stack is KnowledgeNetwork-Code's:** a C# backend on .NET 10 (an ASP.NET web API, SQLite
   through Dapper where storage is needed), a React frontend on Vite, Tailwind and TypeScript, and
   the C# tests on xUnit v3, Shouldly and NSubstitute (a fake clock is added when code first
   reads the time).
3. **GitHub is reached through the `gh` command-line tool,** signed in as the person running the
   tool, as KnowledgeNetwork-Code does. The tool keeps no token of its own.
4. **The practices are KnowledgeNetwork-Code's:** `CONTRIBUTING.md`'s coding rules, decisions as
   ADRs that are never rewritten, locked files in `.kncode/locked-files`, and the review rules in
   `AGENTS.md`.
5. **Work is planned on the board and, where it can be, run by KnowledgeNetwork-Code.** This
   repository carries the `.kncode/settings.json` that tool reads.

## Consequences

- The LangGraph orchestration engine is gone, not ported. Running agents is KnowledgeNetwork-Code's.
- DocHub is no longer read. GitHub issues are the first source (ADR-002).
- The seven planning issues of the old design are closed as not planned and stay in the archive
  as history.
- This is still an independent domain. It copies KnowledgeNetwork-Code's stack; it shares no code
  or package with it.
