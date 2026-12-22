using Fili.ReadyTemplate.ContentChecks;

namespace Fili.ReadyTemplate.UnitTests.Content;

/// <summary>
/// The weekly external-link check's verdicts: an Internet Archive outage is reported as blocked, not
/// dead, so it no longer fails the run, while a link that is really gone still does.
/// </summary>
public sealed class LinkVerdictsTests
{
    private const string Capture = "https://web.archive.org/web/2006/http://readyset.tigris.org/words-of-wisdom/plan.html";
    private const string Elsewhere = "https://example.org/page.html";

    [Theory]
    [InlineData(500)]
    [InlineData(502)]
    [InlineData(503)]
    public void An_archive_server_error_is_blocked(int code) =>
        Assert.Equal(LinkVerdicts.Blocked, LinkVerdicts.ForStatus(Capture, code).Verdict);

    [Fact]
    public void An_archive_timeout_is_blocked() =>
        Assert.Equal(LinkVerdicts.Blocked, LinkVerdicts.ForFailure(Capture, "timeout").Verdict);

    [Fact]
    public void An_archive_404_is_still_dead() =>
        Assert.Equal(LinkVerdicts.Dead, LinkVerdicts.ForStatus(Capture, 404).Verdict);

    [Theory]
    [InlineData(404)]
    [InlineData(410)]
    [InlineData(503)]
    public void Another_site_failing_is_dead(int code) =>
        Assert.Equal(LinkVerdicts.Dead, LinkVerdicts.ForStatus(Elsewhere, code).Verdict);

    [Fact]
    public void Another_site_timing_out_is_dead() =>
        Assert.Equal(LinkVerdicts.Dead, LinkVerdicts.ForFailure(Elsewhere, "timeout").Verdict);

    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    [InlineData(429)]
    public void A_refusal_is_blocked_anywhere(int code) =>
        Assert.Equal(LinkVerdicts.Blocked, LinkVerdicts.ForStatus(Elsewhere, code).Verdict);

    [Theory]
    [InlineData("https://web.archive.org/web/2006/http://x.org/", true)]
    [InlineData("https://archive.org/details/x", true)]
    [InlineData("https://notarchive.org/", false)]
    [InlineData("https://archive.org.example.com/", false)]
    public void Only_the_archive_hosts_count(string url, bool expected) =>
        Assert.Equal(expected, LinkVerdicts.IsArchive(url));
}
