namespace Fili.ReadyTemplate.Services;

/// <summary>One template file. <see cref="Key"/> is the resource key holding its display name.</summary>
public sealed record TemplateInfo(string File, string Key)
{
    public string Href => $"templates/{File}";
}

/// <summary>A template in a grouping, with the worksheets attached to it.</summary>
public sealed record TemplateNode(TemplateInfo Template, IReadOnlyList<TemplateNode> Children)
{
    public TemplateNode(TemplateInfo template, params TemplateNode[] children) : this(template, (IReadOnlyList<TemplateNode>)children) { }
}

/// <summary>A heading in the "by activity" grouping.</summary>
public sealed record ActivityGroup(string Key, IReadOnlyList<TemplateNode> Children);

/// <summary>A step in the "by suggested sequence" grouping; <see cref="Number"/> is null for "every week".</summary>
public sealed record SequenceStep(int? Number, IReadOnlyList<TemplateNode> Children);

/// <summary>
/// The templates and how the browse page groups them. This is the data behind the 2004 navigation
/// tree, extended with the twelve worksheets that tree never listed. Display names live in the
/// resource files under the keys given here, so the catalog itself is language-neutral.
/// </summary>
public sealed class TemplateCatalog
{
    public static readonly TemplateInfo AllInOne = new("all-in-one.html", "Tpl_AllInOne");
    public static readonly TemplateInfo Overview = new("index.html", "Tpl_Overview");
    public static readonly TemplateInfo Proposal = new("proposal.html", "Tpl_Proposal");
    public static readonly TemplateInfo Opportunity = new("opportunity.html", "Tpl_Opportunity");
    public static readonly TemplateInfo TargetAndBenefits =new("target-and-benefits.html", "Tpl_TargetAndBenefits");
    public static readonly TemplateInfo Plan = new("plan.html", "Tpl_Plan");
    public static readonly TemplateInfo ResourceNeeds = new("resource-needs.html", "Tpl_ResourceNeeds");
    public static readonly TemplateInfo Risks = new("risks.html", "Tpl_Risks");
    public static readonly TemplateInfo Legal = new("legal.html", "Tpl_Legal");
    public static readonly TemplateInfo QaPlan = new("qa-plan.html", "Tpl_QaPlan");
    public static readonly TemplateInfo UserNeeds = new("user-needs.html", "Tpl_UserNeeds");
    public static readonly TemplateInfo InterviewNotes = new("interview-notes.html", "Tpl_InterviewNotes");
    public static readonly TemplateInfo InterviewChecklist = new("interview-checklist.html", "Tpl_InterviewChecklist");
    public static readonly TemplateInfo InterviewConsent = new("interview-consent.html", "Tpl_InterviewConsent");
    public static readonly TemplateInfo ResearchSynthesis = new("research-synthesis.html", "Tpl_ResearchSynthesis");
    public static readonly TemplateInfo Srs = new("srs.html", "Tpl_Srs");
    public static readonly TemplateInfo UseCaseSuite = new("use-case-suite.html", "Tpl_UseCaseSuite");
    public static readonly TemplateInfo UseCases = new("use-cases.html", "Tpl_UseCases");
    public static readonly TemplateInfo UseCaseFormat = new("use-case-format.html", "Tpl_UseCaseFormat");
    public static readonly TemplateInfo FeatureSet = new("feature-set.html", "Tpl_FeatureSet");
    public static readonly TemplateInfo Features = new("features.html", "Tpl_Features");
    public static readonly TemplateInfo FeatureFormat = new("feature-format.html", "Tpl_FeatureFormat");
    public static readonly TemplateInfo Design = new("design.html", "Tpl_Design");
    public static readonly TemplateInfo DesignContext = new("design-context.html", "Tpl_DesignContext");
    public static readonly TemplateInfo DesignArchitecture =new("design-architecture.html", "Tpl_DesignArchitecture");
    public static readonly TemplateInfo DesignComponents = new("design-components.html", "Tpl_DesignComponents");
    public static readonly TemplateInfo DesignSrcOrg = new("design-src-org.html", "Tpl_DesignSrcOrg");
    public static readonly TemplateInfo DesignUi = new("design-ui.html", "Tpl_DesignUi");
    public static readonly TemplateInfo ContentStyle = new("content-style.html", "Tpl_ContentStyle");
    public static readonly TemplateInfo UiInventory = new("ui-inventory.html", "Tpl_UiInventory");
    public static readonly TemplateInfo UsabilityTest =new("usability-test.html", "Tpl_UsabilityTest");
    public static readonly TemplateInfo DesignPersistence = new("design-persistence.html", "Tpl_DesignPersistence");
    public static readonly TemplateInfo DesignScalability = new("design-scalability.html", "Tpl_DesignScalability");
    public static readonly TemplateInfo DesignSecurity = new("design-security.html", "Tpl_DesignSecurity");
    public static readonly TemplateInfo ThreatModel = new("threat-model.html", "Tpl_ThreatModel");
    public static readonly TemplateInfo PrivacyThreats = new("privacy-threats.html", "Tpl_PrivacyThreats");
    public static readonly TemplateInfo Adr = new("adr.html", "Tpl_Adr");
    public static readonly TemplateInfo UserGuide = new("userguide.html", "Tpl_UserGuide");
    public static readonly TemplateInfo TestSuite = new("test-suite.html", "Tpl_TestSuite");
    public static readonly TemplateInfo TestCaseFormat = new("test-case-format.html", "Tpl_TestCaseFormat");
    public static readonly TemplateInfo TestCases = new("test-cases.html", "Tpl_TestCases");
    public static readonly TemplateInfo TestRunSuite = new("test-run-suite.html", "Tpl_TestRunSuite");
    public static readonly TemplateInfo TestRuns = new("test-runs.html", "Tpl_TestRuns");
    public static readonly TemplateInfo ReleaseChecklist = new("release-checklist.html", "Tpl_ReleaseChecklist");
    public static readonly TemplateInfo Install = new("install.html", "Tpl_Install");
    public static readonly TemplateInfo ReleaseNotes = new("release-notes.html", "Tpl_ReleaseNotes");
    public static readonly TemplateInfo Changelog = new("changelog.html", "Tpl_Changelog");
    public static readonly TemplateInfo DemoScript = new("demo-script.html", "Tpl_DemoScript");
    public static readonly TemplateInfo Faq = new("faq.html", "Tpl_Faq");
    public static readonly TemplateInfo SecurityPolicy = new("security-policy.html", "Tpl_SecurityPolicy");
    public static readonly TemplateInfo Accessibility = new("accessibility.html", "Tpl_Accessibility");
    public static readonly TemplateInfo Privacy = new("privacy.html", "Tpl_Privacy");
    public static readonly TemplateInfo Traceability = new("traceability.html", "Tpl_Traceability");
    public static readonly TemplateInfo ImplementationNotes = new("implementation-notes.html", "Tpl_ImplementationNotes");
    public static readonly TemplateInfo Runbook = new("runbook.html", "Tpl_Runbook");
    public static readonly TemplateInfo Glossary = new("glossary.html", "Tpl_Glossary");
    public static readonly TemplateInfo GlossaryStd = new("glossary-std.html", "Tpl_GlossaryStd");
    public static readonly TemplateInfo StatusReport = new("status-report.html", "Tpl_StatusReport");
    public static readonly TemplateInfo Okr = new("okr.html", "Tpl_Okr");
    public static readonly TemplateInfo ReviewMeetingNotes = new("review-meeting-notes.html", "Tpl_ReviewMeetingNotes");
    public static readonly TemplateInfo ReviewMeetingChecklists = new("review-meeting-checklists.html", "Tpl_ReviewMeetingChecklists");
    public static readonly TemplateInfo PullRequest = new("pull-request.html", "Tpl_PullRequest");
    public static readonly TemplateInfo Postmortem = new("postmortem.html", "Tpl_Postmortem");
    public static readonly TemplateInfo Sdm = new("sdm.html", "Tpl_Sdm");
    public static readonly TemplateInfo License = new("readyset-license.html", "Tpl_License");

