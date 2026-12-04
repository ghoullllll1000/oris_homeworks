using DotAndGame.Services;
using DotAndGame.Shared;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace DotAndGame;

public partial class MainPage : ContentPage
{
    private readonly TcpGameClient _client = new();

    private string _userName = string.Empty;

    public ObservableCollection<Player> Players { get; }
    = new();
    private readonly GameFieldDrawable _gameField = new();
    public MainPage()
    {
        InitializeComponent();
        GameGraphicsView.Drawable = _gameField;
        PlayersCollectionView.ItemsSource = Players;

        _client.PlayersUpdated += OnPlayersUpdated;
        _client.ConnectionLost += OnConnectionLost;
        _client.GameMessageReceived += OnGameMessageReceived;
    }

    private async void ConnectButton_Clicked(
        object sender,
        EventArgs e)
    {
        string userName = UserNameEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userName))
        {
            await DisplayAlertAsync("Ошибка", "Введите имя пользователя", "ОК");

            return;
        }

        try
        {
            await _client.ConnectAsync("127.0.0.1", 8888, userName);

            _userName = userName;

            LoginLayout.IsVisible = false;
            GameLayout.IsVisible = true;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка подключения", ex.Message, "ОК");
        }
    }

    private void OnConnectionLost(string reason)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            GameLayout.IsVisible = false;
            LoginLayout.IsVisible = true;
            Players.Clear();
            DisplayAlertAsync("Связь потеряна", reason, "ОК");
        });
    }

    private void OnPlayersUpdated(List<Player> players)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Players.Clear();
            foreach (Player player in players)
            {
                Players.Add(player);
            }
        });
    }

    private void UserNameEntry_Completed(object sender, EventArgs e)
    {
        ConnectButton_Clicked(sender, e);
    }
    private async void GameGraphicsView_StartInteraction(object sender, TouchEventArgs e)
    {
        if (e.Touches.Length == 0)
        {
            return;
        }

        PointF touch = e.Touches[0];
        if (GameGraphicsView.Width <= 0 || GameGraphicsView.Height <= 0)
        {
            return;
        }

        float x = (float)(touch.X / GameGraphicsView.Width);
        float y = (float)(touch.Y / GameGraphicsView.Height);

        if (x < 0 || x > 1 || y < 0 || y > 1)
        {
            return;
        }

        try
        {
            await _client.SendPointAsync(x, y);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка отправки точки", ex.Message, "ОК");
        }
    }

    private async void OnGameMessageReceived(GameMessage message)
    {
        if (message.Type == "PointAdded")
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _gameField.Points.Add(new GamePoint
                {
                    X = message.X,
                    Y = message.Y,
                    PlayerId = message.PlayerId!,
                    Color = string.IsNullOrWhiteSpace(message.Color) ? "#000000" : message.Color
                });

                GameGraphicsView.Invalidate();
            });
        }
        else if (message.Type == "GameState")
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Players.Clear();
                foreach (Player player in message.Players ?? new List<Player>())
                {
                    Players.Add(player);
                }

                _gameField.Points.Clear();
                foreach (GamePoint point in message.Points ?? new List<GamePoint>())
                {
                    _gameField.Points.Add(point);
                }

                GameGraphicsView.Invalidate();
            });
        }
    }
}