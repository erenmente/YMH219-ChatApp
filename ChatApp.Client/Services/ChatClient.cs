using System.Net.Sockets;
using ChatApp.Common;

namespace ChatApp.Client.Services;

/// <summary>
/// Sunucuya TcpClient ile bağlanan, mesaj gönderen ve gelen mesajları olaylarla bildiren istemci.
/// </summary>
public class ChatClient
{
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(5);

    private MessageChannel? _channel;

    public string Username { get; private set; } = "";
    public bool IsConnected => _channel != null;

    /// <summary>Sunucudan sohbet, özel, sistem veya hata mesajı geldiğinde tetiklenir.</summary>
    public event EventHandler<ChatMessage>? MessageReceived;

    /// <summary>Sunucu güncel kullanıcı listesini gönderdiğinde tetiklenir.</summary>
    public event EventHandler<List<string>>? UserListReceived;

    /// <summary>Bağlantı kesildiğinde (kullanıcı veya sunucu tarafından) nedeniyle birlikte tetiklenir.</summary>
    public event EventHandler<string>? Disconnected;

    /// <summary>
    /// Sunucuya bağlanır ve kullanıcı adıyla katılma isteği gönderir.
    /// Bağlantı kurulamazsa SocketException, zaman aşımında OperationCanceledException fırlatır.
    /// </summary>
    public async Task ConnectAsync(string host, int port, string username)
    {
        if (IsConnected)
        {
            throw new InvalidOperationException("Zaten bir sunucuya bağlısınız.");
        }

        var tcpClient = new TcpClient();
        try
        {
            using var timeout = new CancellationTokenSource(ConnectTimeout);
            await tcpClient.ConnectAsync(host, port, timeout.Token);
        }
        catch
        {
            tcpClient.Dispose();
            throw;
        }

        Username = username;
        _channel = new MessageChannel(tcpClient);
        await _channel.SendAsync(ChatMessage.CreateJoin(username));

        // Gelen mesajları dinleme döngüsü arka planda çalışır.
        _ = ListenAsync(_channel);
    }

    /// <summary>
    /// Mesaj gönderir. recipient null ise herkese, değilse yalnızca o kullanıcıya (özel mesaj) gider.
    /// </summary>
    public async Task SendAsync(string text, string? recipient = null)
    {
        if (_channel == null)
        {
            throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");
        }

        ChatMessage message = recipient == null
            ? ChatMessage.CreateChat(Username, text)
            : ChatMessage.CreatePrivate(Username, recipient, text);

        await _channel.SendAsync(message);
    }

    /// <summary>Sunucuya ayrılma mesajı gönderip bağlantıyı kapatır.</summary>
    public async Task DisconnectAsync()
    {
        MessageChannel? channel = _channel;
        if (channel == null)
        {
            return;
        }

        _channel = null;   // ListenAsync bunun kullanıcı isteğiyle kapandığını anlar

        try
        {
            await channel.SendAsync(ChatMessage.CreateLeave(Username));
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException)
        {
            // Bağlantı zaten kopmuş olabilir; yine de kapatmaya devam edilir.
        }

        channel.Close();
        Disconnected?.Invoke(this, "Bağlantı kesildi.");
    }

    private async Task ListenAsync(MessageChannel channel)
    {
        string reason = "Sunucu bağlantıyı kapattı.";

        try
        {
            while (true)
            {
                ChatMessage? message = await channel.ReceiveAsync();
                if (message == null)
                {
                    break;
                }

                if (message.Type == MessageType.UserList)
                {
                    UserListReceived?.Invoke(this, message.Users ?? new List<string>());
                }
                else
                {
                    MessageReceived?.Invoke(this, message);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            reason = "Sunucu ile bağlantı koptu.";
        }

        // Kullanıcı kendisi "Bağlantıyı Kes" dediyse (_channel zaten null) tekrar bildirim yapılmaz.
        if (_channel == channel)
        {
            _channel = null;
            channel.Close();
            Disconnected?.Invoke(this, reason);
        }
    }
}
