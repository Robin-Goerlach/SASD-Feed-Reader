using Sasd.FeedReader.Domain.Entities;

namespace Sasd.FeedReader.Domain.Tests;

/// <summary>
/// Tests for the FeedSource domain entity.
/// </summary>
public sealed class FeedSourceTests
{
    [Fact]
    public void Constructor_ShouldNormalizeCategory_WhenCategoryIsEmpty()
    {
        var source = new FeedSource(Guid.NewGuid(), "Linux", "https://example.invalid/feed.xml", "");

        Assert.Equal("General", source.Category);
    }

    [Fact]
    public void Constructor_ShouldRejectMissingTitle()
    {
        Assert.Throws<ArgumentException>(() =>
            new FeedSource(Guid.NewGuid(), "", "https://example.invalid/feed.xml", "Tech"));
    }
}
