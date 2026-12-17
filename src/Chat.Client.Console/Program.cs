using Microsoft.AspNetCore.SignalR.Client;

await using var chat = new HubConnectionBuilder()
    .WithUrl("http://localhost:5000/chat")
    .Build();

chat.On<string, string>("Receive", (name, text) => Console.WriteLine($"{name}: {text}"));
chat.On<string>("ReceiveSystem", text => Console.WriteLine($"Система: {text}"));
await chat.StartAsync();

Console.Write("Имя: ");
var name = Console.ReadLine();
Console.WriteLine("Введите сообщение, /join комната, /room комната текст или exit");

while (Console.ReadLine() is string line && line != "exit")
{
    var parts = line.Split(' ', 3);
    if (parts[0] == "/join" && parts.Length == 2)
        await chat.InvokeAsync("JoinRoom", parts[1]);
    else if (parts[0] == "/room" && parts.Length == 3)
        await chat.InvokeAsync("SendToRoom", parts[1], name, parts[2]);
    else if (!string.IsNullOrWhiteSpace(line))
        await chat.InvokeAsync("Send", name, line);
}
