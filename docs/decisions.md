# Fili.ReadyTemplate — decisions and questions

Every decision cites the owner's own words, with the date they said them. A recommendation the
owner has not confirmed is a question, never a decision. Numbers run across the whole repo and are
never reused; a decision is superseded, never edited away.

Workspace-wide decisions that also bind this repo are in the workspace instructions and are not
repeated here: the publisher id, the licences (the site code all rights reserved; the templates
stay under the ReadySET licence they came with), Central Package Management, and the .NET 10 SDK
line in `global.json`.

## Decisions

The owner's words are on record from 2026-12-04 on, in the session transcripts (D3 to D16 quote
the owner's typed messages and question-dialog answers). Nothing earlier was found. Checked:
- the repo's docs and the bodies of all 102 commits, which quote no owner words;
- MemPalace (searches for ReadyTemplate and ReadySET decisions, the Blazor shell, the Portuguese
  translation and the roadmap), whose hits are agents' summaries of the 2026-09-16/17 sessions;
- those sessions' transcripts, which are no longer on disk.

So the founding choices of September and October are listed below as choices made without the
owner.

| # | Decision | Owner's words | Date | Status |
|---|---|---|---|---|
| D1 | Copy ReadySET's words-of-wisdom pages from the Internet Archive into the site, and point the templates at the copies so an archive outage no longer breaks them; released as 0.5.0. The plan is in [plan.md](plan.md), Next. | "plan copy into repo"; on the plan's version question: "0.5.0" | 2026-12-18 | superseded by D15 |
| D2 | Fix the Microsoft.Extensions.Validation advisory (GHSA-rqwp-67g9-2w53) by moving the ASP.NET Core and Extensions packages to 10.0.16, and ship it as release 0.4.7. | "yes, bump the packages and release 0.4.7" | 2026-12-18 | done (0.4.7) |
| D3 | Bring the templates up to current standards and propose improvements for later, with several independent reviewer personas working in parallel. | "I want you to use up to 10 subagents, if you see fit, with independent and relevant personas, that can improve that software creation documentation to better standards up to date, and propose improvements for the future" | 2026-12-04 | done (0.3.0); the proposals became the plan |
| D4 | Keep the revision brief as a file in the repo (`.claude/commands/revise-templates.md`) for the owner to validate, fix it and its content checker after a review, and write the checker in C# (`.claude/scripts/check-content.cs`). | "create a prompt on file for revision"; "create a prompt on a file for my validation"; ". Fix the prompt and checker"; asked whether to rewrite the Python checker in C#: "convert it" | 2026-12-04 | done |
| D5 | The 2026 revisions carry no second notice beside the ReadySET copyright footnote. Confirms C4. | asked whether the revised pages should carry a second notice for the new material: "No extra notice (Recommended)" | 2026-12-05 | in force |
| D6 | `risks.html`, which never had the ReadySET copyright footnote, gets it. | asked whether it should get one: "Add it (Recommended)" | 2026-12-05 | done |
| D7 | The 2004 archive `src/ReadySET-0-9-3.zip` is not committed; the licence check keeps only its hash. | "Keep it out, hash only (Recommended)" | 2026-12-05 | in force (the zip is in `.gitignore`) |
| D8 | New templates, each started on the owner's word: ADR and threat model (in 0.3.0, written in English), security policy, postmortem, accessibility statement, privacy notice, changelog. | on whether `adr.html` and `threat-model.html` join the 0.3.0 notes: "join to 0.3.0, continue in en"; "yes, start the security policy template"; "start the postmortem template next"; "yes, use the index and start accessibility"; on the privacy run and four follow-ups: "do all"; "do 1 to 4, then the changelog" | 2026-12-05 | done (0.3.0 to 0.4.2) |
| D9 | A "Security and compliance" group on the browse page, gathering the threat model, security policy, accessibility statement, legal page and privacy notice. | offered as a change to the catalog's grouping that "needs your decision", among four follow-ups: "do all" | 2026-12-05 | done (0.4.0) |
| D10 | The words-of-wisdom box of a template newer than ReadySET links to the Internet Archive's index of ReadySET, the same for every such template, `threat-model.html` included. Partly confirms C5. | asked which archive page those boxes should link to, with the index suggested: "yes, use the index and start accessibility" | 2026-12-05 | in force; to be replaced by D1 |
| D11 | Portuguese copies of the templates, the newer ones included, translated by Copilot while Claude carries on with the main work. Partly confirms C3. | on Portuguese copies of the five new templates, among four follow-ups: "do all"; "release 0.4.1, have the translation be done by copilot, and you continue the main work" | 2026-12-05 | done (every template but the licence page); see Q1 |
| D12 | Text work on the templates goes to Copilot; Claude does the code changes. | "handoff, this work burns too many tokens, offload all text work to copilot and focus claude on code changes only" | 2026-12-06 | in force |
| D13 | Releases cut on the owner's word: 0.3.1, 0.3.2, 0.3.3, 0.4.0, 0.4.1, 0.4.2. | "release as 0.3.1"; "release as 0.3.2"; "release as 0.3.3"; "release as 0.4.0"; "release 0.4.1, …"; "do 1 and 3, then release 0.4.2" | 2026-12-05 | done |
| D14 | The Portuguese copies stay published, with the "not yet read by a native speaker" notice, until the owner or someone they ask reads them. Answers Q1. | picked in a question dialog, on Q1: "Stay published" | 2026-12-22 | in force; the reading waits on the owner |
| D15 | Keep the words-of-wisdom links to the Internet Archive instead of copying the pages, and have the weekly check report an archive outage (5xx or no answer) as blocked, not dead. Answers Q3; supersedes D1. | picked in a question dialog, on Q3: "Keep links, outage = blocked" | 2026-12-22 | done (`LinkVerdicts.cs`, unreleased) |
| D16 | Drop the FAQ's link to the ReadySET mail archive and keep only the sentence that the developers' list closed with Tigris.org, since the archive holds the list's index but not its messages. Answers Q2. | picked in a question dialog, on Q2: "Drop the link" | 2026-12-22 | done (`docs/faq.html`, unreleased) |

