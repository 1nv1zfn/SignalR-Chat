using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Logging.AddFilter("Microsoft.AspNetCore.SignalR", LogLevel.Debug);
builder.Logging.AddFilter("Microsoft.AspNetCore.Http.Connections", LogLevel.Debug);

var app = builder.Build();
app.MapHub<ChatHub>("/chat");
app.Run("http://localhost:5000");

public class ChatHub : Hub
{
    public override Task OnConnectedAsync() =>
        Clients.All.SendAsync("ReceiveSystem", $"{Context.ConnectionId} подключился");

    public override Task OnDisconnectedAsync(Exception? error) =>
        Clients.All.SendAsync("ReceiveSystem", $"{Context.ConnectionId} отключился");

    public Task Send(string user, string message) =>
        Clients.All.SendAsync("Receive", user, message);

    public async Task JoinRoom(string room)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, room);
        await Clients.Group(room).SendAsync("ReceiveSystem", $"{Context.ConnectionId} вошёл в {room}");
    }

    public Task SendToRoom(string room, string user, string message) =>
        Clients.Group(room).SendAsync("Receive", user, message);
}
