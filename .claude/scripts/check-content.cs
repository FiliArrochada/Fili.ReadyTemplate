#!/usr/bin/env dotnet
#:include ../../tst/Fili.ReadyTemplate.UnitTests/Content/ContentRules.cs
// Content checker for the static pages under wwwroot/templates and wwwroot/docs.
//
// The rules themselves (parsing, links, protected blocks, the licence hash) live in the included
// ContentRules.cs, which the unit tests compile too: one source, so the guard tests and this
// checker cannot drift apart. This file adds baselines, git, the diff and the command line.
//
// Compares the working tree with a baseline and reports only what is NEW relative to it ("pass" means
// no new problems). The baseline is either a snapshot directory taken before a run (--baseline) or a
// git ref (--ref, default HEAD). Git state is never written: refs are read with `git archive`, and git
// runs with GIT_OPTIONAL_LOCKS=0.
//
// Checks (each output line starts with its category):
//   MISSING / CASE     relative link to a file that does not exist / exists with different case
//   ANCHOR             link to a #fragment that the target page does not define
//   CRLF / ENCODING    line endings other than LF / file is not valid UTF-8
//   DUPLICATE-ID       an id defined twice on one page
//   CHANGED-<block>    a protected block differs from the baseline: head, sitenav, footnote, legal1, wisdom
//   LOST-IDS           ids (or <a name>) the baseline page had and the current page lacks
//   DELETED / ADDED    a page the baseline had and the tree lacks / a new page
//   LICENCE            readyset-license.html body no longer matches the 2004 original
//   OUT-OF-SCOPE       (with --allow) a file changed, created or deleted outside the allowlist
//   GIT-STATE          (with --baseline) HEAD, staged files or stash list differ from the snapshot
//   BUDGET             (warning, with --budget) a page grew more than N% in lines against the baseline
//   UNMET-EXPECT       (with --expect) a line the expectations file lists did not occur
// ALL-CAPS hrefs such as LINK-TO-ADR are fill-in placeholders and are ignored.
//
// Usage, from the repository root (or pass --root); a .NET 10 file-based app, no project needed:
//   dotnet run .claude/scripts/check-content.cs -- --snapshot DIR             # before a run
//   dotnet run .claude/scripts/check-content.cs -- --baseline DIR [--allow F] # during/after a run
//   dotnet run .claude/scripts/check-content.cs -- --ref v0.2.0               # against a git ref
//   dotnet run .claude/scripts/check-content.cs -- --baseline DIR --files templates/plan.html
//   dotnet run .claude/scripts/check-content.cs -- --print-licence-hash src/ReadySET-0-9-3.zip
// Options: --files P...  report only on these pages (paths relative to wwwroot or the repo);
//          --allow FILE  text file of repo-relative paths that may change, one per line, # comments;
//          --budget N    warn on pages that grew more than N% in lines; --all  also list baseline problems;
//          --expect FILE intended changes, one exact output line each ("ADDED templates/adr.html"),
//                        # comments, no wildcards: listed lines print as EXPECTED and are not counted,
//                        a listed line that does not occur is reported as UNMET-EXPECT and counted.
// Exit: 0 no new problems, 1 new problems, 2 usage or environment error. BUDGET lines are warnings.
//
// No NuGet packages on purpose: the repo uses Central Package Management, and a small tag tokenizer
// is enough for these hand-written pages. JSON uses JsonNode (no reflection), so the app stays
// trim/AOT-clean under TreatWarningsAsErrors.

using System.Diagnostics;
using System.Formats.Tar;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Fili.ReadyTemplate.ContentChecks;
using static Fili.ReadyTemplate.ContentChecks.ContentRules;
using Problem = Fili.ReadyTemplate.ContentChecks.ContentProblem;
using Tree = Fili.ReadyTemplate.ContentChecks.ContentTree;

return Checker.Run(args);

