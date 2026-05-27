using System.Windows;
using Sasd.FeedReader.App.ViewModels;
using Sasd.FeedReader.Application.Services;
using Sasd.FeedReader.Infrastructure.DemoData;
using Sasd.FeedReader.Infrastructure.Logging;

namespace Sasd.FeedReader.App;

/// <summary>
/// Main application window.
/// The code-behind only wires the Milestone 1 shell together.
/// UI logic should move into view models and services as the product grows.
/// </summary>
public partial class MainWindow : Window
{
    private readonly SimpleFileLogger _logger;

    /// <summary>
    /// Creates the main window and loads the first dashboard snapshot.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        var logPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SASD",
            "FeedReader",
            "logs",
            "app.log");

        _logger = new SimpleFileLogger(logPath);
        _logger.Info("SASD Feed Reader Milestone 1 started.");

        var provider = new DemoDashboardDataProvider();
        var dashboardService = new DashboardService(provider);
        var snapshot = dashboardService.BuildInitialSnapshot();

        DataContext = MainWindowViewModel.FromSnapshot(snapshot);

        Closing += (_, _) => _logger.Info("SASD Feed Reader Milestone 1 closed.");
    }
}
