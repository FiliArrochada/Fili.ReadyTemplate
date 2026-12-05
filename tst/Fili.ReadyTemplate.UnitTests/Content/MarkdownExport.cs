// Converts a template page to Markdown: one source for the unit tests in this folder and for
// build/export-markdown.cs, which compiles this file with `#:include` and writes a .md beside every
// published template. Moving or renaming it breaks that script's build, which is the intended alarm.
//
// Written for the templates' own small vocabulary (headings, paragraphs, dl question lists,
// key-value header tables, tables, lists, the TODO/TIP/footnote boxes) rather than for HTML in
// general, so the output reads like a hand-written Markdown template.

using System.Text;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace Fili.ReadyTemplate.ContentChecks;

internal static class MarkdownExport
{
    /// <summary>
    /// Converts one page. <paramref name="pageUrl"/> is the page's absolute URL on the site: relative
    /// links become absolute against it, so links keep working in a downloaded file.
    /// </summary>
    public static string Convert(string html, Uri pageUrl)
    {
        var doc = new HtmlParser().ParseDocument(html);
        foreach (var n in doc.QuerySelectorAll("nav.sitenav, script, style"))
        {
            n.Remove();
        }

        var sb = new StringBuilder();
        new Writer(pageUrl).Blocks(doc.Body!.ChildNodes, sb, "");
        return Regex.Replace(sb.ToString(), @"\n{3,}", "\n\n").Trim() + "\n";
    }

    private sealed class Writer(Uri pageUrl)
    {
        // Placeholder links (LINK-TO-X, ALL-CAPS) stay as written; so do mailto/https and the like.
        private static readonly Regex Placeholder = new("^[A-Z0-9][A-Z0-9_./-]*$");

        public void Blocks(IEnumerable<INode> nodes, StringBuilder sb, string indent)
        {
            var inline = new StringBuilder();

            void FlushInline()
            {
                var s = Norm(inline.ToString()).Trim();
                if (s.Length > 0)
                {
                    sb.Append(indent).Append(s).Append("\n\n");
                }

                inline.Clear();
            }

            foreach (var c in nodes)
            {
                if (c is IText || (c is IElement ie && !IsBlock(ie)))
                {
                    inline.Append(InlineNode(c));
                    continue;
                }

                if (c is IComment)
                {
                    continue;
                }

                if (c is not IElement e)
                {
                    continue;
                }

                FlushInline();
                switch (e.LocalName)
                {
                    case "h1" or "h2" or "h3" or "h4" or "h5":
                        // The page title is an h2; it becomes the document's single "#".
                        var level = Math.Max(1, e.LocalName[1] - '0' - 1);
                        sb.Append('\n').Append(new string('#', level)).Append(' ').Append(Inline(e)).Append("\n\n");
                        break;
                    case "ul" or "ol":
                        List(e, sb, indent);
                        break;
                    case "dl":
                        foreach (var d in e.Children)
                        {
                            if (d.LocalName == "dt")
                            {
                                sb.Append(indent).Append("**").Append(Inline(d)).Append("**\n\n");
                            }
                            else if (d.LocalName == "dd")
                            {
                                Boxed(d, sb, indent);
                            }
                        }

                        break;
                    case "table":
                        Table(e, sb, indent);
                        break;
                    case "pre":
                        sb.Append(indent).Append("```\n").Append(e.TextContent.Trim('\n')).Append("\n```\n\n");
                        break;
                    case "div" when IsBox(e):
                        Boxed(e, sb, indent);
                        break;
                    default:
                        Blocks(e.ChildNodes, sb, indent);
                        break;
                }
            }

            FlushInline();
        }

        // Answers, TODO/TIP boxes and the footnote are quoted, so they stand apart from the questions.
        private void Boxed(IElement e, StringBuilder sb, string indent)
        {
            if (e.Children.Any(IsBlock))
            {
                Blocks(e.ChildNodes, sb, indent + "> ");
            }
            else
            {
                var s = Inline(e);
                if (s.Length > 0)
                {
                    sb.Append(indent).Append("> ").Append(s).Append("\n\n");
                }
            }
        }

        private void List(IElement e, StringBuilder sb, string indent)
        {
            var i = 0;
            foreach (var li in e.Children.Where(x => x.LocalName == "li"))
            {
                var marker = e.LocalName == "ol" ? $"{++i}. " : "- ";
                var text = new StringBuilder();
                var nested = new StringBuilder();
                foreach (var c in li.ChildNodes)
                {
                    if (c is IElement ce && IsBlock(ce))
                    {
                        Blocks([ce], nested, indent + "    ");
                    }
                    else
                    {
                        text.Append(InlineNode(c));
                    }
                }

                sb.Append(indent).Append(marker).Append(Norm(text.ToString()).Trim()).Append('\n');
                if (nested.Length > 0)
                {
                    sb.Append('\n').Append(nested);
                }
            }

            sb.Append('\n');
        }

