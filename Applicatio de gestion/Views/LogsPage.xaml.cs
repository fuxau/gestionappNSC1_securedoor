using Applicatio_de_gestion.Services;

namespace Applicatio_de_gestion.Views;

public partial class LogsPage : ContentPage
{
    public LogsPage()
    {
        InitializeComponent();
        LoadLogs();
    }

    private void LoadLogs()
    {
        LogFilePathLabel.Text = LogService.GetLogFilePath();
        LogsLabel.Text = LogService.GetLogs();
    }

    private void OnRefreshClicked(object sender, EventArgs e)
    {
        LoadLogs();
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        await Clipboard.SetTextAsync(LogService.GetLogs());
        await DisplayAlert("✅ Succès", "Logs copiés dans le presse-papiers!", "OK");
    }
}