sealed class UsageException(string message) : Exception(message);

static class Checker
{
    const string NotCovered = "non-ASCII text, inline styles, scripts, external images, email addresses, unknown CSS classes, AI-authorship mentions";

    public static int Run(string[] args)
    {
        try
        {
            return Execute(args);
        }
        catch (UsageException e)
        {
            Console.Error.WriteLine($"ERROR {e.Message}");
            return 2;
        }
    }

    static string Tag16(string category) => category.Length < 16 ? category.PadRight(16) : category + " ";

    static string Collapse(string line) => string.Join(' ', line.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries));

    static HashSet<string> ReadExpectations(string path)
    {
        if (!File.Exists(path)) throw new UsageException($"--expect file not found: {path}");
        var set = new HashSet<string>(StringComparer.Ordinal);
        foreach (var raw in File.ReadAllLines(path))
        {
            var line = Collapse(raw);
            if (line.Length == 0 || line.StartsWith('#')) continue;
            if (line.IndexOfAny(['*', '?']) >= 0)
                throw new UsageException($"--expect takes exact lines, no wildcards: {line}");
            if (!line.Contains(' '))
                throw new UsageException($"--expect line needs a category and a path, one per line: {line}");
            set.Add(line);
        }
        return set;
    }

    // ------------------------------------------------------------ git and baselines
    static (int Code, byte[] Out, string Err) Git(string root, params string[] args)
    {
        var psi = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        psi.ArgumentList.Add("-C");
        psi.ArgumentList.Add(root);
        foreach (var a in args) psi.ArgumentList.Add(a);
        psi.Environment["GIT_OPTIONAL_LOCKS"] = "0";
        Process p;
        try
        {
            p = Process.Start(psi) ?? throw new UsageException("could not start git");
        }
        catch (System.ComponentModel.Win32Exception)
        {
            throw new UsageException("git is not on PATH");
        }
        using var ms = new MemoryStream();
        var err = p.StandardError.ReadToEndAsync();
        p.StandardOutput.BaseStream.CopyTo(ms);
        p.WaitForExit();
        return (p.ExitCode, ms.ToArray(), err.Result);
    }

    static string? GitText(string root, params string[] args)
    {
        var (code, outBytes, _) = Git(root, args);
        return code == 0 ? Encoding.UTF8.GetString(outBytes).Trim() : null;
    }

    static List<string> RepoFiles(string root)
    {
        var (code, outBytes, _) = Git(root, "ls-files", "-co", "--exclude-standard", "-z");
        if (code == 0)
            return Encoding.UTF8.GetString(outBytes).Split('\0', StringSplitOptions.RemoveEmptyEntries).Order(StringComparer.Ordinal).ToList();
        string[] skip = [".git", "bin", "obj"];
        return Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(root, f).Replace('\\', '/'))
            .Where(f => !f.Split('/').Intersect(skip).Any())
            .Order(StringComparer.Ordinal).ToList();
    }

    static Dictionary<string, string?> GitState(string root) => new()
    {
        ["head"] = GitText(root, "rev-parse", "HEAD"),
        ["staged"] = GitText(root, "diff", "--cached", "--name-only"),
        ["stash"] = GitText(root, "stash", "list"),
    };

    static void TakeSnapshot(string root, string dest)
    {
        dest = Norm(dest);
        if (Directory.Exists(dest) && Directory.EnumerateFileSystemEntries(dest).Any())
            throw new UsageException($"snapshot directory is not empty: {dest}");
        var relToRepo = Path.GetRelativePath(root, dest);
        if (!relToRepo.StartsWith("..", StringComparison.Ordinal) && !Path.IsPathRooted(relToRepo))
            throw new UsageException("the snapshot must live outside the repository (use the session scratchpad)");
        var files = new JsonObject();
        foreach (var f in RepoFiles(root))
        {
            var src = Path.Combine(root, f);
            if (!File.Exists(src)) continue;
            var data = File.ReadAllBytes(src);
            files[f] = Sha(data);
            var to = Path.Combine(dest, "tree", f);
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.WriteAllBytes(to, data);
        }
        var git = new JsonObject();
        foreach (var (k, v) in GitState(root)) git[k] = v;
        Directory.CreateDirectory(dest);
        var manifest = new JsonObject { ["files"] = files, ["git"] = git };
        File.WriteAllText(Path.Combine(dest, "manifest.json"), manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"snapshot: {files.Count} files -> {dest}");
    }

    static string ExtractRef(string root, string gitRef, string tmp)
    {
        if (Git(root, "rev-parse", "--verify", "--quiet", gitRef + "^{commit}").Code != 0)
            throw new UsageException($"not a valid git ref: {gitRef}");
        var (code, tar, err) = Git(root, "archive", gitRef, Www);
        if (code != 0) throw new UsageException($"git archive {gitRef} failed: {err.Trim()}");
        TarFile.ExtractToDirectory(new MemoryStream(tar), tmp, overwriteFiles: true);
        return tmp;
    }

    static void PrintLicenceHash(string path)
    {
        string text;
        if (path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
        {
            using var z = ZipFile.OpenRead(path);
            var e = z.Entries.FirstOrDefault(x => x.FullName.EndsWith("templates/readyset-license.html", StringComparison.Ordinal))
                ?? throw new UsageException("no templates/readyset-license.html in the zip");
            using var s = e.Open();
            using var r = new StreamReader(s, Encoding.Latin1);
            text = r.ReadToEnd();
        }
        else
        {
            text = File.ReadAllText(path, Encoding.UTF8);
        }
        var body = LicenceBody(text) ?? throw new UsageException("no <body> found");
        Console.WriteLine(Sha(Encoding.UTF8.GetBytes(body)));
    }

    static string? FindRoot()
    {
        for (var d = new DirectoryInfo(Directory.GetCurrentDirectory()); d is not null; d = d.Parent)
            if (Directory.Exists(Path.Combine(d.FullName, Www))) return d.FullName;
        return null;
    }

    // ------------------------------------------------------------ main
    static int Execute(string[] args)
    {
        string? root = null, gitRef = null, baseline = null, snapshot = null, licenceHash = null, allow = null, expect = null;
        double? budget = null;
        bool all = false;
        List<string>? files = null;
        for (int i = 0; i < args.Length; i++)
        {
            string Next() => i + 1 < args.Length ? args[++i] : throw new UsageException($"{args[i]} needs a value");
            switch (args[i])
            {
                case "--root": root = Next(); break;
                case "--ref": gitRef = Next(); break;
                case "--baseline": baseline = Next(); break;
                case "--snapshot": snapshot = Next(); break;
                case "--print-licence-hash": licenceHash = Next(); break;
                case "--allow": allow = Next(); break;
                case "--expect": expect = Next(); break;
                case "--budget":
                    budget = double.TryParse(Next(), System.Globalization.CultureInfo.InvariantCulture, out var b) ? b : throw new UsageException("--budget needs a number");
                    break;
                case "--all": all = true; break;
                case "--files":
                    files = [];
                    while (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal)) files.Add(args[++i]);
                    if (files.Count == 0) throw new UsageException("--files needs at least one path");
                    break;
                case "-h" or "--help":
                    Console.WriteLine("See the header comment of check-content.cs for usage.");
                    return 0;
                default: throw new UsageException($"unknown argument: {args[i]}");
            }
        }
        if (new[] { gitRef, baseline, snapshot, licenceHash }.Count(x => x is not null) > 1)
            throw new UsageException("use only one of --ref, --baseline, --snapshot, --print-licence-hash");

        if (licenceHash is not null) { PrintLicenceHash(licenceHash); return 0; }
        root = root is not null ? Norm(root) : FindRoot() ?? throw new UsageException($"no {Www} here or above; pass --root");
        if (!Directory.Exists(Path.Combine(root, Www))) throw new UsageException($"no {Www} under {root}");
        if (snapshot is not null) { TakeSnapshot(root, snapshot); return 0; }

        var cur = new Tree(root);
        Tree baseTree;
        string label;
        var tmp = Directory.CreateTempSubdirectory("check-content-");
        try
        {
            if (baseline is not null)
            {
                if (!File.Exists(Path.Combine(baseline, "manifest.json"))) throw new UsageException($"not a snapshot directory: {baseline}");
                baseTree = new Tree(Path.Combine(baseline, "tree"));
                label = $"snapshot {baseline}";
            }
            else
            {
                gitRef ??= "HEAD";
                baseTree = new Tree(ExtractRef(root, gitRef, tmp.FullName));
                label = $"ref {gitRef}";
            }
        }
        finally
        {
            tmp.Delete(recursive: true);
        }

        HashSet<string>? scope = null;
        if (files is not null)
        {
            scope = files.Select(f => { var s = f.Replace('\\', '/'); var k = s.IndexOf(Www + "/", StringComparison.Ordinal); return k < 0 ? s : s[(k + Www.Length + 1)..]; }).ToHashSet();
            var unknown = scope.Where(s => !cur.Pages.ContainsKey(s) && !baseTree.Pages.ContainsKey(s)).Order(StringComparer.Ordinal).ToList();
            if (unknown.Count > 0) throw new UsageException($"not content pages: {string.Join(", ", unknown)}");
        }
        bool InScope(string rel) => scope is null || scope.Contains(rel);
        static string Fmt(Problem p) => Tag16(p.Cat) + p.Rel + (p.Detail.Length > 0 ? " -> " + p.Detail : "");
        static int ByCategory(Problem a, Problem b) =>
            string.CompareOrdinal(a.Cat, b.Cat) is var c and not 0 ? c : string.CompareOrdinal(a.Rel, b.Rel) is var r and not 0 ? r : string.CompareOrdinal(a.Detail, b.Detail);

        // problems as multisets, so a second identical broken link is still "new"
        var now = cur.AllProblems();
        var before = baseTree.AllProblems();
        var lines = new List<string>();
        var oldLines = new List<string>();
        var keys = now.Keys.ToList();
        keys.Sort(ByCategory);
        foreach (var p in keys)
        {
            if (!InScope(p.Rel)) continue;
            int n = now[p] - before.GetValueOrDefault(p);
            if (n > 0) lines.Add(Fmt(p) + (n > 1 ? $"  (x{n})" : ""));
            if (all) for (int k = 0; k < Math.Min(now[p], before.GetValueOrDefault(p)); k++) oldLines.Add(Fmt(p) + "  [baseline]");
        }

        foreach (var rel in cur.Pages.Keys.Union(baseTree.Pages.Keys).Order(StringComparer.Ordinal))
        {
            if (!InScope(rel)) continue;
            baseTree.Pages.TryGetValue(rel, out var b);
            cur.Pages.TryGetValue(rel, out var c);
            if (c is null) { lines.Add(Tag16("DELETED") + rel); continue; }
            if (b is null) { lines.Add(Tag16("ADDED") + rel); continue; }
            if (b.Text is null || c.Text is null) continue;
            var pb = Protected(b.Text);
            var pc = Protected(c.Text);
            foreach (var k in pb.Keys)
                if (!pb[k].SequenceEqual(pc[k], StringComparer.Ordinal)) lines.Add(Tag16("CHANGED-" + k) + rel);
            var lost = b.Ids.Except(c.Ids, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
            if (lost.Count > 0) lines.Add(Tag16("LOST-IDS") + $"{rel}: {string.Join(", ", lost)}");
            if (budget is { } limit)
            {
                int nb = b.Text.Count(ch => ch == '\n'), nc = c.Text.Count(ch => ch == '\n');
                if (nb > 0 && (nc - nb) * 100.0 / nb > limit)
                    lines.Add(Tag16("BUDGET") + $"{rel}: {nb} -> {nc} lines (+{(nc - nb) * 100.0 / nb:F0}% > {limit:G}%)");
            }
        }

        if (InScope(Licence))
        {
            cur.Pages.TryGetValue(Licence, out var lic);
            var body = lic?.Text is { } lt ? LicenceBody(lt) : null;
            if (body is null) lines.Add(Tag16("LICENCE") + $"{Licence} missing or unreadable");
            else if (Sha(Encoding.UTF8.GetBytes(body)) != LicenceBodySha256) lines.Add(Tag16("LICENCE") + $"{Licence} body differs from the 2004 original");
        }

        var changedNote = "";
        if (baseline is not null)
        {
            var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(baseline, "manifest.json")))!;
            var then = manifest["files"]!.AsObject().ToDictionary(kv => kv.Key, kv => (string?)kv.Value, StringComparer.Ordinal);
            var nowFiles = RepoFiles(root).Where(f => File.Exists(Path.Combine(root, f)))
                .ToDictionary(f => f, f => (string?)Sha(File.ReadAllBytes(Path.Combine(root, f))), StringComparer.Ordinal);
            var changed = then.Keys.Union(nowFiles.Keys)
                .Where(f => then.GetValueOrDefault(f) != nowFiles.GetValueOrDefault(f)).Order(StringComparer.Ordinal).ToList();
            if (allow is not null)
            {
                var allowed = File.ReadAllLines(allow).Select(l => l.Trim().Replace('\\', '/'))
                    .Where(l => l.Length > 0 && !l.StartsWith('#')).ToHashSet(StringComparer.Ordinal);
                foreach (var f in changed.Where(f => !allowed.Contains(f)))
                {
                    var how = !then.ContainsKey(f) ? "created" : !nowFiles.ContainsKey(f) ? "deleted" : "changed";
                    lines.Add(Tag16("OUT-OF-SCOPE") + $"{f} ({how})");
                }
            }
            var st = GitState(root);
            foreach (var (k, v) in manifest["git"]!.AsObject())
                if (st.GetValueOrDefault(k) != (string?)v) lines.Add(Tag16("GIT-STATE") + $"{k} changed since the snapshot");
            changedNote = $", {changed.Count} files changed since the snapshot";
        }

        // --expect: exact lines (whitespace runs collapsed) that this run is meant to produce, such as
        // "ADDED templates/adr.html". A listed line is reported but not counted; a listed line that
        // does not occur is itself a problem, so an expectation can never hide more than it names.
        var expectedLines = new List<string>();
        if (expect is not null)
        {
            var wanted = ReadExpectations(expect);
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int k = lines.Count - 1; k >= 0; k--)
            {
                var key = Collapse(lines[k]);
                if (!wanted.Contains(key)) continue;
                seen.Add(key);
                expectedLines.Insert(0, "EXPECTED " + lines[k]);
                lines.RemoveAt(k);
            }
            foreach (var w in wanted.Where(w => !seen.Contains(w)).Order(StringComparer.Ordinal))
                lines.Add(Tag16("UNMET-EXPECT") + w);
        }

        var errors = lines.Count(l => !l.StartsWith("BUDGET", StringComparison.Ordinal));
        foreach (var l in lines.Concat(expectedLines).Concat(oldLines)) Console.WriteLine(l);
        var expectedNote = expect is null ? "" : $", {expectedLines.Count} expected";
        Console.WriteLine($"{cur.Pages.Count} pages vs {label}: {errors} new problems{expectedNote}, {lines.Count - errors} budget warnings{changedNote}");
        Console.WriteLine($"NOT COVERED (check by hand): {NotCovered}");
        return errors > 0 ? 1 : 0;
    }
}