## Open questions

| # | Question | Options, and the recommendation | Asked |
|---|---|---|---|
| Q1 | Answered by D14. Who reads the Portuguese copies, and do they stay published, marked unread, until then? | (a) the owner or someone they ask reads them, and they stay published with the "not yet read by a native speaker" notice meanwhile; (b) hide them until read; recommended (a), since the notice is in every release note and the guard tests keep their structure right. | by 2026-12-05 (0.4.0 release notes) |
| Q2 | Answered by D16. If the FAQ's mail-archive link (`.../servlets/SummarizeList?listName=dev`) still gives a 404 once the Internet Archive is back, replace it or drop it? | (a) link the archive's list of captures for `readyset.tigris.org/servlets/*`; (b) drop the link and keep the sentence that the list closed with Tigris.org; recommended (b) if no capture of the list exists, since a link to an empty search misleads. Checked on 2026-12-22 with the archive's search API: the only capture of the linked page (2017) is a redirect to a 404. The list's topic index on Tigris.org's newer forum pages (`ds/viewForumSummary.do?dsForumId=1039`, `dev@readyset.tigris.org`) has a 2009 capture listing 25 subjects, but none of the three messages tried was captured, so there is nothing to search. That adds (c): link that topic index as "the list's last subjects". Recommended (b) still: neither (a) nor (c) leads to an answer. | 2026-12-18 |
| Q3 | Answered by D15. The archive's words-of-wisdom pages turned out to be almost empty, and they carry no licence. Of the 19 captures fetched on 2026-12-22 (the index and 18 pages), 17 pages are ReadySET's unfilled stub ("INSTRUCTIONS", "HEADLINE", "BODY OF ADVICE", a link to recommended books) and only `features.html` holds real advice. They were pages of the project's website, not part of the 2004 ReadySET archive whose licence the templates carry, and their only notice is the host's footer. Copy them anyway (D1), or change course? | (a) copy them as D1 says, relying on the ReadySET licence; (b) drop the words-of-wisdom boxes and links from the templates, since they lead to empty pages; (c) keep the archive links and have the weekly check report an archive outage (5xx, timeout on `web.archive.org`) as blocked rather than dead; recommended (c) now, which fixes the open bug without copying unlicensed pages, with (b) as a later content change. | 2026-12-22 |

An answered question becomes a decision and its row says `answered by D<n>`.

## Choices made without the owner

Choices an agent made that the owner never voiced, kept so the owner can confirm or reverse them.

| # | Choice | Made by, when | Status |
|---|---|---|---|
| C1 | The templates stay standalone HTML files that open, print and copy without the site; the shell strips their `sitenav` and rebases their links at render time and never needs them to change. | Blazor shell commit (1b8867b), 2026-10-22 | open |
| C2 | The site is a Blazor WebAssembly shell with `.resx` localization through `IStringLocalizer`. The culture is fixed before .NET starts, and a language switch reloads. A MemPalace summary of the 2026-09-17 session says the owner asked for Blazor, but the words are not on record. | Blazor shell commit (1b8867b), 2026-10-22 | open |
| C3 | European Portuguese is the second language. Translated pages live in a culture folder beside the original (`templates/pt/x.html`), with fallback to English and a notice. | Blazor shell commit (1b8867b), 2026-10-22; copies in 0.4.0 to 0.4.6 | partly confirmed by D11 (the Portuguese copies); the folder layout and the fallback stay open |
| C4 | The 2026 revisions to the templates are offered under the ReadySET licence with no separate notice, so a copied template carries one set of terms. | 0.3.0 release (78fc8d0), 2026-12-05 | confirmed by D5 |
| C5 | The words-of-wisdom links that died with Tigris.org point at the Internet Archive's 2006 captures, and templates without a captured page point at the archive's index. | Link repair commit (ff37cb2), 2026-09-16; 0.4.2 release (e1cf537) | partly confirmed by D10 (the index for newer templates); the archive links stay (D15) |
| C6 | External links are checked weekly and on demand, not on push, so a slow or blocking site never holds up a deploy; 401/403/429 are reported, not failed. | Link check commit (b10ca15), 2026-12-05 | open |
| C7 | The Markdown copies are generated at deploy and exist only on the published site, never committed. | Markdown export commit (63ed235), 2026-12-05 | open |
| C8 | Release notes are pages of the site (`wwwroot/docs/release-notes-*.html`), in the shape of ReadySET's own, not files under `docs/versions/`. | 0.1.0 notes (b364017), 2026-09-16 | open |
| C9 | The site's help pages (FAQ, upgrade how-to, recommended tools) get Portuguese copies in `docs/pt/`, on the same terms as the templates (D11, D14's notice); the release notes, ReadySET's 0.9.x notes and the licence page stay English, as records of what shipped. Done when the owner asked for every implementation that does not need them finished. | help-page translations, 2026-12-22 (unreleased) | open |
