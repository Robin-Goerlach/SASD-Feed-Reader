namespace Sasd.FeedReader.Domain.Entities;

/// <summary>
/// Represents a subscribed feed source such as a blog, project feed,
/// research feed, security advisory feed or documentation feed.
/// </summary>
public sealed class FeedSource
{
    /// <summary>
    /// Creates a new feed source instance.
    /// </summary>
    /// <param name="id">Stable identifier of the feed source.</param>
    /// <param name="title">Human-readable feed title.</param>
    /// <param name="url">Feed URL. In Milestone 1 this can be demo data.</param>
    /// <param name="category">Optional category used for navigation.</param>
    public FeedSource(Guid id, string title, string url, string category)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("A feed source needs a title.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("A feed source needs a URL.", nameof(url));
        }

        Id = id;
        Title = title.Trim();
        Url = url.Trim();
        Category = string.IsNullOrWhiteSpace(category) ? "General" : category.Trim();
    }

    /// <summary>
    /// Gets the stable identifier of the feed source.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Gets the title shown in the navigation.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Gets the technical feed URL.
    /// </summary>
    public string Url { get; }

    /// <summary>
    /// Gets the category used to group feeds in the UI.
    /// </summary>
    public string Category { get; }
}
