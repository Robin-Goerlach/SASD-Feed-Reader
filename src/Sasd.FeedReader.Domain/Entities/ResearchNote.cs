namespace Sasd.FeedReader.Domain.Entities;

/// <summary>
/// Represents a research note attached to an article.
/// Milestone 1 uses demo notes to make the planned Research/Science layer visible.
/// </summary>
public sealed class ResearchNote
{
    /// <summary>
    /// Creates a note.
    /// </summary>
    public ResearchNote(Guid id, Guid articleId, string text, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("A research note needs text.", nameof(text));
        }

        Id = id;
        ArticleId = articleId;
        Text = text.Trim();
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Gets the stable note identifier.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Gets the related article identifier.
    /// </summary>
    public Guid ArticleId { get; }

    /// <summary>
    /// Gets the note text.
    /// </summary>
    public string Text { get; }

    /// <summary>
    /// Gets the creation timestamp.
    /// </summary>
    public DateTimeOffset CreatedAt { get; }
}
