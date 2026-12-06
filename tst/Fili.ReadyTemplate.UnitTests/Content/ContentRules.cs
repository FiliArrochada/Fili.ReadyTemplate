// The content rules for the static pages under wwwroot/templates and wwwroot/docs: one source for the
// guard tests in this folder and for .claude/scripts/check-content.cs, which compiles this file with
// `#:include`. Moving or renaming it breaks that script's build, which is the intended alarm.
//
// Types and static methods only (the script has top-level statements). Paths inside a tree are
// '/'-separated and relative to wwwroot; line endings are data, never normalised away, so the
// rules behave the same on Windows and on the Linux CI runner.

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Fili.ReadyTemplate.ContentChecks;

/// <summary>One finding: a category such as MISSING or CRLF, the page it is on, and a detail.</summary>
internal sealed record ContentProblem(string Cat, string Rel, string Detail);

/// <summary>A loaded page: its bytes, its text if valid UTF-8, and the ids and links it defines.</summary>
internal sealed class ContentPage
{
    public required byte[] Raw { get; init; }

    public string? Text { get; set; }

    public List<string> Ids { get; } = [];

    public List<string> Links { get; } = [];
}

/// <summary>Parsing and protected-block rules shared by the tests and the checker script.</summary>
internal static class ContentRules
{
    public const string Www = "src/Fili.ReadyTemplate/wwwroot";

    public const string Licence = "templates/readyset-license.html";

    // sha256 of the <body> of ReadySET 0.9.3's readyset-license.html, LF line endings, with this site's
    // sitenav line removed. Regenerate with the checker's --print-licence-hash <zip or html>; never edit by hand.
    public const string LicenceBodySha256 = "d295a7cb9c84b5e2db9997cf716a85521b8e08baaa7ece4d42973699162f4de9";

    public static readonly string[] ContentDirs = ["templates", "docs"];

    // ALL-CAPS hrefs such as LINK-TO-ADR are fill-in placeholders, not links.
    public static readonly Regex Placeholder = new(@"^[A-Z][A-Z0-9_-]*(#.*)?$");

    public static readonly Regex SkipLink = new(@"^(https?:|mailto:|data:|javascript:|tel:|//)", RegexOptions.IgnoreCase);

    private static readonly Regex Comment = new(@"<!--.*?-->", RegexOptions.Singleline);
    private static readonly Regex Tag = new(@"<([a-zA-Z][\w-]*)((?:\s+[^\s=>/""']+(?:\s*=\s*(?:""[^""]*""|'[^']*'|[^\s>]+))?)*)\s*/?>");
    private static readonly Regex Attr = new(@"([^\s=>/""']+)(?:\s*=\s*(?:""([^""]*)""|'([^']*)'|([^\s>]+)))?");

    public static readonly UTF8Encoding StrictUtf8 = new(false, true);

    public static string Sha(byte[] data) => Convert.ToHexStringLower(SHA256.HashData(data));

    /// <summary>Normalises a path; never corrects its case, so case mismatches stay visible.</summary>
    public static string Norm(string path) => Path.GetFullPath(path);

