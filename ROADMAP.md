# Roadmap

Proposals for Fili.ReadyTemplate after the 2026 content modernisation of the templates. Items are
grouped by kind and ordered by value within each group; the number in brackets is how many of the
specialist reviews (product, security and compliance, requirements, use cases, architecture, UX and
accessibility, QA, DevOps, technical writing, editorial) asked for it independently.

## Release 0.3.0: ship the modernised content

The working tree holds the content overhaul; it is not yet a release.

- Bump `<Version>` in `Directory.Build.props` to 0.3.0, add `docs/release-notes-0-3-0.html` in the
  shape of the 0.2.0 notes, repoint the two "current release notes" links (layout and home page) and
  update the version label in every static page's `sitenav` line, as `CLAUDE.md` describes.
- The release notes should say plainly that template content changed, not only the site, because a
  team that copied 0.2.0 templates into a project will want to know what moved.
- Decide whether pages with substantial new content carry an additional notice for the new material
  (for example "Portions modernised by Fili.ReadyTemplate, 2026") next to, never in place of, the
  ReadySET copyright footnote, and under which licence that new material is offered. Until decided,
  the footnotes are untouched.
- `templates/risks.html` has never carried the copyright footnote, not even in ReadySET 0.9.3.
  Decide whether to add it for consistency (the licence asks to retain it, not to add it).

## New templates

Each fits the existing pattern: a standalone page of questions, ALL-CAPS placeholders, samples and
TODO boxes, added to `TemplateCatalog` and both string tables.

1. **Architecture decision record** `adr.html` [5]: design, all-in-one, release checklist and
   the methodology page now ask for ADRs but have no form to fill in.
2. **Threat model worksheet** `threat-model.html` [4]: data-flow diagram, trust boundaries,
   STRIDE table, abuse cases; the security design page can only summarise one.
3. **Incident review and retrospective** `postmortem.html` [4]: blameless post-incident review,
   plus an iteration retrospective; the plan's reflection step and the runbook point to it.
4. **Accessibility statement and conformance report** [4]: the European Accessibility Act and
   public procurement make a published statement common.
5. **Security policy and vulnerability disclosure** `security-policy.html` [3]: reporting channel,
   `security.txt`, response times, advisories; the Cyber Resilience Act requires coordinated
   vulnerability handling.
6. **Privacy notice and records of processing** [3]: personal data inventory, legal basis,
   processors, retention; GDPR needs a document of its own beyond the legal checklist.
7. **Traceability matrix** [3]: need to requirement to feature or use case to test to release,
   so the SRS can stay short and coverage gaps become visible.
8. **Operations runbook and on-call** [2]: alerts, dashboards, procedures; implementation notes
   and the scalability page now refer to one.
9. Smaller worksheets, one request each: changelog (Keep a Changelog), definition of done, lean
   canvas or opportunity assessment (discovery before the proposal), context diagram, interview
   consent form, research synthesis (affinity mapping), usability test plan and findings, design
   system or component inventory, content and UI-copy style guide, OKR tracking page, and a
   pull-request template derived from the review checklist.

The browse page's "by activity" and "suggested sequence" groupings will need a place for each new
template; a "Security and compliance" activity group is probably warranted once three of them exist.

## Site and tooling

1. **Link and anchor test** [5]: a unit test that parses every page under `wwwroot/templates` and
   `wwwroot/docs` and fails on a relative link to a missing file or a missing `#id` (ALL-CAPS
   placeholder hrefs excepted). The modernisation found and fixed several anchors that had been
   broken since 2004; this keeps them fixed.
2. **Protected-block test**: assert that every template still carries its copyright footnote and
   `sitenav`, and that the body of `readyset-license.html` is byte-identical to the 2004 original.
   Today these are rules in `CLAUDE.md`; a test makes them enforceable.
3. **External link check in CI** [1]: a scheduled workflow (not on every push) that reports dead
   external URLs, since link rot is what dated these pages in the first place.
4. **Markdown export** [2]: most teams keep documents next to code in Markdown. Offer each
   template as a downloadable `.md`, generated at build time from the HTML so there is one source.
5. **"Reviewed against regulation as of DATE"** [1]: a visible field on the legal and security
   templates, because the regulation they cite changes yearly.
6. **Portuguese content** [1]: the new and changed text falls back to English; translating the
   glossary first gives the most reuse, then the most-used templates (proposal, SRS, plan).
7. Remove the unused `.sticky` rules from the stylesheets.

## Content follow-ups

- **Sample test cases for enrolment** [2]: `test-cases.html` has full samples only for `login-1`
  and `login-2`, so `test-suite.html` and the use-case slice table link to the page without a
  fragment. Adding ENROLL-1 to ENROLL-3 samples would let them point at real anchors again.
- **Glossary quality goals under ISO/IEC 25010:2023 names** [2]: the `qg_*` entries keep their
  2004 names (Longevity, Operability...), so the QA plan's mapping to the 2023 model is
  approximate. Add 2023-named entries and keep the old ids as aliases so no link breaks.
- **One home for the definition of done**: it is described in both `plan.html` and `sdm.html`;
  a dedicated worksheet (see above) would let both link to it.

## Process

- Re-run a review of this kind yearly: standards cited in the templates (ISO/IEC 25010, WCAG,
  OWASP ASVS and Top 10, NIST SSDF, SLSA, EU regulation) move on a one-to-three-year cycle.
- Keep length in check: several pages grew by 40% or more in this pass. A later editorial pass
  could move long explanations into the FAQ or the glossary and leave the templates as questions.
