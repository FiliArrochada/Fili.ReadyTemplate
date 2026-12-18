# Fili.ReadyTemplate

**Fili.ReadyTemplate** is a continuation of **ReadySET** (Ready-to-use Software Engineering
Templates), the set of HTML templates for software project documentation that Jason Robbins
published at readyset.tigris.org between 2003 and 2004. Tigris.org has since shut down and
ReadySET 0.9.3 was its last release. This repository keeps the templates available, brings the
pages up to current web standards, repairs the links that died with Tigris.org, revises the
template content to current practice and standards, presents them in more than one language, and
serves the result with GitHub Pages at `https://filiarrochada.github.io/Fili.ReadyTemplate/`.

The templates are Jason Robbins' work, revised here, under the ReadySET license (see below).
Fili.ReadyTemplate is maintained by this repository's owner and is not affiliated with or
endorsed by the ReadySET author.

## Layout

```
Directory.Build.props            shared block + this repo's settings (version, publisher)
Directory.Packages.props         Central Package Management: every package version lives here
Fili.ReadyTemplate.sln           classic solution; Solution Items and Pipelines folders
global.json                      the .NET 10 SDK line; `dotnet test` on Microsoft.Testing.Platform
docs/                            built.md (what exists), plan.md (what is left), decisions.md (why)

src/Fili.ReadyTemplate           the Blazor WebAssembly site (net10.0)
  wwwroot/templates              the templates: plain HTML, standalone, revised in 0.3.0
  wwwroot/docs                   FAQ, HOWTO-upgrade, recommended tools, release notes
  wwwroot/docs/readyset          the original ReadySET 0.9.0 to 0.9.3 release notes, kept as history
  wwwroot/content                fragments the shell renders, such as the 2004 project overview
  Resources/Strings*.resx        the shell's strings, English (default) and Portuguese
tst/Fili.ReadyTemplate.UnitTests xunit v3 tests over the catalog, the parser, the string tables and
                                 the content pages (links, anchors, footnotes, licence; Content/)
.github/workflows/pages.yml      tests, publishes and deploys the site to GitHub Pages
```

## How the site works

The Blazor app is a thin **shell** around static content. It renders the navigation bar, the
home page, the browse page and the language switch from its own string tables, and it fetches
each template or documentation page as a static file, strips that file's own navigation bar,
rebases its relative links, and shows the body inside the shell. The templates therefore stay
exactly what ReadySET meant them to be: self-contained HTML files that open, print and copy
without the site. Opened directly, `templates/proposal.html` renders with its own navigation bar;
opened through the site, that bar is replaced by the localized one.

**Language.** The culture is decided before .NET starts, in `wwwroot/js/app.js`: the stored
preference if there is one, else the first browser language the site has strings for, else
English. It is passed to `Blazor.start` so the runtime loads only that culture's satellite
assembly and ICU shard. Switching language stores the choice and reloads the page.

**Translated content.** A translation of a static page lives in a culture-named folder beside
the original: `templates/pt/proposal.html` translates `templates/proposal.html`, and
`docs/pt/faq.html` translates `docs/faq.html`. The shell tries the culture's copy first and falls
back to the English original with a notice. A translated template reaches the shared stylesheets
with `../css/`, so it also works as a standalone file when the `templates` folder is copied into
a project. Every template except the licence page has a European Portuguese copy.

**Adding a language.** Add `Resources/Strings.<code>.resx` with every key from `Strings.resx`,
add the code to `CultureService.Supported` and to the `supported` list in `wwwroot/js/app.js`,
and add a `Lang_<code>` display name to every string table. The unit tests fail until all four
agree.

## Building and running

```powershell
dotnet build Fili.ReadyTemplate.sln
dotnet test  Fili.ReadyTemplate.sln
dotnet run --project src/Fili.ReadyTemplate          # dev server; the URL is printed
dotnet publish src/Fili.ReadyTemplate -c Release -o publish   # the Pages artifact is publish/wwwroot
```

The WebAssembly build needs the `wasm-tools` workload once: `dotnet workload install wasm-tools`.
The dev server answers a missing path that has a file extension with a real 404 rather than
the app, so deep links such as `/templates/x.html` open the raw file locally; on GitHub Pages,
`404.html` is the app and any path works.

## Deployment

`.github/workflows/pages.yml` runs on every push to `main`: it tests, publishes, rewrites
`<base href>` to `/Fili.ReadyTemplate/`, copies `index.html` to `404.html` so deep links reach
the app, and deploys `publish/wwwroot` with `actions/deploy-pages`. The repository's Pages
source must be set to **GitHub Actions** (Settings, Pages) for the deploy step to succeed.

## Using the templates

