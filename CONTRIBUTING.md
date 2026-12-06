# Contributing

How code in this repository is written. This applies to people and to the coding agents that
KnowledgeNetwork-Code runs against this repository's cards. The rules are adapted from
KnowledgeNetwork-Code's own (ADR-001); where they differ, this file wins here.

## Names follow the domain

A name in code uses the word the rest of the project uses for the same thing. If the graph has
nodes, edges and sources, the code that serves them says Node, Edge and Source. It does not use
older or private synonyms.

When the domain word changes, rename the code in the same change. A name that drifted from the
word everyone else uses is a bug, even though nothing fails.

Checked in review.

## Comments say why, and most code needs none

A comment carries what the code cannot: the reason it is shaped this way, the constraint it must
respect, the thing that was observed when it was written. Write one only where a careful reader
would otherwise get the code wrong. Plain code needs no comment, and a well-named member needs
no summary that repeats its name. When in doubt, leave it out.

A comment never:

- restates what the code below it does. A restatement goes stale the first time the code
  changes, and is wrong from then on;
- tells how the card or the change came about. That is the commit's and the pull request's job.
  A pointer to the issue or ADR that decided something is fine; the story is not.

A fact gets one home. Decisions live in the ADRs, history in `docs/PROJECT_HISTORY.md`, and a
comment that needs one points at it instead of telling the story again.

Checked in review: a needless comment is a finding, as much as a missing one.

## Test names

Every C# test is named in three parts:

```
Member_Context_ExpectedResult
```

- **Member**: the method or property under test, spelled exactly as it is in the code. The class
  is already named by the test class (`MermaidFlowchartTests` tests `MermaidFlowchart`), so do not
  repeat it. Write `Constructor` for a constructor. A test checks one behaviour, on the member
  that decides it.
- **Context**: the input or state that makes this case different. Use `Always` when the
  expectation holds whatever the input.
- **ExpectedResult**: what the member should do or return in that context.

Each part in PascalCase, separated by single underscores, each kept short. When the reason a test
exists is not plain from its name and body, a short comment at the top says why.

| Instead of | Write |
| --- | --- |
| `An_issue_with_no_parent_is_drawn_at_the_top_level` | `Render_IssueHasNoParent_DrawsItAtTopLevel` |
| `Blocked_by_links_become_edges` | `Read_IssueIsBlocked_AddsBlockedByEdge` |

A frontend test's title is a sentence saying what a person sees or what the function does, not the
.NET form.

## Unit tests and integration tests

- **`src/tests/KnowledgeNetwork.Graph.UnitTests`** checks one piece with stand-ins for everything
  around it: no real GitHub, no `gh` program started, no real database file, no real network port.
  Plain files in a throwaway folder are allowed. The whole project runs in seconds.
- **An integration test project** (`KnowledgeNetwork.Graph.IntegrationTests`) is made by the first
  card that needs one: a test that really starts `gh`, really writes a SQLite file or really opens a
  port. It is run on its own, after the unit tests.

A new test goes where what it touches puts it: a rule or a decision is a unit test; real parts
fitting together is an integration test.

## What each test is for

The goal is the smallest suite that still proves every behaviour.

- **A rule is proven once, by a unit test on the code that decides it.** Several cases of one rule
  are rows of one `[Theory]`, not copies of a test.
- **An integration test proves that real parts fit together,** and its name or a comment above it
  says which fit. It does not re-check the rule's cases.
- **A test sets up only what it checks.**

## How tests are written

- **Folders mirror the code.** A test file sits in the folder that mirrors the namespace of the
  class it tests, and its namespace is its project's followed by that folder.
- **One type per file, named after the file.** A helper used by one test class alone may be nested
  in it instead.
- **A test class is named after the class it tests, plus `Tests`.**
- **Checks are Shouldly,** written on the value checked: `result.ShouldBe(expected)`, never a plain
  xUnit `Assert`. Every test checks its result.
- **A simple fake is NSubstitute.** Its analyzers' findings are build errors
  (`src/tests/.editorconfig`). A fake that carries behaviour stays hand-written.
- **A long text is a snapshot:** `text.ShouldMatchApproved(b => b.NoDiff())`, kept beside its test
  as `<TestClass>.<TestMethod>.approved.txt`. Mermaid diagrams are checked this way. A new
  snapshot records what the code produces today: accept it as written (rename `.received.txt` to
  `.approved.txt`), never edit it to what the text ought to say. `.gitignore` keeps
  `.received.txt` out of every commit.
- **GitHub is a stand-in in a unit test.** A source that reads GitHub is tested against recorded
  responses kept beside the tests, so the translation is checked against what GitHub actually
  returns.

## Frontend tests

`npm test` in `src/frontend` runs Vitest over `src/**/*.test.ts`, each beside the file it tests.
Browser tests (Playwright, Chromium and Firefox) are added with the first bug a person's keyboard
or mouse can find and `tsc` and ESLint cannot, following KnowledgeNetwork-Code's rules for them:
every `/api` call stubbed, no sleeps, no test depending on another.

Checked in review.
