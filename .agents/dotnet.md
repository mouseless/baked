# .NET

Reusable as-is across .NET repos; general rules live in
[.agents/generic.md](generic.md).

## Build

- With `EnforceCodeStyleInBuild`/`TreatWarningsAsErrors`, any `.editorconfig`
  violation or compiler warning fails the build. `IDE0060` (unused parameter)
  escalated to error doesn't bite interface implementations; Roslyn exempts
  those automatically.
- The repo belongs to the user, so the agent never builds into the shared
  `obj/` and `bin/`: MSBuild sets timestamps on marker files there (`MSB3374`),
  which only a file's owner may do, and NUnit's engine walks every parent folder
  of a test DLL looking for extensions, crashing on the user's home, which the
  sandbox can't list. `.claude/settings.local.json` sets `UseArtifactsOutput`,
  `ArtifactsPath` (outside the user's home) and `DefaultItemExcludes` (`obj/**;
  bin/**`) for the agent's shell. If a build still hits `MSB3374`, check those
  are set before anything else.

## C# code style

Structure and design:

- One type per file; a tightly-coupled nested helper may share its owner's.
- File-scoped namespaces.
- Prefer polymorphic dispatch over a `switch` implementing per-type behaviour:
  the behaviour belongs in its own class. A `switch` that only *selects* between
  existing strategies or values is fine, as is a sequential parser walking a
  token stream.
- No `new SomeType(...)` in a constructor body unless it's a DTO or `record`;
  inject dependencies and wire them at the composition root. Resolve a cycle
  with a `Lazy<T>`-backed field through a shared registry, applied uniformly to
  every registry-sourced collaborator, so registration order is never a hazard.
- A type built at most once per key gets a plain constructor plus
  `public static GetOrCreate(...)` over a `static readonly` cache. C# has no
  private primary constructor, so dropping to a regular one is the only way to
  stop external code bypassing the cache.
- A type whose only external contract is one interface implements it explicitly
  (`string ISomething.Method(...)`), forwarding to a private method if its own
  internals need the logic. Drop an interface once nothing needs it
  polymorphically.
- Write small, single-purpose methods from the start. Prefer a private method
  over a local function closing over another method's locals.
- Give a sequential scanner instance fields only for state that must persist
  across separate calls; otherwise use locals.
- Avoid tuples and one-off DTOs for shuttling values: success/failure returns
  `bool` and mutates state; one meaningful value is returned directly; a
  secondary value uses `out`. At three or more, consolidate into a nested result
  record still returned via `out` from a `bool TryXxx(...)`.
- Fix a bug in the component that owns the knowledge, not with a heuristic where
  the symptom surfaced. Don't reach into a caller's shared state: take a
  parameter. Don't poke a returned object's fields to finish a job: pass the
  callee what it needs.
- A public extension method meant to be broadly discoverable can live in a
  shared root namespace, since C# namespace lookup already sees ancestor
  namespaces.
- When a review names a refactoring by its actual term (e.g. "Method Object",
  "Inappropriate Intimacy"), apply that exact technique. Restate in one sentence
  what it does and check the planned fix matches it, rather than a smaller
  substitute touching the same lines. A bracketed aside ("[name can be better]")
  is a detail, not a replacement for the technique.

Syntax and layout:

- `using` directives sorted alphabetically, no special-casing `System.*`;
  `using static` forms its own group below, after a blank line.
- Never write `private` (it's the default) but for a `private set`. Never write
  `sealed`.
- Break a long boolean with `&&`/`||` at the *end* of the line; a lone closing
  `)` gets its own line, like a closing `}`.
- Keep blank lines between statements minimal.
- Inheritance clause on a primary-constructor type: its own indented line when
  the parameter list is single-line, trailing the `)` when it already spans
  lines, even for a single parameter, and for `record` as for `class`. A type
  with no primary constructor keeps `: Base` on the declaration line.
- A call to a method with optional parameters passes them as named arguments
  (`service.Method("required", optional: "value")`). Up to 2 optional or named
  arguments stay on the call's line; with 3 or more, each goes on an indented
  line of its own.
- Expression-bodied **methods** (constructors included) put `=>` at the end of
  the signature and the expression on its own line below, however short.
  Expression-bodied **properties** keep `=>` and the expression inline. The
  signal is the parameter list: `()` → method, none → property.
- Every `static` member goes at the top of its class, above instance members.
- Extension methods use C# 14 `extension(Receiver name) { ... }` blocks, with no
  `static`/`this` on the members, in a static class suffixed `Extensions`. Use a
  second block when a different receiver name reads better for some members.
- Target-typed `new(...)` wherever the compiler can infer it. Not where the
  declared type is a base/interface, the target is `var`, or the `new(...)` is
  the receiver of a chained call.
- Don't pack a pattern match, a capture, a negation and a comparison into one
  condition. Split into straight-line guards, one fact each, and name a computed
  count rather than inlining its arithmetic.
- A literal carrying meaning beyond its face value (a delimiter, sentinel or
  syntax marker) gets a named constant. An error message or arbitrary test
  datum doesn't.
- Never use `!`. Use `?? throw new InvalidOperationException(...)` where an
  invariant guarantees non-null, so it fails loudly at the point of use. See
  <https://github.com/mouseless/learn-dotnet/blob/main/nullable-usage/README.md>.
- No comments in source, tests included, WHY-comments too. If code needs one,
  restructure instead. A fact worth keeping goes to
  [.tmp/PLAN.md](../.tmp/PLAN.md), the project's file or the architecture doc.
  The one kind allowed is a short separator heading a group of members in a long
  list (`// DATE AND TIME`), or a `#region` around such a group.

Naming (`.editorconfig` only marks these as suggestions, so they aren't
build-enforced):

- Private fields `_camelCase`, `static readonly` ones included; public ones
  `PascalCase`.
- A private `const` is `SCREAMING_CASE`; a public one `PascalCase`.
- `[Test]` method names are `Snake_case`: a plain sentence, first letter
  capitalised, underscores where spaces or punctuation would go
  (`Date_filter_formats_with_given_pattern`).

Tests and docs:

- Arrange-Act-Assert as three groups separated by blank lines, never a blank
  line *within* a group. Act is one line assigned to `var actual` for a value,
  or to `var action` for a delegate when it should throw.
- Shouldly, not NUnit's `Assert.That`. Assert a throw by chaining off the
  delegate: `action.ShouldThrow<T>().Message.ShouldBe(...)`, not the static
  `Should.Throw<T>(() => ...)`.
- When XML docs are required, ground each `<summary>` in the existing prose docs
  rather than inventing a description that can drift; use `<inheritdoc/>` for
  interface implementations; wrap `///` at 80 columns. A test project sets
  `<NoWarn>$(NoWarn);CS1591</NoWarn>` rather than turning off
  `GenerateDocumentationFile`, which would also silently drop `IDE0005`.
