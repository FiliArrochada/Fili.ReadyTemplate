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

The decision records (`adr.html`) and the threat model worksheet (`threat-model.html`) exist, as
children of Design, and the security policy (`security-policy.html`: private reporting, response
times, coordinated disclosure, advisories, `security.txt`, CRA reporting) sits under Operations.
The incident review and retrospective (`postmortem.html`: blameless incident review and iteration
retrospective sharing one action-item table) sits under "Continuous or final". The accessibility
statement and conformance report (`accessibility.html`: the public statement in the shape of the
EU model statement, plus a criterion-by-criterion report) sits under Operations. The rest is
ranked by risk and urgency first, then by how many reviews asked.

1. **Privacy notice and records of processing** [3]: personal data inventory, legal basis,
   processors, retention; GDPR needs a document of its own beyond the legal checklist.
2. **Traceability matrix** [3]: need to requirement to feature or use case to test to release,
   so the SRS can stay short and coverage gaps become visible.
3. **Operations runbook and on-call** [2]: alerts, dashboards, procedures; implementation notes
   and the scalability page now refer to one.
4. **Split the incident review and the retrospective** [1], if either part grows past the page
   budget: `postmortem.html` asks teams to delete the part they do not use on every copy.
5. **CRA readiness worksheet** [1], only if the regulation content grows: deadlines, the
   reporting platform and the Annex I duties would then move out of the security policy's
   `#regulatory` section into a worksheet linked from it and from `legal.html#compliance`.
6. Smaller worksheets, one request each: changelog (Keep a Changelog), definition of done, lean
   canvas or opportunity assessment (discovery before the proposal), context diagram, interview
   consent form, research synthesis (affinity mapping), usability test plan and findings, design
   system or component inventory, content and UI-copy style guide, OKR tracking page, an optional
   privacy threat worksheet (LINDDUN) for data-heavy systems, and a pull-request template derived
   from the review checklist.

A "Security and compliance" activity group on the browse page is probably warranted now that the
security policy has joined the threat model (it would regroup `design-security.html`,
`threat-model.html`, `security-policy.html` and `legal.html`); it is a structural change to the
catalog, so it waits for a decision.

## Site and tooling

The link-and-anchor and protected-block tests [5] exist (`tst/.../Content/ContentGuardTests.cs`) and
gate every deploy.

1. **External link check in CI** [1]: a scheduled workflow (not on every push) that reports dead
   external URLs, since link rot is what dated these pages in the first place.
2. **Markdown export** [2]: most teams keep documents next to code in Markdown. Offer each
   template as a downloadable `.md`, generated at build time from the HTML so there is one source.
3. **"Reviewed against regulation as of DATE"** [1]: a visible field on the legal and security
   templates, because the regulation they cite changes yearly.
4. **Portuguese content** [1]: the new and changed text falls back to English; translating the
   glossary first gives the most reuse, then the most-used templates (proposal, SRS, plan).
5. Remove the unused `.sticky` rules from the stylesheets.

## Content follow-ups

- **Sample test cases for enrolment** [2]: `test-cases.html` has full samples only for `login-1`
  and `login-2`, so `test-suite.html` and the use-case slice table link to the page without a
  fragment. Adding ENROLL-1 to ENROLL-3 samples would let them point at real anchors again.
- **Glossary quality goals under ISO/IEC 25010:2023 names** [2]: the `qg_*` entries keep their
  2004 names (Longevity, Operability...), so the QA plan's mapping to the 2023 model is
  approximate. Add 2023-named entries and keep the old ids as aliases so no link breaks.
- **One home for the definition of done**: it is described in both `plan.html` and `sdm.html`;
  a dedicated worksheet (see above) would let both link to it.
- **Link the accessibility statement from the rest of the set**: a release-checklist row
  "accessibility statement and conformance report reviewed" (the new page's sample assumes one);
  the deliverables row of `plan.html`, `proposal.html` and `resource-needs.html` to
  `accessibility.html`; the `design-ui.html#accessibility` tip ("check which laws apply") to
  `accessibility.html#regulatory`.
- **Re-verify EN 301 549** once V4.1.1 (September 2026) is cited in the EU Official Journal
  (expected around January 2027); the accessibility page keeps a "check which version the law
  cites" qualifier until then.
- **Glossary**: a VEX entry once a second page uses the term. `security.txt` is defined in the
  security policy itself, so it has no entry.
- **Re-verify the disclosure standards** when ISO/IEC 29147 and 30111 publish their third
  editions; the security policy names them without a year until then.
- **Portuguese copies** of `adr.html`, `threat-model.html`, `security-policy.html`,
  `postmortem.html` and `accessibility.html`: their names are translated in the browse page, the
  content falls back to English.

Every template newer than ReadySET points its words-of-wisdom box at the archive index, since the
archive has no page for it.

## Process

- Re-run a review of this kind yearly: standards cited in the templates (ISO/IEC 25010, WCAG,
  OWASP ASVS and Top 10, NIST SSDF, SLSA, EU regulation) move on a one-to-three-year cycle.
- Keep length in check: several pages grew by 40% or more in this pass. A later editorial pass
  could move long explanations into the FAQ or the glossary and leave the templates as questions.
