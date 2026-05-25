using ChatApi.Data;
using ChatApi.Models;
using Microsoft.AspNetCore.SignalR;

namespace ChatApi.Hubs;

public class ChatHub(AppDbContext db) : Hub
{
    private static readonly Dictionary<string, string> ConnectedUsers = new();

    public async Task JoinRoom(string roomId, string userName)
    {
        ConnectedUsers[Context.ConnectionId] = userName;
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        var history = db.Messages
            .Where(m => m.RoomId == roomId)
            .OrderByDescending(m => m.SentAt)
            .Take(50).OrderBy(m => m.SentAt).ToList();
        await Clients.Caller.SendAsync("MessageHistory", history);
        await Clients.Group(roomId).SendAsync("UserJoined", new { userName, roomId, timestamp = DateTime.UtcNow });
    }

    public async Task LeaveRoom(string roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        if (ConnectedUsers.TryGetValue(Context.ConnectionId, out var name))
            await Clients.Group(roomId).SendAsync("UserLeft", new { userName = name, roomId });
    }

    public async Task SendMessage(string roomId, string content)
    {
        var sender = ConnectedUsers.GetValueOrDefault(Context.ConnectionId, "Anonymous");
        var msg = new Message { RoomId = roomId, SenderName = sender, Content = content };
        db.Messages.Add(msg);
        await db.SaveChangesAsync();
        await Clients.Group(roomId).SendAsync("ReceiveMessage", msg);
    }

    public async Task TypingIndicator(string roomId, bool isTyping)
    {
        var sender = ConnectedUsers.GetValueOrDefault(Context.ConnectionId, "Anonymous");
        await Clients.OthersInGroup(roomId).SendAsync("UserTyping", new { sender, isTyping });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        ConnectedUsers.Remove(Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
