using Sasd.FeedReader.Domain.Entities;
using Sasd.FeedReader.Domain.Enums;

namespace Sasd.FeedReader.Domain.Tests;

/// <summary>
/// Tests for the FeedArticle domain entity.
/// </summary>
public sealed class FeedArticleTests
{
    [Fact]
    public void Constructor_ShouldStoreArticleState()
    {
        var article = new FeedArticle(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Title",
            "Summary",
            "Source",
            DateTimeOffset.Now,
            isRead: false,
            isArchived: true,
            ArticleImportance.Important);

        Assert.False(article.IsRead);
        Assert.True(article.IsArchived);
        Assert.Equal(ArticleImportance.Important, article.Importance);
    }
}
