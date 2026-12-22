# What is left in Fili.ReadyTemplate

What is built is in [built.md](built.md); a row moves there in the change that finishes it. The
reasons are in [decisions.md](decisions.md).

Most items came out of the 2026 content modernisation of the templates. Within each group they
are ordered by value; the number in brackets is how many of that pass's specialist reviews
(product, security and compliance, requirements, use cases, architecture, UX and accessibility,
QA, DevOps, technical writing, editorial) asked for the item independently.

## Next

Nothing in progress, and nothing that needs no decision. The words-of-wisdom copy (D1) was
dropped for D15: the links stay on the Internet Archive, and the weekly check now lists an archive
outage as blocked (built.md), and the FAQ no longer links the mail archive (D16), so the check
passes again (built.md). The content follow-ups
were checked on 2026-12-22: only Omnibus IV had moved (signed, not yet published), and the
privacy page now says so; the rest wait on outside events. The VEX glossary entry still waits:
only the security policy uses the term. The site's help pages now have Portuguese copies too
(C9); every page that is not a record of a release is translated.

## Planned

### New templates

Each fits the existing pattern: a standalone page of questions, ALL-CAPS placeholders, samples and
TODO boxes, added to `TemplateCatalog`, both string tables and the static `browse.html`, with a
Portuguese copy. Create them with `/revise-templates`, naming the new page explicitly; its
`--expect` file lets the run pass with the new page as an intended addition. Ranked by risk and
urgency first, then by how many reviews asked.

- **Split the incident review and the retrospective** [1], if either part grows past the page
  budget: `postmortem.html` asks teams to delete the part they do not use on every copy.
- **CRA readiness worksheet** [1], only if the regulation content grows: deadlines, the reporting
  platform and the Annex I duties would then move out of the security policy's `#regulatory`
  section into a worksheet linked from it and from `legal.html#compliance`.

### Site and tooling

- **Keep the Portuguese copies current** [1]. A new or changed English page leaves its copy
  stale, so a change to a translated page updates the copy in the same change or lists it as a
  known problem in the release notes. The guard tests catch a copy whose element ids differ from
  its original, not changed wording inside a section. Keep the term list: TODO is "A FAZER", TIP
  is "DICA", plural imperative to the team, milestone is "marco", SRS is "ERS", use case is "caso
  de uso", maintainability is "manutenibilidade", worksheet is "folha de trabalho", on-call is
  "piquete", ticket is "pedido", course is "curso".

### Content follow-ups

- **Re-verify the GDPR record-keeping exemption** once the "Omnibus IV" amendment (2025/0130(COD))
  is in the Official Journal. The Parliament's Legislative Observatory showed on 2026-12-22 that it
  was signed on 2026-12-16 and awaits publication; the privacy page (both languages) now says
  "adopted and signed, not yet published". On publication, state the new threshold and the date
  it applies, checked against the published text. The Digital Omnibus (2025/0360(COD)) is still a
  proposal (Council mandate of October 2026, no Parliament position found).
- **Re-verify EN 301 549** once V4.1.1 (September 2026) is cited in the EU Official Journal
  (now expected 22 January 2027; no citation found on 2026-12-22); the accessibility page keeps a
  "check which version the law cites" qualifier until then.
- **Glossary**: a VEX entry once a second page uses the term. `security.txt` is defined in the
  security policy itself, so it has no entry.
- **Re-verify the disclosure standards** when ISO/IEC 29147 and 30111 publish their third
  editions; the security policy names them without a year until then. On 2026-12-22 both were
  still drafts (30111's draft is retitled "Vulnerability handling and disclosure processes", so
  the two may merge).

### Process

- Re-run a review of this kind yearly: standards cited in the templates (ISO/IEC 25010, WCAG,
  OWASP ASVS and Top 10, NIST SSDF, SLSA, EU regulation) move on a one-to-three-year cycle.
- Keep length in check: several pages grew by 40% or more in the 0.3.0 pass, and 0.4.6 shortened
  five of them. A later editorial pass could move long explanations into the FAQ or the glossary
  and leave the templates as questions.

## Open bugs

None known. The weekly external-links check, failing since 2026-12-15, passes by hand on
2026-12-22 (built.md); confirm at its next scheduled run.

## Waiting on the owner or on hardware

- **A native speaker reads the Portuguese copies** (D14): the owner, or someone they ask. Until
  then they stay published, and every release note lists them as unread. The translators listed
  their less certain term choices in their reports.