        private void Table(IElement table, StringBuilder sb, string indent)
        {
            var rows = table.QuerySelectorAll("tr").Where(r => r.Closest("table") == table).ToList();

            // A header table (one th and one td per row) reads better as a field list.
            if (rows.Count > 0 && rows.All(r => r.Children.Length == 2 && r.Children[0].LocalName == "th" && r.Children[1].LocalName == "td"))
            {
                foreach (var r in rows)
                {
                    sb.Append(indent).Append("- **").Append(Inline(r.Children[0]).TrimEnd(':')).Append(":** ")
                      .Append(Cell(r.Children[1])).Append('\n');
                }

                sb.Append('\n');
                return;
            }

            var cells = rows
                .Select(r => r.Children.Where(c => c.LocalName is "td" or "th").Select(c => Cell(c).Replace("|", "\\|")).ToList())
                .Where(r => r.Count > 0)
                .ToList();
            if (cells.Count == 0)
            {
                return;
            }

            var width = cells.Max(r => r.Count);
            for (var i = 0; i < cells.Count; i++)
            {
                var r = cells[i];
                while (r.Count < width)
                {
                    r.Add("");
                }

                sb.Append(indent).Append("| ").Append(string.Join(" | ", r)).Append(" |\n");
                if (i == 0)
                {
                    sb.Append(indent).Append('|').Append(string.Concat(Enumerable.Repeat(" --- |", width))).Append('\n');
                }
            }

            sb.Append('\n');
        }

        // A cell on one line: blocks joined with <br>, list items numbered or dashed.
        private string Cell(IElement cell)
        {
            var parts = new List<string>();
            var buf = new StringBuilder();

            void Flush()
            {
                var s = Norm(buf.ToString()).Trim();
                if (s.Length > 0)
                {
                    parts.Add(s);
                }

                buf.Clear();
            }

            foreach (var n in cell.ChildNodes)
            {
                if (n is IElement e && e.LocalName is "ul" or "ol")
                {
                    Flush();
                    var i = 0;
                    foreach (var li in e.Children.Where(x => x.LocalName == "li"))
                    {
                        parts.Add((e.LocalName == "ol" ? $"{++i}. " : "- ") + Inline(li));
                    }
                }
                else if (n is IElement b && b.LocalName is "p" or "div" or "br")
                {
                    Flush();
                    if (b.LocalName != "br")
                    {
                        parts.Add(Inline(b));
                    }
                }
                else
                {
                    buf.Append(InlineNode(n));
                }
            }

            Flush();
            return string.Join("<br>", parts.Where(p => p.Length > 0));
        }

        private string Inline(IElement e) => Norm(string.Concat(e.ChildNodes.Select(InlineNode))).Trim();

        private string InlineNode(INode n)
        {
            // A "<" in the text (a page that shows a tag name) would be live HTML in Markdown.
            if (n is IText t)
            {
                return t.Data.Replace("<", "&lt;");
            }

            if (n is not IElement e)
            {
                return "";
            }

            var inner = Norm(string.Concat(e.ChildNodes.Select(InlineNode))).Trim();
            return e.LocalName switch
            {
                // href="#" marks a link the team fills in (an issue number): keep the text, not a link to this page.
                "a" when e.GetAttribute("href") == "#" => inner,
                "a" when e.GetAttribute("href") is string href => $"[{inner}]({Href(href)})",
                "strong" or "b" when inner.Length > 0 => $"**{inner}**",
                "em" or "i" when inner.Length > 0 => $"*{inner}*",
                "tt" or "code" when inner.Length > 0 => $"`{inner}`",
                "br" => " ",
                _ => " " + inner + " ",
            };
        }

        private string Href(string href)
        {
            if (href.Length == 0 || Placeholder.IsMatch(href) || Uri.TryCreate(href, UriKind.Absolute, out _))
            {
                return href;
            }

            return new Uri(pageUrl, href).AbsoluteUri;
        }

        private static bool IsBox(IElement e)
        {
            var cls = e.ClassName ?? "";
            return cls.Contains("todo") || cls.Contains("tip") || cls.Contains("footnote") || cls.Contains("legal1");
        }

        private static bool IsBlock(IElement e) =>
            e.LocalName is "p" or "ul" or "ol" or "dl" or "table" or "div" or "pre" or "blockquote"
                or "h1" or "h2" or "h3" or "h4" or "h5";

        private static string Norm(string s) => Regex.Replace(s, @"\s+", " ");
    }
}
