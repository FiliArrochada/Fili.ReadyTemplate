// Decides what an external link's answer means: one source for the unit tests in this folder and
// for build/check-external-links.cs, which compiles this file with `#:include`. Moving or renaming it
// breaks that script's build, which is the intended alarm.

namespace Fili.ReadyTemplate.ContentChecks;

internal static class LinkVerdicts
{
    public const string Ok = "OK";
    public const string Blocked = "BLOCKED";
    public const string Dead = "DEAD";

    /// <summary>
    /// The verdict for an HTTP status. 401, 403 and 429 are blocked (many sites refuse automated
    /// clients). A server error from the Internet Archive is blocked too: the archive goes offline
    /// for hours at a time, and its outage says nothing about the capture a template links to.
    /// Anything else from 400 up is dead, the archive's own 404 included.
    /// </summary>
    public static (string Verdict, string Detail) ForStatus(string url, int code) => code switch
    {
        < 400 => (Ok, code.ToString()),
        401 or 403 or 429 => (Blocked, code.ToString()),
        >= 500 when IsArchive(url) => (Blocked, $"{code}, Internet Archive outage"),
        _ => (Dead, code.ToString()),
    };

    /// <summary>
    /// The verdict when no answer came (a timeout or a network failure): dead, except on the
    /// Internet Archive, where it is the same outage as a server error.
    /// </summary>
    public static (string Verdict, string Detail) ForFailure(string url, string detail) =>
        IsArchive(url) ? (Blocked, $"{detail}, Internet Archive outage") : (Dead, detail);

    /// <summary>Whether the link is served by the Internet Archive (web.archive.org and archive.org).</summary>
    public static bool IsArchive(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && (uri.Host.Equals("archive.org", StringComparison.OrdinalIgnoreCase)
            || uri.Host.EndsWith(".archive.org", StringComparison.OrdinalIgnoreCase));
}
