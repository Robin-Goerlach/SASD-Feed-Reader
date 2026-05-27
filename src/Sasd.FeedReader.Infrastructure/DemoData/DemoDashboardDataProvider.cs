using Sasd.FeedReader.Application.Abstractions;
using Sasd.FeedReader.Domain.Entities;
using Sasd.FeedReader.Domain.Enums;

namespace Sasd.FeedReader.Infrastructure.DemoData;

/// <summary>
/// Provides deterministic demo data for Milestone 1.
/// This allows the UI shell to look useful before real feed import exists.
/// </summary>
public sealed class DemoDashboardDataProvider : IDashboardDataProvider
{
    private static readonly Guid LinuxFeedId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid ResearchFeedId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    private static readonly Guid SecurityFeedId = Guid.Parse("10000000-0000-0000-0000-000000000003");

    private static readonly Guid FirstArticleId = Guid.Parse("20000000-0000-0000-0000-000000000001");

    /// <inheritdoc />
    public IReadOnlyList<FeedSource> LoadFeedSources()
    {
        return
        [
            new FeedSource(LinuxFeedId, "Linux & Open Source", "https://example.invalid/linux.xml", "Technology"),
            new FeedSource(ResearchFeedId, "Science & Research", "https://example.invalid/research.xml", "Science"),
            new FeedSource(SecurityFeedId, "Security Advisories", "https://example.invalid/security.xml", "Security")
        ];
    }

    /// <inheritdoc />
    public IReadOnlyList<FeedArticle> LoadArticles()
    {
        var now = DateTimeOffset.Now;

        return
        [
            new FeedArticle(
                FirstArticleId,
                SecurityFeedId,
                "OpenSSH hardening checklist updated",
                "A security-oriented update that should later be connected to an observation and customer-facing checklist.",
                "Security Advisories",
                now.AddHours(-2),
                isRead: false,
                isArchived: true,
                ArticleImportance.Important),

            new FeedArticle(
                Guid.Parse("20000000-0000-0000-0000-000000000002"),
                LinuxFeedId,
                "New Linux kernel release notes published",
                "Useful technical release information for long-term Linux administration monitoring.",
                "Linux & Open Source",
                now.AddHours(-5),
                isRead: false,
                isArchived: false,
                ArticleImportance.Useful),

            new FeedArticle(
                Guid.Parse("20000000-0000-0000-0000-000000000003"),
                ResearchFeedId,
                "Research trend: local-first knowledge tools",
                "This article supports the product direction of privacy-friendly research tooling.",
                "Science & Research",
                now.AddDays(-1),
                isRead: true,
                isArchived: true,
                ArticleImportance.Important)
        ];
    }

    /// <inheritdoc />
    public IReadOnlyList<ResearchNote> LoadResearchNotes(Guid articleId)
    {
        if (articleId != FirstArticleId)
        {
            return Array.Empty<ResearchNote>();
        }

        return
        [
            new ResearchNote(
                Guid.Parse("30000000-0000-0000-0000-000000000001"),
                articleId,
                "Science angle: treat this item as evidence for a long-running security observation, not as a disposable news item.",
                DateTimeOffset.Now.AddMinutes(-45)),

            new ResearchNote(
                Guid.Parse("30000000-0000-0000-0000-000000000002"),
                articleId,
                "Later: connect this to Source Trust and Evidence Marker features.",
                DateTimeOffset.Now.AddMinutes(-30))
        ];
    }
}
