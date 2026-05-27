using Sasd.FeedReader.Application.Abstractions;
using Sasd.FeedReader.Application.Models;

namespace Sasd.FeedReader.Application.Services;

/// <summary>
/// Application service that prepares the first dashboard data package.
/// It acts as a small boundary between the UI and the data provider.
/// </summary>
public sealed class DashboardService
{
    private readonly IDashboardDataProvider _dashboardDataProvider;

    /// <summary>
    /// Creates the service.
    /// </summary>
    public DashboardService(IDashboardDataProvider dashboardDataProvider)
    {
        _dashboardDataProvider = dashboardDataProvider;
    }

    /// <summary>
    /// Builds the dashboard snapshot shown when the application starts.
    /// </summary>
    public DashboardSnapshot BuildInitialSnapshot()
    {
        var sources = _dashboardDataProvider.LoadFeedSources();
        var articles = _dashboardDataProvider.LoadArticles();

        // Milestone 1 selects the first article by convention.
        // Later the selected article will be controlled by UI state.
        var selectedArticle = articles.FirstOrDefault();
        var notes = selectedArticle is null
            ? Array.Empty<Domain.Entities.ResearchNote>()
            : _dashboardDataProvider.LoadResearchNotes(selectedArticle.Id);

        return new DashboardSnapshot(sources, articles, notes);
    }
}
