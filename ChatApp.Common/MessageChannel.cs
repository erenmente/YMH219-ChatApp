using System.Net.Sockets;
using System.Text;

namespace ChatApp.Common;

/// <summary>
/// Bir TCP bağlantısı üzerinden ChatMessage gönderip almayı sağlar.
/// NetworkStream, StreamReader/StreamWriter ile sarılır ve her mesaj bir satır olarak yazılır.
/// Hem sunucu (her istemci için bir kanal) hem de istemci bu sınıfı kullanır.
/// </summary>
public class MessageChannel
{
    private readonly TcpClient _tcpClient;
    private readonly StreamReader _reader;
    private readonly StreamWriter _writer;

    // Aynı anda iki SendAsync çağrısı aynı akışa yazmaya çalışırsa StreamWriter hata verir.
    // SemaphoreSlim(1, 1) ile yazma işlemleri sıraya sokulur.
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    private bool _isClosed;

    public MessageChannel(TcpClient tcpClient)
    {
        _tcpClient = tcpClient;
        RemoteEndPoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "bilinmiyor";

        NetworkStream stream = tcpClient.GetStream();
        _reader = new StreamReader(stream, Encoding.UTF8);
        _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
    }

    /// <summary>Karşı tarafın IP:Port bilgisi.</summary>
    public string RemoteEndPoint { get; }

    /// <summary>Mesajı JSON satırı olarak gönderir.</summary>
    public async Task SendAsync(ChatMessage message)
    {
        await _writeLock.WaitAsync();
        try
        {
            await _writer.WriteLineAsync(message.ToJson());
        }
        finally
        {
            _writeLock.Release();
        }
    }

    /// <summary>
    /// Bir sonraki mesajı bekler ve döndürür. Karşı taraf bağlantıyı kapattıysa null döner.
    /// Bozuk (JSON olmayan) satırlar atlanır.
    /// </summary>
    public async Task<ChatMessage?> ReceiveAsync()
    {
        while (true)
        {
            string? line = await _reader.ReadLineAsync();
            if (line == null)
            {
                return null;
            }

            ChatMessage? message = ChatMessage.FromJson(line);
            if (message != null)
            {
                return message;
            }
        }
    }

    /// <summary>Bağlantıyı kapatır. Birden fazla kez çağrılması sorun oluşturmaz.</summary>
    public void Close()
    {
        if (_isClosed)
        {
            return;
        }

        _isClosed = true;
        try
        {
            _tcpClient.Close();
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            // Bağlantı zaten kopmuş olabilir; kapatırken oluşan hata önemsizdir.
        }
    }
}