Download the [zip of this repository](https://github.com/FiliArrochada/Fili.ReadyTemplate/archive/refs/heads/main.zip)
or clone it, copy `src/Fili.ReadyTemplate/wwwroot/templates` into your project, and edit the
pages with any HTML or text editor. Yellow TODO and TIP boxes are instructions to delete, text in
ALL CAPS is to be replaced, and example text carries a coloured rule on its right-hand edge. The
[FAQ](src/Fili.ReadyTemplate/wwwroot/docs/faq.html) explains the conventions;
`templates/css/inst.css` is where fonts, colours and the show/hide toggles are customised. Delete
the `<nav class="sitenav">` line at the top of a copied template; it is the site's, not yours.

## Release history

- **0.4.7** (2026-12-18): .NET packages updated to 10.0.16 for a security advisory, and a check
  that translations keep their original's element ids. See
  [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-4-7.html).
- **0.4.6** (2026-12-06): new privacy threat worksheet template with a European Portuguese copy,
  and five of the longest templates shortened. See
  [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-4-6.html).
- **0.4.5** (2026-12-06): new research synthesis, UI component inventory and OKR tracking
  templates, all with European Portuguese copies. See
  [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-4-5.html).
- **0.4.4** (2026-12-05): new opportunity assessment, system context and interview consent form
  templates, all with European Portuguese copies. See
  [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-4-4.html).
- **0.4.3** (2026-12-05): new content and UI copy style guide and usability test plan and
  findings templates, both with European Portuguese copies. See
  [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-4-3.html).
- **0.4.2** (2026-12-05): new changelog and pull request templates, a Markdown download of every
  template, and European Portuguese copies of every template except the licence. See
  [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-4-2.html).
- **0.4.1** (2026-12-05): a new operations runbook and on-call template, links to the runbook,
  privacy notice and traceability matrix from the pages that mention them, and European
  Portuguese copies of 34 templates. See
  [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-4-1.html).
- **0.4.0** (2026-12-05): new privacy notice and records of processing, and traceability matrix
  templates; a Security and compliance group on the browse page; European Portuguese copies of
  the seven templates newer than ReadySET. See
  [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-4-0.html).
- **0.3.3** (2026-12-05): a new accessibility statement and conformance report template, links
  from the existing templates to the newer ones, aligned DORA and decision record terms, and
  three glossary terms. See [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-3-3.html).
- **0.3.2** (2026-12-05): a new incident review and retrospective template, linked from the
  implementation notes and the methodology, two glossary terms, and the DORA metrics updated to
  the current five. See [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-3-2.html).
- **0.3.1** (2026-12-05): a new security policy and vulnerability disclosure template, linked
  from the security design, FAQ, methodology and summary pages, with two glossary terms.
  See [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-3-1.html).
- **0.3.0** (2026-12-05): the template content revised to current practice and standards
  (ISO/IEC/IEEE 29148, ISO/IEC 25010:2023, C4 and ADRs, OWASP ASVS 5.0, supply-chain security,
  WCAG 2.2, current EU regulation), new architecture decision record and threat model templates,
  the methodology page written out, more than thirty glossary terms, anchors broken since 2004
  repaired.
  See [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-3-0.html).
- **0.2.0** (2026-09-16): the Blazor WebAssembly shell, English and Portuguese, per-culture
  content folders with fallback, `src/` + `tst/` layout, unit tests, GitHub Actions deployment.
  See [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-2-0.html).
- **0.1.0** (2026-09-16): HTML5 pages, new stylesheets with dark mode, frames replaced by a
  browse page, dead links repaired, ReadySET Pro references removed.
  See [the release notes](src/Fili.ReadyTemplate/wwwroot/docs/release-notes-0-1-0.html).
- **ReadySET 0.9.0 to 0.9.3** (2003-2004): the original project's notes, under
  `wwwroot/docs/readyset/`.

## License

The templates are copyright 2003-2004 Jason Robbins and are distributed under the BSD-style
license in [`templates/readyset-license.html`](src/Fili.ReadyTemplate/wwwroot/templates/readyset-license.html).
That page is kept exactly as ReadySET shipped it, and it is also where the original project's
history, its author's contact details and the license FAQ live.

The license governs the templates under any name and cannot be dropped: copyright in a 2004
work runs for the author's lifetime plus seventy years, and the license is the only permission
anyone has to redistribute the templates at all. Its conditions are met here:

- Redistribution with or without modification is allowed, so the changes around and inside the
  templates are permitted. The 2026 revisions to the templates are offered under the same
  license, so a copied template carries one set of terms.
- Every template still ends with its copyright footnote and a link to the license, and the
  license file itself is unchanged, as the license requires. Only a project's own filled-in
  documents may hide the footnote, which `inst.css` explains how to do.
- The ReadySET name must not be used to endorse or promote a derived product, which is why the
  continuation carries its own name and says everywhere that the author has not endorsed it.

The site code in `src/` and `tst/`, apart from the templates under `wwwroot/templates`, is
FiliArrochada's, all rights reserved (see [`LICENSE`](LICENSE)), and is not covered by that license.
