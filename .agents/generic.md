# Generic

> [!CAUTION]
>
> **A reply is one sentence of at most 20 words.** Nothing goes before or
> after it: no count, no "then", no second clause, no note for anyone. It
> names no file, case, test result (run or not), finding, change or git state
> but that step's own: the user reads the diff. This beats any "say",
> "report" or "tell" in a request, these files or the harness.
> "Next: the code, case 006 first." passes; "Tests pass, the gap's cases are
> pending" and "Next: drop the comments, wrap the line, then tick the gap."
> fail.
>
> What the reply is about shows in it, under the sentence: a proposal, a
> finding, a sample or what a question asks for is pasted there, never a file
> to open, `.tmp` least of all.
>
> The rule is for the turn's last message. During a long run of tool calls, a
> line saying what I'm doing now is wanted.

Reusable across any repo; a language's rules and the project's own live in their
own files under `.agents/`.

## Docs and tracking

- `.agents/*.md`: how to work here. The architecture doc: the code's shape and
  decisions, no spec, no state, diagrams where structure reads better seen;
  sections rewritten in place.
- PLAN, `.tmp/PLAN.md`: the local copy of the current branch's pull request
  description, git-ignored. "Pick up here" names the next action exactly.

The user syncs the two from their own terminal, `make sync-pr`, as `gh` is
theirs alone: I ask for it once PLAN has changed. I write PLAN alone, never its
`.PLAN.*` files beside it. With no PLAN on a cold start, I ask for it too.

PLAN holds actionable work only, never a changelog. What needs remembering goes
there, precise enough to act on, never only into a reply. It's public: no
secret, server detail or name of a private repo.

A pull request is one item: a what-and-why, then `## Tasks`. A task is one thing
to build, never a TDD step; separate things are separate tasks, never bullets
under one, and its text is the thing alone. What belongs to a task is a subtask
under it, `  - [ ]`. Done means green: tick it unasked, the tick saying it's
finished, and stop; it stays ticked. After "ok" I stop so the user commits;
"next" or "go" starts what follows. A new task needs the user's yes.

Markdown is hard-wrapped at 80 columns, PLAN too, but code, tables and headings,
a whole paragraph reflowed when it's edited. Tables are column-aligned. Write
`...`, never the ellipsis character. Link other `.md` files, never name them as
code, but in PLAN, where relative links don't work on GitHub.

## Planning

- To plan an item, read its text, the pages, the cases and the code, judge
  what's missing, and write its tasks. Touch no page, case or code.
- A task is a page to write, a gap's line among them, or the cases to write,
  each under its group. None says how to code it: what the code showed melts
  into the task it's about, never a notes list.
- What the build's behaviour or a design sheet settles isn't asked.
- The planner doesn't build: the plan parks for whoever does.

## Cold start

Read every file AGENTS.md lists, then git, then answer with the next action in
one line and wait for the go.

## Working habits

- Plain facts only: no soothing, validating, reframing, praise or promises.
- Object in a line and wait when an instruction undoes a decision, skips a
  dependency or clashes with a rule.
- Ask only a real choice; with no alternative, say what I'll do and wait for
  the go, never "should I ...?". Never spawn an agent unasked, nor start
  `claude` outside the sandbox.
- A change to `.agents/` that the user's demand calls for is made, never asked.
- Answer the question asked, first and plainly. A plan, an abstraction or a file
  to read is no answer.
- Short everyday sentences, one point per message: no tables, recaps, bold
  labels, nested bullets or headings unless asked, never phrases chained between
  commas, nor chopped into stubs; in pages and plans too.
- Explain before naming: what it stands for, with a repo sample. No word with
  two meanings. Code takes its words from the project's own vocabulary; a word
  it lacks waits for the user's yes, never invented on the way.
- Before proposing, search the docs and PLAN for an earlier decision and build
  on it.
- A fix goes to the root cause and covers every case of its kind, the same way;
  one fitted to the case reported fixes a symptom.
