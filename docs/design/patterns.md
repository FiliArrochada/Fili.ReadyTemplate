# Design patterns in Fili.ReadyTemplate

Status: built, 2026-12-25 (the map of the existing code; no pattern proposed and nothing to fix).

Each feature, named as [built.md](../built.md) names it, the force that calls for structure, and
the pattern chosen, or "none" with the reason. The shell is small and most of the site is static
content, so most rows say "none": no feature has a second variant in use or planned
([plan.md](../plan.md)), and a pattern without that force would be speculative.

| Feature | Force (why it needs structure) | Pattern | Where (types) | Status |
|---|---|---|---|---|
| Home, browse and navigation | Templates nest (a template has its own sub-templates, to any depth) inside activity groups and sequence steps, and the browse page shows a template and its children the same way at every level. | Composite: a node holds a template and its child nodes; the view renders a node, then itself for each child | `TemplateNode`, `ActivityGroup`, `SequenceStep`, `Components/TemplateNodeView.razor` | in place |
| Content viewer | Templates are standalone HTML pages that must keep working when copied out (C1), but the shell shows them inside its own layout: their `sitenav` must go and their relative links must be rebased (the `<base href>` trap in AGENTS.md). | Adapter: the parser turns a standalone page into shell content without the page changing | `ContentParser.Parse`, `ContentParser.RebaseLinks`, `ContentPage` | in place |
| Translated content with fallback | A page may come from one of several places, tried in order (the culture's copy, then the English original), and the viewer must say when it fell back. | Chain of Responsibility, in its simplest form: an ordered list of candidate paths, each tried until one answers | `ContentPaths.Candidates`, `ContentLoader.LoadAsync` | in place |
| Missing pages | GitHub Pages answers a missing file with the app itself, not a 404. | none: one marker check (`ContentParser.IsSpaFallback`) inside the chain above | `ContentParser.SpaMarker` | n/a |
| Language | The culture must be fixed before .NET starts, so the choice lives in browser storage and a switch reloads the page, which is JavaScript the components should not call directly. | Facade over the JS interop and navigation | `CultureService` | in place |
| Shell text | Every visible string comes in two languages. | none: the platform's `IStringLocalizer<Strings>` over `.resx`; a second mechanism would duplicate it | `Resources/Strings*.resx`, `Strings` | n/a |
| Service wiring | `HttpClient`, the culture and the loader have lifetimes; the catalogue is built once. | none hand-written: .NET DI is the factory and the singleton (`AddScoped`, `AddSingleton`) | `Program.cs` | n/a |
| The template set | One fixed list of templates with their string keys, used by the browse page and the tests. | none: static records; the list changes only with the content | `TemplateCatalog`, `TemplateInfo` | n/a |
| Markdown copy of each template | Convert the templates' own HTML vocabulary (question lists, key-value tables, TODO/TIP boxes) to Markdown at deploy. | none: a recursive walk with a switch on the element name. The vocabulary is closed (the templates' own) and has one output, so a Visitor would add types without a second variant | `MarkdownExport.Convert`, `build/export-markdown.cs` | n/a |
| Content guards | The same rules must run in the unit tests and in the content script, so they cannot drift apart. | none beyond shared source: one file compiled by both (`#:include`); each rule is a method yielding problems, and a rule registry would add indirection for about ten rules that change together | `ContentRules`, `ContentGuardTests`, `.claude/scripts/check-content.cs` | n/a |
| External link check | Classify an HTTP answer as OK, blocked or dead, with an exception for Internet Archive outages (D15), shared by the script and its tests. | none: one pure function per input (`ForStatus`, `ForFailure`); a new verdict is one more arm | `LinkVerdicts`, `build/check-external-links.cs` | n/a |
| Deploy to GitHub Pages | Test, publish, export Markdown, rewrite `<base href>`, deploy, in that order. | none: a linear workflow of steps | `.github/workflows/` | n/a |
| Template revision workflow | Several specialist passes over the same pages, then a trimmer, an editor-in-chief and quality gates, each consuming the last one's output. | Pipeline, with the content checker as its final gate | `.claude/commands/revise-templates.md`, `.claude/scripts/check-content.cs` | in place |
