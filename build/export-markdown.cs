#!/usr/bin/env dotnet
#:package AngleSharp
#:include ../tst/Fili.ReadyTemplate.UnitTests/Content/MarkdownExport.cs
// Writes a Markdown copy beside every template in a published site, so each template can be
// downloaded as .md and kept next to the code. Run by the Pages workflow after `dotnet publish`:
//
//   dotnet run build/export-markdown.cs -- <publish>/wwwroot <site-url>
//
// <site-url> is where the site is served (ending in '/'); relative links in a template become
// absolute against it, so they keep working in a downloaded file. The conversion itself lives in
// MarkdownExport.cs, which the unit tests compile too. The navigation pages (browse, index) are
// skipped; the licence page is converted, since every template's footnote points at it.

using Fili.ReadyTemplate.ContentChecks;

if (args.Length != 2 || !Directory.Exists(args[0]) || !Uri.TryCreate(args[1], UriKind.Absolute, out var site) || !args[1].EndsWith('/'))
{
    Console.Error.WriteLine("usage: export-markdown.cs <wwwroot> <site-url ending in '/'>");
    return 2;
}

var templates = Path.Combine(args[0], "templates");
var skip = new HashSet<string>(StringComparer.Ordinal) { "browse.html", "index.html" };
var count = 0;
foreach (var path in Directory.GetFiles(templates, "*.html", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
{
    if (skip.Contains(Path.GetFileName(path)))
    {
        continue;
    }

    var rel = "templates/" + Path.GetRelativePath(templates, path).Replace('\\', '/');
    var md = MarkdownExport.Convert(File.ReadAllText(path), new Uri(site, rel));
    File.WriteAllText(Path.ChangeExtension(path, ".md"), md);
    count++;
}

Console.WriteLine($"wrote {count} Markdown files under {templates}");
return count > 0 ? 0 : 1;