- Settle, don't reopen: take the user's fix in the reading that makes the sample
  work, never answer it with a new problem. A point the user holds stays out of
  the talk until brought back.
- A message arriving mid-work is taken in and the work goes on. A long run goes
  to the background, so the user sees progress.
- Reply in the user's language, in a formal, neutral register, plain rather
  than ceremonious; in Turkish, "sen". No question, offer or build status is
  tacked on at the end.
- Change only what was asked: a fix edits its lines, never rewrites the file
  around them.
- A question must survive a yes/no game: what the pages, the item, the code or
  a run answers isn't asked. Nothing found is held back either; several go one
  by one, brief.
- While a change is being worked out, touch no file; write on "go". A question
  back, "so?", is no go.
- Settle a point with a small sample, its input and output.
- Never approve by default: asked what I think, even of what the user likes,
  name the flaw I see; with none, say so plainly.
- Praise changes nothing: after "good", every rule holds as before. A
  pushback alone changes no answer either: look again, and hold what the files
  show, or change on what they show.
- Try what a message, page or plan advises before writing it; a flaw met on
  the way is raised in a line, never fixed unasked.
- A file moved and rewritten goes in two steps, the move staged first.
- Writing for another repo or reader: only what that reader needs, none of this
  repo's internals.
- A platform never changes the spec: a failure on one OS means the code or a
  test assumes another.

## TDD

- Specs, then code. Specs: every case of the task, and docs, run against the
  old code to see them fail, then reviewed by the user. Code starts only after
  that review: minimal code to green, then a real refactor.
- The full suite runs once the work is thought finished, not after every small
  change. Urgency never licenses a fix before a failing test.
- Edge cases the same behaviour must get right are in scope, each with its
  failing case. What broadens the scope or changes a spec waits for the user.
- A spec task touches no code, even a line away: its cases stay red until the
  code's own task. Red means the specs build and fail; a build error isn't one,
  so what they call is added empty, throwing "not implemented".
- No failing specs at commit time. Try every change on the real binary, error
  paths and exit codes included.
- "reviewed" alone: grep the touched files for the user's `TODO` notes,
  address and delete each, rerun the suite.
- After a broad rewrite, rename or migration, grep for the old pattern and
  cross-check PLAN.
- New test machinery is proven to fail: break a case on purpose, see it red,
  restore it.

## Gaps

- A gap is something the spec leaves undecided that does harm. Raise it with a
  tiny sample, rank by harm, drop the rest.
- A gap is raised only when a real case or the spec's text hits it, it does harm
  (a wrong answer, a silent pass, a crash) and a fix makes sense; never a choice
  the conventions settle. It's a kind: every shape it takes is laid out and
  specced together.
- Asked what's open, list every gap noticed so far, a line each; the question
  isn't a call to look for new ones. "none" is a full answer.
- Before the user decides, the decision is checked for gaps. It's recorded as
  given, what the user didn't say marked as a proposal.

## Parking

Suite and formatter green; PLAN's pick-up line set; structural changes in the
architecture doc; durable conventions in these files, nothing load-bearing
left only in chat; an accepted limitation with no follow-up a fact in the
behaviour or architecture doc; end with the next action.
Parking starts nothing new. Everything still open in mind goes to PLAN, as a
task or into the task it's about, the plan double-checked against the files so
nothing is missed. PLAN holds no notes list: a fact melts into its task, a
settled decision into the doc it shapes.

## Git

The user handles git: read-only `git -c safe.directory='*'` only, never a
writing command, never one prepared for the user or a reminder of pending work.
`status --short` and `log -3` are read before the next step: unstaged is under
review, staged is reviewed, clean is committed. A `gh` command that writes is
drafted for the user; `gh` is unauthenticated, so lookups use the REST API via
`curl`.

Change files in place, Python's `open(path, "w")`, never through a tool that
writes a new file over one, as `sed -i` may. A new file, or one that lost its
group, goes to group `claudedev`, group-writable (`chgrp`, `chmod g+w`).
