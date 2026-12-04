using System.Collections.ObjectModel;
using DotAndGame.Services;

namespace DotAndGame;

public partial class MainPage : ContentPage
{
    private readonly TcpChatClient _client = new();

    private string _userName = string.Empty;

    public ObservableCollection<string> Messages { get; }
        = new();

    public MainPage()
    {
        InitializeComponent();

        MessagesCollectionView.ItemsSource = Messages;

        _client.MessageReceived += OnMessageReceived;

        _client.ConnectionLost += OnConnectionLost;
    }

    private async void ConnectButton_Clicked(
        object sender,
        EventArgs e)
    {
        string userName =
            UserNameEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userName))
        {
            await DisplayAlertAsync("Ошибка", "Введите имя пользователя","ОК");

            return;
        }

        try
        {
            await _client.ConnectAsync(
                "127.0.0.1",
                8888,
                userName);

            _userName = userName;

            UserNameLabel.Text = $"Пользователь: {userName}";

            LoginLayout.IsVisible = false;
            ChatLayout.IsVisible = true;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка подключения", ex.Message, "ОК");
        }
    }

    private async void SendButton_Clicked(
        object sender,
        EventArgs e)
    {
        string message = MessageEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        try
        {
            await _client.SendMessageAsync(message);

            Messages.Add($"{_userName}: {message}");

            MessageEntry.Text = string.Empty;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка отправки", ex.Message,"ОК");
        }
    }
    private void OnMessageReceived(string message)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Messages.Add(message);
        });
    }

    private void OnConnectionLost(string reason)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            ChatLayout.IsVisible = false;
            LoginLayout.IsVisible = true;
            Messages.Clear();
            DisplayAlertAsync("Связь потеряна", reason, "ОК");
        });
    }

    private void UserNameEntry_Completed(object sender, EventArgs e)
    {
        ConnectButton_Clicked(sender, e);
    }

    private void MessageEntry_Completed(object sender, EventArgs e)
    {
        SendButton_Clicked(sender, e);
    }
}