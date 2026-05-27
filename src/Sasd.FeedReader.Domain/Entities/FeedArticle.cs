using Sasd.FeedReader.Domain.Enums;

namespace Sasd.FeedReader.Domain.Entities;

/// <summary>
/// Represents a feed article shown in the application shell.
/// In later milestones this type can be backed by SQLite and real RSS/Atom imports.
/// </summary>
public sealed class FeedArticle
{
    /// <summary>
    /// Creates a new article.
    /// </summary>
    public FeedArticle(
        Guid id,
        Guid feedSourceId,
        string title,
        string summary,
        string sourceName,
        DateTimeOffset publishedAt,
        bool isRead,
        bool isArchived,
        ArticleImportance importance)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("An article needs a title.", nameof(title));
        }

        Id = id;
        FeedSourceId = feedSourceId;
        Title = title.Trim();
        Summary = summary?.Trim() ?? string.Empty;
        SourceName = string.IsNullOrWhiteSpace(sourceName) ? "Unknown source" : sourceName.Trim();
        PublishedAt = publishedAt;
        IsRead = isRead;
        IsArchived = isArchived;
        Importance = importance;
    }

    /// <summary>
    /// Gets the stable article identifier.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Gets the identifier of the feed source this article belongs to.
    /// </summary>
    public Guid FeedSourceId { get; }

    /// <summary>
    /// Gets the article title.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Gets a short article summary.
    /// </summary>
    public string Summary { get; }

    /// <summary>
    /// Gets the display name of the source.
    /// </summary>
    public string SourceName { get; }

    /// <summary>
    /// Gets the published timestamp.
    /// </summary>
    public DateTimeOffset PublishedAt { get; }

    /// <summary>
    /// Gets a value indicating whether the article has already been read.
    /// </summary>
    public bool IsRead { get; }

    /// <summary>
    /// Gets a value indicating whether the article is part of the long-term archive.
    /// </summary>
    public bool IsArchived { get; }

    /// <summary>
    /// Gets the user-facing importance classification.
    /// </summary>
    public ArticleImportance Importance { get; }
}