    /// <summary>Every template, in no particular order; the browse page sorts by localized name.</summary>
    public IReadOnlyList<TemplateInfo> All { get; } =
    [
        AllInOne, Overview, Proposal, Opportunity, TargetAndBenefits, Plan, ResourceNeeds, Risks, Legal, QaPlan,
        UserNeeds, InterviewNotes, InterviewChecklist, InterviewConsent, ResearchSynthesis, Srs, UseCaseSuite, UseCases, UseCaseFormat,
        FeatureSet, Features, FeatureFormat, Design, DesignContext, DesignArchitecture, DesignComponents, DesignSrcOrg,
        DesignUi, ContentStyle, UiInventory, UsabilityTest, DesignPersistence, DesignScalability, DesignSecurity, ThreatModel, PrivacyThreats, Adr, UserGuide, TestSuite,
        TestCaseFormat, TestCases, TestRunSuite, TestRuns, ReleaseChecklist, Install, ReleaseNotes, Changelog,
        DemoScript, Faq, SecurityPolicy, Accessibility, Privacy, Traceability, ImplementationNotes, Runbook, Glossary, GlossaryStd, StatusReport, Okr, ReviewMeetingNotes,
        ReviewMeetingChecklists, PullRequest, Postmortem, Sdm, License,
    ];

