# Fili.ReadyTemplate — decisions and questions

Every decision cites the owner's own words, with the date they said them. A recommendation the
owner has not confirmed is a question, never a decision. Numbers run across the whole repo and are
never reused; a decision is superseded, never edited away.

Workspace-wide decisions that also bind this repo are in the workspace instructions and are not
repeated here: the publisher id, the licences (the site code all rights reserved; the templates
stay under the ReadySET licence they came with), Central Package Management, and the .NET 10 SDK
line in `global.json`.

## Decisions

The owner's words before 2026-12-18 were not found. Checked:
- the repo's docs and the bodies of all 102 commits, which quote no owner words;
- MemPalace (searches for ReadyTemplate and ReadySET decisions, the Blazor shell, the Portuguese
  translation and the roadmap), whose hits are agents' summaries of the 2026-09-16/17 sessions;
- those sessions' transcripts, which are no longer on disk.

The founding choices are listed below as choices made without the owner.

| # | Decision | Owner's words | Date | Status |
|---|---|---|---|---|
| D1 | Copy ReadySET's words-of-wisdom pages from the Internet Archive into the site, and point the templates at the copies so an archive outage no longer breaks them; released as 0.5.0. The plan is in [plan.md](plan.md), Next. | "plan copy into repo"; on the plan's version question: "0.5.0" | 2026-12-18 | in force, not started (waits on the Internet Archive) |
| D2 | Fix the Microsoft.Extensions.Validation advisory (GHSA-rqwp-67g9-2w53) by moving the ASP.NET Core and Extensions packages to 10.0.16, and ship it as release 0.4.7. | "yes, bump the packages and release 0.4.7" | 2026-12-18 | done (0.4.7) |

## Open questions

| # | Question | Options, and the recommendation | Asked |
|---|---|---|---|
| Q1 | Who reads the Portuguese copies, and do they stay published, marked unread, until then? | (a) the owner or someone they ask reads them, and they stay published with the "not yet read by a native speaker" notice meanwhile; (b) hide them until read; recommended (a), since the notice is in every release note and the guard tests keep their structure right. | by 2026-12-05 (0.4.0 release notes) |
| Q2 | If the FAQ's mail-archive link (`.../servlets/SummarizeList?listName=dev`) still gives a 404 once the Internet Archive is back, replace it or drop it? | (a) link the archive's list of captures for `readyset.tigris.org/servlets/*`; (b) drop the link and keep the sentence that the list closed with Tigris.org; recommended (b) if no capture of the list exists, since a link to an empty search misleads. | 2026-12-18 |

An answered question becomes a decision and its row says `answered by D<n>`.

## Choices made without the owner

Choices an agent made that the owner never voiced, kept so the owner can confirm or reverse them.

| # | Choice | Made by, when | Status |
|---|---|---|---|
| C1 | The templates stay standalone HTML files that open, print and copy without the site; the shell strips their `sitenav` and rebases their links at render time and never needs them to change. | Blazor shell commit (1b8867b), 2026-10-22 | open |
| C2 | The site is a Blazor WebAssembly shell with `.resx` localization through `IStringLocalizer`. The culture is fixed before .NET starts, and a language switch reloads. A MemPalace summary of the 2026-09-17 session says the owner asked for Blazor, but the words are not on record. | Blazor shell commit (1b8867b), 2026-10-22 | open |
| C3 | European Portuguese is the second language. Translated pages live in a culture folder beside the original (`templates/pt/x.html`), with fallback to English and a notice. | Blazor shell commit (1b8867b), 2026-10-22; copies in 0.4.0 to 0.4.6 | open |
| C4 | The 2026 revisions to the templates are offered under the ReadySET licence with no separate notice, so a copied template carries one set of terms. | 0.3.0 release (78fc8d0), 2026-12-05 | open |
| C5 | The words-of-wisdom links that died with Tigris.org point at the Internet Archive's 2006 captures, and templates without a captured page point at the archive's index. | Link repair commit (ff37cb2), 2026-09-16; 0.4.2 release (e1cf537) | open; to be replaced by D1 |
| C6 | External links are checked weekly and on demand, not on push, so a slow or blocking site never holds up a deploy; 401/403/429 are reported, not failed. | Link check commit (b10ca15), 2026-12-05 | open |
| C7 | The Markdown copies are generated at deploy and exist only on the published site, never committed. | Markdown export commit (63ed235), 2026-12-05 | open |
| C8 | Release notes are pages of the site (`wwwroot/docs/release-notes-*.html`), in the shape of ReadySET's own, not files under `docs/versions/`. | 0.1.0 notes (b364017), 2026-09-16 | open |
