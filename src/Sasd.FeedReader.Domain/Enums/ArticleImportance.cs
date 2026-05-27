namespace Sasd.FeedReader.Domain.Enums;

/// <summary>
/// Describes how important an article currently is for the user.
/// The enum is intentionally small in Milestone 1 so the UI can stay simple.
/// </summary>
public enum ArticleImportance
{
    /// <summary>
    /// The article has no explicit importance assigned yet.
    /// </summary>
    Normal = 0,

    /// <summary>
    /// The article looks useful and should be reviewed again.
    /// </summary>
    Useful = 1,

    /// <summary>
    /// The article is especially important for research or project work.
    /// </summary>
    Important = 2
}
