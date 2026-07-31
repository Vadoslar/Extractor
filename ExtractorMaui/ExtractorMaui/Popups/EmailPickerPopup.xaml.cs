using CommunityToolkit.Maui.Views;
using ExtractorMaui.Models;
using ExtractorMaui.Models.List;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace ExtractorMaui.Popups;

public partial class EmailPickerPopup : Popup
{
    private readonly string _filePath = Path.Combine(
          AppDomain.CurrentDomain.BaseDirectory, "Resources", "Json", "sendFiles.json");
    private readonly SendFile _sendFile;
    private readonly ObservableCollection<string> _emailsSource;

    public EmailPickerPopup(SendFile sendFile)
	{
		InitializeComponent();
        _sendFile = sendFile;
 
        _emailsSource = new ObservableCollection<string>(_sendFile.Emails);
        EmailCollectionView.ItemsSource = _emailsSource;
        RefreshCounter();
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(email))
        {
            ErrorLabel.Text = "Ingresa un correo electrónico"; return;
        }
        if (!IsValidEmail(email))
        {
            ErrorLabel.Text = "Formato de correo no válido"; return;
        }
        if (_emailsSource.Contains(email))
        {
            ErrorLabel.Text = "Este correo ya fue agregado"; return;
        }

        _emailsSource.Add(email);
        EmailEntry.Text = string.Empty;
        ErrorLabel.Text = string.Empty;
        RefreshCounter();
    }

    private void OnRemoveClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is string email)
        {
            _emailsSource.Remove(email);
            RefreshCounter();
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        _sendFile.Emails = _emailsSource.ToList();

        string json = await File.ReadAllTextAsync(_filePath);
        var sendFiles = JsonSerializer.Deserialize<SendFiles>(json);

        int index = sendFiles.sendFiles.FindIndex(f => f.SendFileName == _sendFile.SendFileName);
        if (index >= 0)
            sendFiles.sendFiles[index] = _sendFile;


        string updatedJson = JsonSerializer.Serialize(sendFiles, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, updatedJson);

        await Navigation.PopModalAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    private void RefreshCounter()
    {
        int count = _emailsSource.Count;
        CounterLabel.Text = count == 0
            ? "Sin correos agregados"
            : $"{count} destinatario{(count > 1 ? "s" : "")}";
    }

    private static bool IsValidEmail(string email)
    {
        try { var _ = new System.Net.Mail.MailAddress(email); return true; }
        catch { return false; }
    }

}