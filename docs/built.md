# What Fili.ReadyTemplate does today

What exists, area by area. Planned work is in [plan.md](plan.md); the reasons are in
[decisions.md](decisions.md). ✅ built, tested and run where it must run · ⚠️ built, but not
tested or not run where it must run (say which) · 🔶 simulated · ⬜ not built (only while a row
explains a limit).

"Where it must run" is the published site, `https://filiarrochada.github.io/Fili.ReadyTemplate/`,
and a template copied out of it into someone's project. The tests run on every build and gate
every deploy (`pages.yml` runs `dotnet test` before publishing).

## Templates

| | Feature | What it does | Code | Checked by | Since |
|---|---|---|---|---|---|
| ✅ | The template set | 65 standalone HTML pages (ReadySET 0.9.3's set plus newer ones), grouped by activity: planning, requirements, design, security and compliance, implementation, deployment, operations, continuous or final. Each opens, prints and copies without the site. | `src/Fili.ReadyTemplate/wwwroot/templates/` | `ContentGuardTests`, `TemplateCatalogTests`; served live (0.4.7 checked 2026-12-18) | 0.1.0; content revised 0.3.0, 0.4.x added pages |
| ✅ | Content revised to current practice | ISO/IEC/IEEE 29148, ISO/IEC 25010:2023, C4 and ADRs, OWASP ASVS 5.0, supply-chain security, WCAG 2.2, current EU regulation; more than thirty glossary terms; anchors broken since 2004 repaired. | `wwwroot/templates/` | `ContentGuardTests.Links_and_anchors_resolve`; the `/revise-templates` quality gates | 0.3.0 |
| ✅ | Templates newer than ReadySET | ADR, threat model, traceability, postmortem, security policy, privacy notice and records of processing, accessibility statement, runbook, changelog, pull request, content style, usability test, opportunity assessment, system context, interview consent, research synthesis, UI inventory, OKR tracking, privacy threat worksheet. | `wwwroot/templates/` | as the set | 0.3.0 to 0.4.6 |
| ✅ | Licence and attribution kept | The licence page's body is byte-identical to 2004; every template except the licence page keeps the ReadySET copyright footnote; every page that names the project says the ReadySET author has not endorsed it. | `wwwroot/templates/readyset-license.html` | `ContentGuardTests.Licence_body_is_the_2004_original`, `Every_template_keeps_the_ReadySET_copyright_footnote` | 0.1.0 |
| ⚠️ | Portuguese copies | A European Portuguese copy of every template except the licence page, written for its own folder so it also works copied out, and of the site's help pages: the FAQ, the upgrade how-to and the recommended tools (C9). Release notes stay English. **Not yet read by a native speaker.** | `wwwroot/templates/pt/`, `wwwroot/docs/pt/` | `ContentGuardTests.Translations_keep_the_ids_of_their_original`, links and encoding rules; help pages viewed locally on 2026-12-22 | 0.4.0 to 0.4.6; help pages unreleased |
| ✅ | Markdown copy of each template | The deploy writes `x.md` beside every template (`pt/` included), with relative links made absolute, so a downloaded file still works. | `build/export-markdown.cs`, `tst/.../Content/MarkdownExport.cs` | `MarkdownExportTests`; the deploy checks `plan.md` and `pt/plan.md` exist | 0.4.2 |

**Limits:**
- The words-of-wisdom boxes link to ReadySET's 2006 advice pages on the Internet Archive, not to
  copies in this repo (D15); most of those pages are ReadySET's unfilled stub. Templates newer than ReadySET point at the archive's index, since the
  archive has no page for them. So do the review meeting checklists, test case format and use
  case format, whose pages the archive never captured.
- The Markdown copies exist only on the published site, not in the repository, so the viewer's
  download link is a 404 under `dotnet run`.

## Site shell

| | Feature | What it does | Code | Checked by | Since |
|---|---|---|---|---|---|
| ⚠️ | Home, browse and navigation | A localized layout with the version, the home page (notice, quick links, link to the current release notes) and the browse page grouped by activity, with the recommended sequence. | `src/Fili.ReadyTemplate/Layout/`, `Pages/Home.razor`, `Pages/Browse.razor`, `Services/TemplateCatalog.cs` | `TemplateCatalogTests`, `ResourceTests`; no recorded browser run on the live site | 0.2.0 |
| ⚠️ | Content viewer | Fetches a template or doc as a static file, strips its own `sitenav`, rebases its relative links against the file actually loaded, and offers the Markdown copy. | `Pages/ContentView.razor`, `Services/ContentLoader.cs`, `Services/ContentParser.cs` | `ContentParserTests`; no recorded browser run on the live site | 0.2.0 |
| ⚠️ | Missing pages | Recognises GitHub Pages' `404.html` (the app itself, by `id="app"`) as "not found" and shows its own page. | `ContentParser.SpaMarker`, `Pages/NotFoundContent.razor` | `ContentParserTests.The_host_page_is_recognised_as_a_missing_file`; no recorded browser run | 0.2.0 |
| ⚠️ | Language | English or Portuguese, fixed before .NET starts (stored choice, else the browser's language, else English); switching stores the choice and reloads. All shell text comes from the string tables. | `wwwroot/js/app.js`, `Services/CultureService.cs`, `Resources/Strings*.resx` | `ResourceTests`, `ContentPathsTests.The_bootstrap_script_and_the_service_agree_on_the_supported_cultures`; no recorded browser run | 0.2.0 |
| ⚠️ | Translated content with fallback | Loads `pt/x.html` beside `x.html` when the culture is Portuguese, else the English original with a notice; the licence page is never looked for in a culture folder. | `Services/ContentPaths.cs`, `Services/ContentLoader.cs` | `ContentPathsTests`, `ContentParserTests`; no recorded browser run | 0.2.0 |

## Publishing and checks

| | Feature | What it does | Code | Checked by | Since |
|---|---|---|---|---|---|
| ✅ | Deploy to GitHub Pages | On every push to `main`: tests, publishes, exports Markdown, rewrites `<base href>` to `/Fili.ReadyTemplate/`, copies `index.html` to `404.html`, deploys. The repository's Pages source is "GitHub Actions". | `.github/workflows/pages.yml` | Run on `d9e729c` succeeded and the live site served 0.4.7 (2026-12-18) | 0.2.0 |
| ✅ | Content guards | Links and anchors resolve with exact case; ids unique; translations keep their original's ids; LF UTF-8 without double-encoded text; one `sitenav` per page; footnotes; licence hash. | `tst/.../Content/ContentGuardTests.cs`, `Content/ContentRules.cs` | the tests themselves, on every build and deploy | 0.3.1; translation ids 0.4.7 |
| ✅ | External link check | Weekly and on demand; dead links (404, 410, 5xx, unreachable) fail the run, 401/403/429 are listed as blocked, and so is an Internet Archive outage (5xx or no answer from the archive; D15). Skips the ReadySET archive and the licence page. | `build/check-external-links.cs`, `.github/workflows/links.yml`, `tst/.../Content/LinkVerdicts.cs` | `LinkVerdictsTests`; run by hand on 2026-12-22, after the FAQ dropped its mail-archive link (D16): 123 checked, 0 dead, 11 blocked (10 archive outage, one 403) | 0.4.2; outage rule and D16 unreleased |
| ✅ | Template revision workflow | `/revise-templates`: specialist editors, a trimmer, an editor-in-chief and quality gates, backed by a content checker that compiles the same rules as the tests. | `.claude/commands/revise-templates.md`, `.claude/scripts/check-content.cs` | used for 0.3.0 to 0.4.6 | 0.3.0 |

## Release notes

Each release has a page in the site, `src/Fili.ReadyTemplate/wwwroot/docs/release-notes-<x>-<y>-<z>.html`
(0.1.0 to 0.4.7), linked from the layout and the home page, and a line in the README's release
history. ReadySET's own 0.9.0 to 0.9.3 notes are kept as history in `wwwroot/docs/readyset/`. They
stay in the site, not in `docs/versions/`, because they are published content that readers of the
site follow.