    /// <summary>Collects ids (and &lt;a name&gt;) and href/src links outside HTML comments.</summary>
    public static void Parse(string text, ContentPage info)
    {
        foreach (Match t in Tag.Matches(Comment.Replace(text, "")))
        {
            var name = t.Groups[1].Value.ToLowerInvariant();
            var attrs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match a in Attr.Matches(t.Groups[2].Value))
            {
                var v = a.Groups[2].Success ? a.Groups[2].Value : a.Groups[3].Success ? a.Groups[3].Value : a.Groups[4].Value;
                attrs.TryAdd(a.Groups[1].Value, WebUtility.HtmlDecode(v));
            }

            if (attrs.TryGetValue("id", out var id) && id.Length > 0)
            {
                info.Ids.Add(id);
            }

            if (name == "a" && attrs.TryGetValue("name", out var n) && n.Length > 0)
            {
                info.Ids.Add(n);
            }

            foreach (var k in new[] { "href", "src" })
            {
                if (attrs.TryGetValue(k, out var link) && link.Trim().Length > 0)
                {
                    info.Links.Add(link.Trim());
                }
            }
        }
    }

    /// <summary>Every div opened by <paramref name="opener"/>, up to its balancing &lt;/div&gt;.</summary>
    public static List<string> BalancedDivs(string text, string opener)
    {
        var outList = new List<string>();
        foreach (Match m in Regex.Matches(text, opener))
        {
            int depth = 0;
            string? block = null;
            foreach (Match t in Regex.Matches(text[m.Index..], @"<div\b|</div\s*>", RegexOptions.IgnoreCase))
            {
                depth += t.Value.StartsWith("<div", StringComparison.OrdinalIgnoreCase) ? 1 : -1;
                if (depth == 0)
                {
                    block = text.Substring(m.Index, t.Index + t.Length);
                    break;
                }
            }

            outList.Add(block ?? text[m.Index..]); // unbalanced: compare what is there
        }

        return outList;
    }

    /// <summary>The protected blocks of a page: head, sitenav, footnote, legal1 and the closing "words of wisdom" TODO.</summary>
    public static Dictionary<string, List<string>> Protected(string text)
    {
        static List<string> All(string text, string rx, RegexOptions o) => Regex.Matches(text, rx, o).Select(m => m.Value).ToList();
        var wisdom = BalancedDivs(text, @"<div class=""todo""\s*>")
            .Where(b => Regex.IsMatch(b, @"words\s+of\s+wisdom", RegexOptions.IgnoreCase)).TakeLast(1).ToList();
        return new()
        {
            ["head"] = All(text, @"<head\b[^>]*>.*?</head\s*>", RegexOptions.Singleline | RegexOptions.IgnoreCase),
            ["sitenav"] = All(text, @"<nav class=""sitenav"".*?</nav\s*>", RegexOptions.Singleline),
            ["footnote"] = BalancedDivs(text, @"<div class=""footnote""\s*>"),
            ["legal1"] = BalancedDivs(text, @"<div class=""legal1""\s*>"),
            ["wisdom"] = wisdom,
        };
    }

    /// <summary>The licence page's body with LF line endings and the sitenav line removed; null without a body.</summary>
    public static string? LicenceBody(string text)
    {
        var m = Regex.Match(text.Replace("\r\n", "\n"), @"<body\b[^>]*>(.*)</body\s*>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
        return m.Success ? Regex.Replace(m.Groups[1].Value, @"<nav class=""sitenav"".*?</nav>\n", "", RegexOptions.Singleline) : null;
    }
}

/// <summary>All content pages of one tree (a repo checkout, a snapshot or an extracted ref) and their problems.</summary>
internal sealed class ContentTree
{
    private static readonly Regex MojibakePattern = new("[ÂÃ][\u0080-¿]");

    // A culture folder such as pt or pt-BR, holding translations of the pages beside it.
    private static readonly Regex CultureFolder = new(@"^[a-z]{2}(-[A-Z]{2})?$");

    private readonly List<ContentProblem> problems = [];

