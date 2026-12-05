using Fili.ReadyTemplate.ContentChecks;

namespace Fili.ReadyTemplate.UnitTests.Content;

/// <summary>
/// The Markdown export that the Pages workflow writes beside every published template: the shapes the
/// templates use convert to readable Markdown, links survive a download, and every template converts
/// with its copyright footnote, which the ReadySET licence requires in every copy.
/// </summary>
public sealed class MarkdownExportTests
{
    private static readonly Uri Page = new("https://example.org/site/templates/plan.html");

    [Fact]
    public void A_header_table_becomes_a_field_list()
    {
        const string html = """
            <table class="axial"><tr><th>Project:</th><td>PROJECTNAME</td></tr>
            <tr><th>Last Reviewed:</th><td>DATE</td></tr></table>
            """;

        var md = MarkdownExport.Convert(html, Page);

        Assert.Contains("- **Project:** PROJECTNAME", md);
        Assert.Contains("- **Last Reviewed:** DATE", md);
        Assert.DoesNotContain("| --- |", md);
    }

    [Fact]
    public void A_data_table_keeps_its_header_row_and_escapes_pipes()
    {
        const string html = """
            <table><tr><th>Level</th><th>Who</th></tr>
            <tr><td>1</td><td>Primary | backup</td></tr></table>
            """;

        var md = MarkdownExport.Convert(html, Page);

        Assert.Contains("| Level | Who |\n| --- | --- |\n| 1 | Primary \\| backup |", md);
    }

    [Fact]
    public void The_site_navigation_is_dropped_and_the_footnote_kept()
    {
        const string html = """
            <nav class="sitenav"><a href="../index.html">Fili.ReadyTemplate</a></nav>
            <h2>Plan</h2>
            <div class="footnote">Copyright (c) 2003 Jason Robbins.</div>
            """;

        var md = MarkdownExport.Convert(html, Page);

        Assert.DoesNotContain("Fili.ReadyTemplate", md);
        Assert.StartsWith("# Plan", md);
        Assert.Contains("> Copyright (c) 2003 Jason Robbins.", md);
    }

    [Theory]
    [InlineData("glossary-std.html#wbs", "https://example.org/site/templates/glossary-std.html#wbs")]
    [InlineData("#risks", "https://example.org/site/templates/plan.html#risks")]
    [InlineData("../docs/faq.html", "https://example.org/site/docs/faq.html")]
    [InlineData("LINK-TO-SCHEDULE", "LINK-TO-SCHEDULE")]
    [InlineData("https://www.iso.org/", "https://www.iso.org/")]
    public void Links_work_in_a_downloaded_file(string href, string expected)
    {
        var md = MarkdownExport.Convert($"<p><a href=\"{href}\">text</a></p>", Page);

        Assert.Contains($"[text]({expected})", md);
    }

    [Fact]
    public void A_changelog_sample_becomes_headings_and_bullets_with_issue_numbers_as_text()
    {
        const string html = """
            <h4><a href="https://REPOSITORY.example/compare/v1.3.1...v1.4.0">1.4.0</a>: YYYY-MM-DD</h4>
            <h5>Added</h5>
            <ul>
             <li><a href="#">#1234</a> Offline mode</li>
            </ul>
            """;

        var md = MarkdownExport.Convert(html, Page);

        Assert.Contains("### [1.4.0](https://REPOSITORY.example/compare/v1.3.1...v1.4.0): YYYY-MM-DD\n\n#### Added\n\n- #1234 Offline mode", md);
    }

    [Fact]
    public void Text_and_inline_tags_in_a_box_stay_one_paragraph()
    {
        const string html = """
            <div class="todo">TODO: Fill in the <a href="#rota">rota</a> first,
              then the alerts.</div>
            """;

        var md = MarkdownExport.Convert(html, Page);

        Assert.Contains("> TODO: Fill in the [rota](https://example.org/site/templates/plan.html#rota) first, then the alerts.", md);
    }

    [Fact]
    public void Text_and_inline_tags_beside_a_block_stay_one_paragraph()
    {
        // The "process impact" shape: bold label, text and links directly in a div that also holds a box.
        const string html = """
            <div id="processimpact"><strong>Process impact:</strong> This
              <a href="#x">runbook</a> tells the person on call what to do.
              <div class="todo">TODO: fill in.</div></div>
            """;

        var md = MarkdownExport.Convert(html, Page);

        Assert.Contains("**Process impact:** This [runbook](https://example.org/site/templates/plan.html#x) tells the person on call what to do.\n\n> TODO: fill in.", md);
    }

    [Fact]
    public void Every_template_converts_and_keeps_its_copyright_footnote()
    {
        var templates = Path.Combine(RepoRoot.WwwRoot, "templates");
        var pages = Directory.GetFiles(templates, "*.html", SearchOption.AllDirectories)
            .Where(p => File.ReadAllText(p).Contains("class=\"footnote\"", StringComparison.Ordinal))
            .ToList();
        Assert.NotEmpty(pages);

        var problems = new List<string>();
        foreach (var path in pages)
        {
            var rel = Path.GetRelativePath(templates, path).Replace('\\', '/');
            var md = MarkdownExport.Convert(File.ReadAllText(path), new Uri(Page, rel));
            if (!md.Contains("Jason Robbins", StringComparison.Ordinal))
            {
                problems.Add($"{rel}: footnote lost");
            }

            // Only <br> may survive as HTML (line breaks inside a table cell).
            if (System.Text.RegularExpressions.Regex.IsMatch(md.Replace("<br>", ""), "<[a-z]+[ >/]"))
            {
                problems.Add($"{rel}: raw HTML left");
            }
        }

        Assert.Empty(problems);
    }
}
