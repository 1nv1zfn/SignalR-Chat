using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Microsoft.AspNetCore.SignalR.Client;

namespace Chat;

public partial class MainWindow : Window
{
    readonly HubConnection chat = new HubConnectionBuilder()
        .WithUrl("http://localhost:5000/chat")
        .Build();

    public MainWindow()
    {
        InitializeComponent();
        Closed += async (_, _) => await chat.DisposeAsync();
    }

    void Add(string text) => Dispatcher.UIThread.Post(() => Messages.Items.Add(text));

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        chat.On<string, string>("Receive", (name, text) => Add($"{name}: {text}"));
        chat.On<string>("ReceiveSystem", text => Add($"Система: {text}"));
        chat.Closed += error =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                Status.Text = "Отключено";
                Send.IsEnabled = false;
            });
            return Task.CompletedTask;
        };

        try
        {
            await chat.StartAsync();
            Status.Text = "Подключено";
            Send.IsEnabled = true;
        }
        catch (HttpRequestException)
        {
            Status.Text = "Сервер недоступен";
        }
    }

    async void SendClick(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Input.Text)) return;
        await chat.InvokeAsync("Send", Environment.UserName, Input.Text);
        Input.Text = "";
    }
}