    public ContentTree(string repoRoot)
    {
        WwwDir = ContentRules.Norm(Path.Combine(repoRoot, ContentRules.Www));
        foreach (var d in ContentRules.ContentDirs)
        {
            var dir = Path.Combine(WwwDir, d);
            if (!Directory.Exists(dir))
            {
                continue;
            }

            // Filter the extension ourselves: a "*.html" pattern ignores case on Windows but not on Linux.
            var files = Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories)
                .Where(f => Path.GetExtension(f).Equals(".html", StringComparison.OrdinalIgnoreCase))
                .Order(StringComparer.Ordinal);
            foreach (var p in files)
            {
                Load(p);
            }
        }
    }

    public string WwwDir { get; }

    /// <summary>Pages by '/'-separated path relative to wwwroot, such as templates/plan.html.</summary>
    public SortedDictionary<string, ContentPage> Pages { get; } = new(StringComparer.Ordinal);

    /// <summary>Every problem in the tree, counted, so a second identical broken link is still visible.</summary>
    public Dictionary<ContentProblem, int> AllProblems()
    {
        var counts = new Dictionary<ContentProblem, int>();
        foreach (var p in problems.Concat(LinkProblems()).Concat(TranslationProblems()))
        {
            counts[p] = counts.GetValueOrDefault(p) + 1;
        }

        return counts;
    }

    private string RelOf(string full) => Path.GetRelativePath(WwwDir, full).Replace('\\', '/');

    private void Load(string path)
    {
        var rel = RelOf(path);
        var info = new ContentPage { Raw = File.ReadAllBytes(path) };
        Pages[rel] = info;
        if (info.Raw.Contains((byte)'\r'))
        {
            problems.Add(new("CRLF", rel, ""));
        }

        try
        {
            info.Text = ContentRules.StrictUtf8.GetString(info.Raw);
        }
        catch (DecoderFallbackException e)
        {
            problems.Add(new("ENCODING", rel, e.Message.Length > 80 ? e.Message[..80] : e.Message));
            return;
        }

        // UTF-8 read as Latin-1 and saved again ("InÃ­cio" for "Início") is still valid UTF-8, so the
        // decode above passes it. Its tell is Ã or Â followed by a character in U+0080..U+00BF, which
        // no Portuguese or English word contains.
        if (MojibakePattern.Match(info.Text) is { Success: true } m)
        {
            problems.Add(new("MOJIBAKE", rel, m.Value));
        }

        ContentRules.Parse(info.Text, info);
        foreach (var g in info.Ids.GroupBy(i => i, StringComparer.Ordinal).Where(g => g.Count() > 1))
        {
            problems.Add(new("DUPLICATE-ID", rel, g.Key));
        }
    }

    // (exists, caseMatches): GitHub Pages is case-sensitive, Windows is not, so compare exact names.
    private (bool Exists, bool CaseOk) ExactExists(string full)
    {
        if (!File.Exists(full) && !Directory.Exists(full))
        {
            return (false, false);
        }

        var rel = Path.GetRelativePath(WwwDir, full);
        if (rel == ".." || rel.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) || Path.IsPathRooted(rel))
        {
            return (true, true); // outside wwwroot: existence is all that can be checked
        }

        var cur = WwwDir;
        foreach (var part in rel.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            var names = Directory.EnumerateFileSystemEntries(cur).Select(Path.GetFileName);
            if (!names.Contains(part, StringComparer.Ordinal))
            {
                return (true, false);
            }

            cur = Path.Combine(cur, part);
        }

        return (true, true);
    }

    // A translation lives in a culture folder beside its original (templates/pt/plan.html for
    // templates/plan.html). Other pages link to its sections by the original's ids, so a copy that
    // lacks or adds a section id has drifted from the original. ALL-CAPS ids are fill-in
    // placeholders a translation may translate (TERMNAME, NOME-DO-TERMO), so they are not compared.
    private IEnumerable<ContentProblem> TranslationProblems()
    {
        foreach (var (rel, info) in Pages)
        {
            var parts = rel.Split('/');
            if (parts.Length < 3 || !CultureFolder.IsMatch(parts[^2]) || info.Text is null)
            {
                continue;
            }

            var original = string.Join('/', parts[..^2].Append(parts[^1]));
            if (!Pages.TryGetValue(original, out var orig) || orig.Text is null)
            {
                yield return new("TRANSLATION-IDS", rel, "no original " + original);
                continue;
            }

            static HashSet<string> Real(IEnumerable<string> ids) =>
                ids.Where(i => !ContentRules.Placeholder.IsMatch(i)).ToHashSet(StringComparer.Ordinal);
            var want = Real(orig.Ids);
            var have = Real(info.Ids);
            foreach (var id in want.Except(have).Order(StringComparer.Ordinal))
            {
                yield return new("TRANSLATION-IDS", rel, "missing id " + id);
            }

            foreach (var id in have.Except(want).Order(StringComparer.Ordinal))
            {
                yield return new("TRANSLATION-IDS", rel, "extra id " + id);
            }
        }
    }

    private IEnumerable<ContentProblem> LinkProblems()
    {
        var shell = Path.Combine(WwwDir, "index.html");
        foreach (var (rel, info) in Pages)
        {
            var here = Path.GetDirectoryName(Path.Combine(WwwDir, rel))!;
            foreach (var link in info.Links)
            {
                if (ContentRules.SkipLink.IsMatch(link) || ContentRules.Placeholder.IsMatch(link) || link is "#" or "#top")
                {
                    continue;
                }

                var hash = link.IndexOf('#');
                var path = hash < 0 ? link : link[..hash];
                var frag = hash < 0 ? "" : Uri.UnescapeDataString(link[(hash + 1)..]);
                var q = path.IndexOf('?');
                path = Uri.UnescapeDataString(q < 0 ? path : path[..q]);
                string target = path.Length == 0 ? Path.Combine(WwwDir, rel)
                    : path.StartsWith('/') ? ContentRules.Norm(Path.Combine(WwwDir, path.TrimStart('/')))
                    : ContentRules.Norm(Path.Combine(here, path));
                if (path.Length > 0)
                {
                    if (target == shell || target.TrimEnd(Path.DirectorySeparatorChar) == WwwDir)
                    {
                        continue; // the site shell
                    }

                    var (exists, caseOk) = ExactExists(target);
                    if (!exists)
                    {
                        yield return new("MISSING", rel, link);
                        continue;
                    }

                    if (!caseOk)
                    {
                        yield return new("CASE", rel, link);
                        continue;
                    }
                }

                var trel = RelOf(target);
                if (frag.Length > 0 && Pages.TryGetValue(trel, out var tp) && tp.Text is not null && !tp.Ids.Contains(frag))
                {
                    yield return new("ANCHOR", rel, link);
                }
            }
        }
    }
}
