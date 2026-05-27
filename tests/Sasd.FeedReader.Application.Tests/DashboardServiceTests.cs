using Sasd.FeedReader.Application.Services;
using Sasd.FeedReader.Infrastructure.DemoData;

namespace Sasd.FeedReader.Application.Tests;

/// <summary>
/// Tests for the first application service.
/// </summary>
public sealed class DashboardServiceTests
{
    [Fact]
    public void BuildInitialSnapshot_ShouldReturnDemoData()
    {
        var service = new DashboardService(new DemoDashboardDataProvider());

        var snapshot = service.BuildInitialSnapshot();

        Assert.NotEmpty(snapshot.FeedSources);
        Assert.NotEmpty(snapshot.Articles);
        Assert.NotEmpty(snapshot.SelectedArticleNotes);
    }
}
