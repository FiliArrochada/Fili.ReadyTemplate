#!/usr/bin/env dotnet
#:include ../tst/Fili.ReadyTemplate.UnitTests/Content/LinkVerdicts.cs
// Reports dead external links in the templates and docs. Run weekly by .github/workflows/links.yml,
// not on every push: the web changes on its own schedule, and link rot is what dated these pages.
//
//   dotnet run build/check-external-links.cs -- src/Fili.ReadyTemplate/wwwroot [summary.md]
//
// Every distinct http(s) URL is requested once (HEAD, then GET when HEAD is refused). 404, 410,
// 5xx and network failures are DEAD and fail the run; 401, 403 and 429 are BLOCKED (many sites
// refuse automated clients) and only reported. On the Internet Archive, a server error or no answer
// is an outage of the archive and is reported as BLOCKED too; its 404 is still DEAD. The verdicts
// live in LinkVerdicts.cs, which the unit tests compile too. The ReadySET 2003-2004 archive under
// docs/readyset is skipped: its dated links are part of the historical record.

using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Fili.ReadyTemplate.ContentChecks;

if (args.Length is < 1 or > 2 || !Directory.Exists(args[0]))
{
    Console.Error.WriteLine("usage: check-external-links.cs <wwwroot> [summary.md]");
    return 2;
}

var root = Path.GetFullPath(args[0]);
var href = new Regex("href=\"(https?://[^\"#]+)(?:#[^\"]*)?\"", RegexOptions.IgnoreCase);
var pagesByUrl = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
foreach (var dir in new[] { "templates", "docs" })
{
    foreach (var path in Directory.GetFiles(Path.Combine(root, dir), "*.html", SearchOption.AllDirectories))
    {
        // The archive and the licence page (whose body must stay byte-identical to 2004) cannot be fixed.
        var rel = Path.GetRelativePath(root, path).Replace('\\', '/');
        if (rel.StartsWith("docs/readyset/", StringComparison.Ordinal) || rel == "templates/readyset-license.html")
        {
            continue;
        }

        foreach (Match m in href.Matches(File.ReadAllText(path)))
        {
            var url = WebUtility.HtmlDecode(m.Groups[1].Value);

            // A placeholder such as https://COMPANY.example/ or https://PRODUCT-SITE/ is written in capitals;
            // real host names in these pages are lower case.
            var host = url[(url.IndexOf("//", StringComparison.Ordinal) + 2)..].Split('/', ':')[0];
            if (host.Any(char.IsUpper))
            {
                continue;
            }
            if (!pagesByUrl.TryGetValue(url, out var pages))
            {
                pagesByUrl[url] = pages = new SortedSet<string>(StringComparer.Ordinal);
            }

            pages.Add(rel);
        }
    }
}

using var http = new HttpClient(new HttpClientHandler { AllowAutoRedirect = true, MaxAutomaticRedirections = 10 })
{
    Timeout = TimeSpan.FromSeconds(30),
};
http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; link-check)");
http.DefaultRequestHeaders.Accept.ParseAdd("text/html,*/*;q=0.8");

var results = new ConcurrentDictionary<string, (string Verdict, string Detail)>();
await Parallel.ForEachAsync(pagesByUrl.Keys, new ParallelOptions { MaxDegreeOfParallelism = 8 }, async (url, ct) =>
{
    results[url] = await Check(http, url, ct);
});

var dead = pagesByUrl.Keys.Where(u => results[u].Verdict == LinkVerdicts.Dead).ToList();
var blocked = pagesByUrl.Keys.Where(u => results[u].Verdict == LinkVerdicts.Blocked).ToList();
var report = new StringBuilder();
report.AppendLine($"## External links: {pagesByUrl.Count} checked, {dead.Count} dead, {blocked.Count} blocked");
foreach (var (title, list) in new[] { ("Dead", dead), ("Blocked (not a failure)", blocked) })
{
    if (list.Count == 0)
    {
        continue;
    }

    report.AppendLine().AppendLine($"### {title}").AppendLine();
    foreach (var url in list)
    {
        report.AppendLine($"- {url} ({results[url].Detail}) on {string.Join(", ", pagesByUrl[url])}");
    }
}

Console.Write(report);
if (args.Length == 2)
{
    File.AppendAllText(args[1], report.ToString());
}

return dead.Count == 0 ? 0 : 1;

static async Task<(string Verdict, string Detail)> Check(HttpClient http, string url, CancellationToken ct)
{
    try
    {
        using var head = await http.SendAsync(new HttpRequestMessage(HttpMethod.Head, url), HttpCompletionOption.ResponseHeadersRead, ct);
        var code = head.StatusCode;
        if ((int)code >= 400 && code is not HttpStatusCode.NotFound and not HttpStatusCode.Gone)
        {
            // Many servers refuse or mishandle HEAD; ask again with GET before judging.
            using var get = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            code = get.StatusCode;
        }

        return LinkVerdicts.ForStatus(url, (int)code);
    }
    catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
    {
        return LinkVerdicts.ForFailure(url, e is TaskCanceledException ? "timeout" : e.Message);
    }
}
