using Sasd.FeedReader.Domain.Entities;

namespace Sasd.FeedReader.Application.Abstractions;

/// <summary>
/// Provides data for the first dashboard shell.
/// In Milestone 1 the implementation returns demo data. Later it can read from SQLite.
/// </summary>
public interface IDashboardDataProvider
{
    /// <summary>
    /// Loads feed sources for the navigation sidebar.
    /// </summary>
    IReadOnlyList<FeedSource> LoadFeedSources();

    /// <summary>
    /// Loads articles for the central article list.
    /// </summary>
    IReadOnlyList<FeedArticle> LoadArticles();

    /// <summary>
    /// Loads research notes for the currently selected article.
    /// </summary>
    IReadOnlyList<ResearchNote> LoadResearchNotes(Guid articleId);
}
