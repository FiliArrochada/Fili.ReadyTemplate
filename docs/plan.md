# What is left in Fili.ReadyTemplate

What is built is in [built.md](built.md); a row moves there in the change that finishes it. The
reasons are in [decisions.md](decisions.md).

Most items came out of the 2026 content modernisation of the templates. Within each group they
are ordered by value; the number in brackets is how many of that pass's specialist reviews
(product, security and compliance, requirements, use cases, architecture, UX and accessibility,
QA, DevOps, technical writing, editorial) asked for the item independently.

## Next

Nothing in progress. The next item is on hold until the owner answers Q3: on 2026-12-22 the
archive's captures turned out to be mostly empty stubs with no licence of their own.

- **Copy the words-of-wisdom pages into the site** (D1, on hold: Q3), released as 0.5.0. The templates' "words
  of wisdom" boxes, the home and browse quick links and the upgrade guide all link to ReadySET's
  2006 advice pages on the Internet Archive (about 33 pages plus the index). An archive outage
  fails the weekly link check (see Open bugs). Done means:
  - each page the archive captured is copied, read and kept as a historical document under
    `wwwroot/docs/readyset/words-of-wisdom/`, with its copyright and licence;
  - templates link to it by this site's absolute URL, so a copied template still works;
  - a guard test checks that every link to this site's own URL names a file in `wwwroot`;
  - a page the archive never captured keeps pointing at the index.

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
  is in the Official Journal: it would widen Art. 30(5); the privacy page calls it a proposal.
  Likewise the cookie-consent changes of the Digital Omnibus (2025/0360(COD)).
- **Re-verify EN 301 549** once V4.1.1 (September 2026) is cited in the EU Official Journal
  (expected around January 2027); the accessibility page keeps a "check which version the law
  cites" qualifier until then.
- **Glossary**: a VEX entry once a second page uses the term. `security.txt` is defined in the
  security policy itself, so it has no entry.
- **Re-verify the disclosure standards** when ISO/IEC 29147 and 30111 publish their third
  editions; the security policy names them without a year until then.

### Process

- Re-run a review of this kind yearly: standards cited in the templates (ISO/IEC 25010, WCAG,
  OWASP ASVS and Top 10, NIST SSDF, SLSA, EU regulation) move on a one-to-three-year cycle.
- Keep length in check: several pages grew by 40% or more in the 0.3.0 pass, and 0.4.6 shortened
  five of them. A later editorial pass could move long explanations into the FAQ or the glossary
  and leave the templates as questions.

## Open bugs

- **The weekly external-links check fails** (`links.yml`, run of 2026-12-15). Every failure is a
  `web.archive.org` link to `readyset.tigris.org`:
  - the words-of-wisdom pages answer 503 or time out while the Internet Archive is offline, and
    load when it is up;
  - the FAQ's mail-archive link
    (`web.archive.org/web/2006/http://readyset.tigris.org/servlets/SummarizeList?listName=dev`,
    `docs/faq.html`) answered 404 on 2026-12-18, but passed the run of 2026-12-07 unchanged.

  On 2026-12-22 the archive answered again: the words-of-wisdom index loads, and the mail-archive
  link still gives 404 (the archive's newest capture, of 2017, is itself a 404), so Q2 now applies.
  Re-run the workflow, and fix the rest by the answers to Q2 and Q3.

## Waiting on the owner or on hardware

- **A native speaker reads the Portuguese copies**: the owner, or someone they ask. Until then
  every release note lists the copies as unread. The translators listed their less certain term
  choices in their reports.
- **The owner's answers to Q2 and Q3** (the mail-archive link; whether to copy the words-of-wisdom
  pages at all), for the open bug and the next item.
