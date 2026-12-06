using System.Text;
using Fili.ReadyTemplate.ContentChecks;

namespace Fili.ReadyTemplate.UnitTests.Content;

/// <summary>
/// Guards the static pages under wwwroot/templates and wwwroot/docs with the same rules as the
/// content checker script: links and anchors resolve, protected blocks are present, the licence
/// body is the 2004 original, and every page is LF-terminated UTF-8. CI runs these on Linux, where
/// a link whose case differs from the file name is broken.
/// </summary>
public sealed class ContentGuardTests
{
    private static readonly Lazy<ContentTree> Tree = new(() => new ContentTree(RepoRoot.Path));

    [Fact]
    public void Both_content_folders_exist_and_hold_pages()
    {
        // The tree skips a missing folder silently (a baseline may lack one), so the tests insist.
        foreach (var dir in ContentRules.ContentDirs)
        {
            Assert.True(
                Tree.Value.Pages.Keys.Any(k => k.StartsWith(dir + "/", StringComparison.Ordinal)),
                $"no pages under wwwroot/{dir}");
        }
    }

    [Fact]
    public void Links_and_anchors_resolve()
    {
        AssertNone("MISSING", "CASE", "ANCHOR");
    }

    [Fact]
    public void Ids_are_unique_on_each_page()
    {
        AssertNone("DUPLICATE-ID");
    }

    [Fact]
    public void Translations_keep_the_ids_of_their_original()
    {
        Assert.Contains(Tree.Value.Pages.Keys, k => k.StartsWith("templates/pt/", StringComparison.Ordinal));
        AssertNone("TRANSLATION-IDS");
    }

    [Fact]
    public void Pages_are_utf8_with_lf_line_endings()
    {
        AssertNone("CRLF", "ENCODING", "MOJIBAKE");
    }

    [Fact]
    public void Every_page_has_one_sitenav()
    {
        var pages = Tree.Value.Pages;
        Assert.NotEmpty(pages);
        var wrong = pages
            .Where(p => p.Value.Text is null || ContentRules.Protected(p.Value.Text)["sitenav"].Count != 1)
            .Select(p => p.Key)
            .ToList();
        Assert.True(wrong.Count == 0, "pages without exactly one <nav class=\"sitenav\">: " + string.Join(", ", wrong));
    }

    [Fact]
    public void Every_template_keeps_the_ReadySET_copyright_footnote()
    {
        // The licence asks for the footnote in every template. The licence page (and any translation
        // of it) is exempt: its body is the licence, guarded byte for byte by the hash test below.
        var templates = Tree.Value.Pages
            .Where(p => p.Key.StartsWith("templates/", StringComparison.Ordinal) && !IsLicencePage(p.Key))
            .ToList();
        Assert.NotEmpty(templates);
        var wrong = templates
            .Where(p => p.Value.Text is null || !ContentRules.Protected(p.Value.Text)["footnote"].Any(IsReadySetFootnote))
            .Select(p => p.Key)
            .ToList();
        Assert.True(wrong.Count == 0, "templates without the ReadySET copyright footnote: " + string.Join(", ", wrong));
    }

    [Fact]
    public void Licence_body_is_the_2004_original()
    {
        Assert.True(Tree.Value.Pages.TryGetValue(ContentRules.Licence, out var page), ContentRules.Licence + " is missing");
        Assert.NotNull(page.Text);
        var body = ContentRules.LicenceBody(page.Text);
        Assert.NotNull(body);
        Assert.Equal(ContentRules.LicenceBodySha256, ContentRules.Sha(Encoding.UTF8.GetBytes(body)));
    }

    // Language-neutral on purpose, so a translated template under templates/<culture>/ passes too.
    private static bool IsReadySetFootnote(string block) =>
        block.Contains("Jason Robbins", StringComparison.Ordinal)
        && block.Contains("readyset-license.html", StringComparison.Ordinal);

    private static bool IsLicencePage(string rel) =>
        rel == ContentRules.Licence || (rel.StartsWith("templates/", StringComparison.Ordinal) && rel.EndsWith("/readyset-license.html", StringComparison.Ordinal));

    private static void AssertNone(params string[] categories)
    {
        var found = Tree.Value.AllProblems().Keys
            .Where(p => categories.Contains(p.Cat))
            .Select(p => $"{p.Cat} {p.Rel}" + (p.Detail.Length > 0 ? " -> " + p.Detail : ""))
            .Order(StringComparer.Ordinal)
            .ToList();
        Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
    }
}
