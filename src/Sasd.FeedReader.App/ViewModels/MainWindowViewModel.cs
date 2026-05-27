using System.Collections.ObjectModel;
using Sasd.FeedReader.Application.Models;
using Sasd.FeedReader.Domain.Entities;

namespace Sasd.FeedReader.App.ViewModels;

/// <summary>
/// View model for the main window.
/// It exposes observable collections so WPF can bind to them easily.
/// </summary>
public sealed class MainWindowViewModel
{
    private MainWindowViewModel()
    {
    }

    /// <summary>
    /// Gets the feed sources shown in the sidebar.
    /// </summary>
    public ObservableCollection<FeedSource> FeedSources { get; } = [];

    /// <summary>
    /// Gets the articles shown in the central list.
    /// </summary>
    public ObservableCollection<FeedArticle> Articles { get; } = [];

    /// <summary>
    /// Gets the notes shown in the right research panel.
    /// </summary>
    public ObservableCollection<ResearchNote> SelectedArticleNotes { get; } = [];

    /// <summary>
    /// Gets the status bar text.
    /// </summary>
    public string StatusText { get; private init; } = "Ready · Milestone 1 Technical Shell · Demo data loaded";

    /// <summary>
    /// Creates a view model from an application-layer snapshot.
    /// </summary>
    public static MainWindowViewModel FromSnapshot(DashboardSnapshot snapshot)
    {
        var viewModel = new MainWindowViewModel();

        foreach (var source in snapshot.FeedSources)
        {
            viewModel.FeedSources.Add(source);
        }

        foreach (var article in snapshot.Articles)
        {
            viewModel.Articles.Add(article);
        }

        foreach (var note in snapshot.SelectedArticleNotes)
        {
            viewModel.SelectedArticleNotes.Add(note);
        }

        return viewModel;
    }
}
