# Dependency reporting rules

## Meaning of `released-dependencies`

In this repository, `released-dependencies` means packages used by the application's
functional features, including required startup/code generation and user-facing
assets. This is a usage-based reporting category, not the literal npm
`dependencies` field and not an inventory of everything physically shipped.

Apply this meaning whenever the user requests `released-dependencies`, regardless
of whether a reporting script with that name exists.

Exclude test/mock/benchmark packages, lint/type-checking tools, build-only parsers,
bundlers, packaging tools, and environment/launcher utilities. In particular,
exclude Playwright even though it is declared in `dependencies`, and include Vue
even though it is declared in `devDependencies`.

The default scope is direct declarations in the UI/Docs package manifests and
.NET project references, plus the explicit Pkcs transitive pin listed below.
Do not call this a complete transitive dependency inventory. Include the full
transitive graph only when the user explicitly requests it, and report its scope
separately.

## Reviewed application-use packages

These names establish the reviewed classification. Read versions from the current
repository; do not assume versions from conversation history.

UI:

- @nuxtjs/i18n
- @primeuix/themes
- async-mutex
- buffer
- primeicons
- primevue
- vue

Docs:

- @pinia/nuxt
- mermaid

.NET:

- FluentNHibernate
- Humanizer.Core
- KdlSharp
- Microsoft.AspNetCore.Authentication.JwtBearer
- Microsoft.AspNetCore.Mvc.NewtonsoftJson
- Microsoft.CodeAnalysis.CSharp
- Microsoft.Data.Sqlite.Core
- Microsoft.Extensions.Caching.Abstractions
- Microsoft.Extensions.Configuration.Abstractions
- Microsoft.Extensions.Configuration.Binder
- Microsoft.Extensions.FileProviders.Abstractions
- Microsoft.Extensions.Localization.Abstractions
- Microsoft.Extensions.Logging.Abstractions
- MySql.Data
- Newtonsoft.Json
- NHibernate
- NHibernate.Extensions.Sqlite
- Npgsql
- Oracle.ManagedDataAccess.Core
- Spectre.Console
- SQLitePCLRaw.bundle_e_sqlite3
- Swashbuckle.AspNetCore
- Swashbuckle.AspNetCore.Annotations
- System.IdentityModel.Tokens.Jwt
- System.Security.Cryptography.Pkcs (explicit transitive version pin)

Microsoft.CodeAnalysis.CSharp is included because Baked uses it for its code
generation mechanism. Database and Swagger packages count as application-use
packages even when the corresponding feature is optional.

## Producing reports

- For "updated released-dependencies", filter the library-upgrade tables in
  `unreleased.md` using this classification. Show only changed or newly added
  application-use packages. Use `Packet | Old version | New version` columns.
- For "all released-dependencies", read the current manifests/project references
  and include unchanged application-use packages too. Use `Packet | Version`.
- Group output by UI, Docs, and .NET. Identify the Pkcs transitive pin explicitly.
- Check reported new versions against current declarations. If `unreleased.md`
  disagrees with them, explain the discrepancy instead of silently altering it.
  If a requested old version is unavailable, report that fact rather than guess.
- Do not remove packages from a filtered upgrade report merely because they are
  absent from a different worktree or branch. Use the requested project's state.
- Reassess classification when packages are added, removed, or their actual use
  changes. Inspect source imports, project references, scripts, and deployment
  configuration. List uncertain packages separately with the reason; do not
  silently classify every new `dependencies` entry as application-use.
- A reporting request alone does not authorize changing manifests, moving
  packages between dependency sections, editing `unreleased.md`, or commit/push.
