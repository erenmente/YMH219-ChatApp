using ChatApp.Common;

namespace ChatApp.Server.Services;

/// <summary>
/// Sunucuya bağlı tek bir istemcinin bilgileri ve iletişim kanalı.
/// </summary>
public class ConnectedClient
{
    public MessageChannel Channel { get; }
    public string Username { get; set; } = "";
    public string EndPoint { get; }
    public DateTime ConnectedAt { get; } = DateTime.Now;

    public ConnectedClient(MessageChannel channel)
    {
        Channel = channel;
        EndPoint = channel.RemoteEndPoint;
    }

    public Task SendAsync(ChatMessage message) => Channel.SendAsync(message);
}
