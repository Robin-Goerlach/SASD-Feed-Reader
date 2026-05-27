using Sasd.FeedReader.Domain.Entities;

namespace Sasd.FeedReader.Application.Models;

/// <summary>
/// Immutable data package used by the WPF shell.
/// The UI can bind to this snapshot without knowing where the data came from.
/// </summary>
public sealed class DashboardSnapshot
{
    /// <summary>
    /// Creates a snapshot.
    /// </summary>
    public DashboardSnapshot(
        IReadOnlyList<FeedSource> feedSources,
        IReadOnlyList<FeedArticle> articles,
        IReadOnlyList<ResearchNote> selectedArticleNotes)
    {
        FeedSources = feedSources;
        Articles = articles;
        SelectedArticleNotes = selectedArticleNotes;
    }

    /// <summary>
    /// Gets the available feed sources.
    /// </summary>
    public IReadOnlyList<FeedSource> FeedSources { get; }

    /// <summary>
    /// Gets the articles displayed in the list.
    /// </summary>
    public IReadOnlyList<FeedArticle> Articles { get; }

    /// <summary>
    /// Gets demo notes for the selected article.
    /// </summary>
    public IReadOnlyList<ResearchNote> SelectedArticleNotes { get; }
}
