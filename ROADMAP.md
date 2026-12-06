# Roadmap

Proposals for Fili.ReadyTemplate after the 2026 content modernisation of the templates. Items are
grouped by kind and ordered by value within each group; the number in brackets is how many of the
specialist reviews (product, security and compliance, requirements, use cases, architecture, UX and
accessibility, QA, DevOps, technical writing, editorial) asked for it independently.

The modernised content shipped in 0.3.0. The revisions are offered under the ReadySET license
with no separate notice, and every template, `risks.html` included, carries the copyright footnote.

## New templates

Each fits the existing pattern: a standalone page of questions, ALL-CAPS placeholders, samples and
TODO boxes, added to `TemplateCatalog`, both string tables and the static `browse.html`. Create
them with `/revise-templates`, naming the new page explicitly; its `--expect` file lets the run pass
with the new page as an intended addition.

Since 0.3.0 the set gained the decision records (`adr.html`, under Design), the traceability
matrix (`traceability.html`, under the SRS), the incident review and retrospective
(`postmortem.html`, under "Continuous or final"), and a "Security and compliance" group on the
browse page holding the legal page, the threat model, the security policy, the privacy notice and
records of processing (`privacy.html`) and the accessibility statement (`accessibility.html`).
The operations runbook and on-call page (`runbook.html`, under Operations) now holds the
procedures that used to sit in the implementation notes, and the changelog (`changelog.html`,
under the release notes) gives the Keep a Changelog file its conventions and a sample whose
Markdown copy can start a `CHANGELOG.md`; the pull request template (`pull-request.html`, under
Implementation) does the same for the repository's pull request template, carrying the author's
half of the review checklist. The content and UI copy style guide (`content-style.html`, under
Design) sets voice, words, messages, accessible writing and the checks behind the definition of
done's "ready for translation", and the usability test plan and findings (`usability-test.html`,
under Design) plans a test round and records what it found, with a severity scale. The
opportunity assessment (`opportunity.html`, under the proposal) comes before the proposal: the
idea in a few lines, its assumptions by kind, cheap tests and a go or stop decision; it names the
Lean Canvas as an alternative to its first section rather than reproducing it. The system context
worksheet (`design-context.html`, first under Design) lists the people and external systems as
tables, with a Mermaid sample drawn from them; the design page and the proposal link to it in place
of their context-diagram placeholders. The interview consent form (`interview-consent.html`, under
the user needs) is addressed to the participant, with a separate yes or no for each use of their
information; the interview checklist, interview notes and usability test link to it. The research
synthesis (`research-synthesis.html`, under the user needs) walks a team through affinity mapping
and records themes with their evidence, strength and effect on the jobs to be done. The UI
component inventory (`ui-inventory.html`, under Design) lists components with their status and
accessibility check, the duplicates an audit found, and how components are added and retired. OKR
tracking (`okr.html`, under "Continuous or final") follows the proposal's objectives through a
period: confidence at each check-in, guardrails, and an end-of-period review. The privacy threat
worksheet (`privacy-threats.html`, under the threat model) walks the threat model's data flows
through LINDDUN's seven categories, with questions in our own words, and feeds the privacy notice
and the DPIA decision. The rest is ranked by risk and urgency first, then by how many reviews
asked.

1. **Split the incident review and the retrospective** [1], if either part grows past the page
   budget: `postmortem.html` asks teams to delete the part they do not use on every copy.
2. **CRA readiness worksheet** [1], only if the regulation content grows: deadlines, the
   reporting platform and the Annex I duties would then move out of the security policy's
   `#regulatory` section into a worksheet linked from it and from `legal.html#compliance`.

## Site and tooling

The link-and-anchor, protected-block and encoding tests [5] exist
(`tst/.../Content/ContentGuardTests.cs`) and gate every deploy. Every published template also has
a Markdown copy (`build/export-markdown.cs`, run by the Pages workflow), and a weekly workflow
(`.github/workflows/links.yml`) reports dead external links.

1. **Keep the Portuguese copies current** [1]: every template except the licence page (which
   stays English only) has a Portuguese copy in `templates/pt/` (they link with `../`, which the
   shell resolves from the culture folder). A new or changed English page leaves its copy stale,
   so a change to a translated page should update the copy in the same change or list it as a
   known problem. The guard tests catch a copy whose section ids differ from its original, but
   not changed wording inside a section. Have a native speaker read the copies; the translators listed their less
   certain term choices in their reports. Keep the term list (TODO is "A FAZER", TIP is "DICA",
   plural imperative to the team, milestone is "marco", SRS is "ERS", use case is "caso de uso",
   maintainability is "manutenibilidade", worksheet is "folha de trabalho", on-call is
   "piquete", ticket is "pedido", course is "curso").

## Content follow-ups

- **Re-verify the GDPR record-keeping exemption** once the "Omnibus IV" amendment (2025/0130(COD))
  is in the Official Journal: it would widen Art. 30(5); the privacy page calls it a proposal.
  Likewise the cookie-consent changes of the Digital Omnibus (2025/0360(COD)).
- **Re-verify EN 301 549** once V4.1.1 (September 2026) is cited in the EU Official Journal
  (expected around January 2027); the accessibility page keeps a "check which version the law
  cites" qualifier until then.
- **Glossary**: a VEX entry once a second page uses the term. `security.txt` is defined in the
  security policy itself, so it has no entry.
- **Re-verify the disclosure standards** when ISO/IEC 29147 and 30111 publish their third
  editions; the security policy names them without a year until then.

Every template newer than ReadySET points its words-of-wisdom box at the archive index, since the
archive has no page for it; so do the review meeting checklists, test case format and use case
format, whose words-of-wisdom pages the Internet Archive never captured.

## Process

- Re-run a review of this kind yearly: standards cited in the templates (ISO/IEC 25010, WCAG,
  OWASP ASVS and Top 10, NIST SSDF, SLSA, EU regulation) move on a one-to-three-year cycle.
- Keep length in check: several pages grew by 40% or more in this pass. A later editorial pass
  could move long explanations into the FAQ or the glossary and leave the templates as questions.