    public IReadOnlyList<ActivityGroup> ByActivity { get; } =
    [
        new("Group_Planning",
        [
            new(Overview),
            new(Proposal, new TemplateNode(Opportunity), new TemplateNode(TargetAndBenefits)),
            new(Plan, new TemplateNode(ResourceNeeds), new TemplateNode(Risks)),
            new(QaPlan),
        ]),
        new("Group_Requirements",
        [
            new(UserNeeds, new TemplateNode(InterviewNotes), new TemplateNode(InterviewChecklist), new TemplateNode(InterviewConsent),
                new TemplateNode(ResearchSynthesis)),
            new(Srs,
                new TemplateNode(UseCaseSuite), new TemplateNode(UseCases), new TemplateNode(UseCaseFormat),
                new TemplateNode(FeatureSet), new TemplateNode(Features), new TemplateNode(FeatureFormat),
                new TemplateNode(Traceability)),
        ]),
        new("Group_Design",
        [
            new(Design,
                new TemplateNode(DesignContext), new TemplateNode(DesignArchitecture), new TemplateNode(DesignComponents), new TemplateNode(DesignSrcOrg),
                new TemplateNode(DesignUi), new TemplateNode(ContentStyle), new TemplateNode(UiInventory), new TemplateNode(UsabilityTest), new TemplateNode(DesignPersistence), new TemplateNode(DesignScalability),
                new TemplateNode(DesignSecurity), new TemplateNode(Adr)),
        ]),
        new("Group_Compliance",
        [
            new(Legal), new(ThreatModel, new TemplateNode(PrivacyThreats)), new(SecurityPolicy), new(Privacy), new(Accessibility),
        ]),
        new("Group_Implementation",
        [
            new(UserGuide),
            new(PullRequest),
            new(TestSuite,
                new TemplateNode(TestCaseFormat), new TemplateNode(TestCases),
                new TemplateNode(TestRunSuite), new TemplateNode(TestRuns)),
        ]),
        new("Group_Deployment",
        [
            new(ReleaseChecklist), new(Install), new(ReleaseNotes, new TemplateNode(Changelog)), new(DemoScript),
        ]),
        new("Group_Operations",
        [
            new(Faq), new(ImplementationNotes), new(Runbook),
        ]),
        new("Group_Continuous",
        [
            new(Glossary, new TemplateNode(GlossaryStd)),
            new(StatusReport),
            new(Okr),
            new(ReviewMeetingNotes, new TemplateNode(ReviewMeetingChecklists)),
            new(Postmortem),
            new(Sdm),
        ]),
    ];

    public IReadOnlyList<SequenceStep> BySequence { get; } =
    [
        new(1,
        [
            new(Overview),
            new(Proposal, new TemplateNode(Opportunity), new TemplateNode(TargetAndBenefits)),
            new(Plan, new TemplateNode(ResourceNeeds)),
            new(Legal),
            new(Glossary),
        ]),
        new(2,
        [
            new(UserNeeds, new TemplateNode(InterviewNotes), new TemplateNode(InterviewConsent), new TemplateNode(ResearchSynthesis)),
            new(Srs, new TemplateNode(UseCaseSuite), new TemplateNode(FeatureSet), new TemplateNode(Traceability)),
        ]),
        new(3,
        [
            new(Design,
                new TemplateNode(DesignContext), new TemplateNode(DesignArchitecture), new TemplateNode(DesignSrcOrg), new TemplateNode(DesignUi), new TemplateNode(ContentStyle),
                new TemplateNode(UiInventory), new TemplateNode(UsabilityTest), new TemplateNode(DesignPersistence), new TemplateNode(DesignSecurity), new TemplateNode(ThreatModel),
                new TemplateNode(PrivacyThreats), new TemplateNode(Adr)),
        ]),
        new(4,
        [
            new(QaPlan),
            new(TestSuite, new TemplateNode(TestCaseFormat), new TemplateNode(TestCases)),
        ]),
        new(5, [new(PullRequest), new(ReviewMeetingNotes)]),
        new(6, [new(ReleaseChecklist)]),
        new(7,
        [
            new(Install), new(ReleaseNotes, new TemplateNode(Changelog)), new(UserGuide), new(DemoScript), new(Faq), new(SecurityPolicy),
            new(Privacy), new(Accessibility), new(ImplementationNotes), new(Runbook),
        ]),
        new(null, [new(StatusReport), new(Okr), new(Postmortem)]),
    ];

    /// <summary>Every resource key the catalog expects the string tables to define.</summary>
    public IEnumerable<string> ResourceKeys()
    {
        foreach (var t in All)
        {
            yield return t.Key;
        }

        foreach (var g in ByActivity)
        {
            yield return g.Key;
        }
    }
}
