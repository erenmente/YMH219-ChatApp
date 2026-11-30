using System.Net;
using System.Net.Sockets;
using ChatApp.Common;

namespace ChatApp.Server.Services;

/// <summary>
/// TcpListener ile istemcileri kabul eden ve mesajları dağıtan sohbet sunucusu.
///
/// Not: Start() formdaki buton olayından (UI iş parçacığı) çağrıldığı için, await sonrası kodlar
/// WinForms'un SynchronizationContext'i sayesinde yine UI iş parçacığında devam eder.
/// Bu yüzden olaylar (event) formun kontrollerini güvenle güncelleyebilir.
/// </summary>
public class ChatServer
{
    private const int MaxUsernameLength = 20;

    private readonly List<ConnectedClient> _clients = new();
    private TcpListener? _listener;

    public bool IsRunning { get; private set; }
    public int Port { get; private set; }
    public IReadOnlyList<ConnectedClient> Clients => _clients;

    /// <summary>Sunucu kayıt (log) satırı oluştuğunda tetiklenir.</summary>
    public event EventHandler<string>? LogMessage;

    /// <summary>Bir istemci kullanıcı adıyla başarıyla katıldığında tetiklenir.</summary>
    public event EventHandler<ConnectedClient>? ClientJoined;

    /// <summary>Katılmış bir istemci ayrıldığında veya bağlantısı koptuğunda tetiklenir.</summary>
    public event EventHandler<ConnectedClient>? ClientLeft;

    /// <summary>
    /// Sunucuyu belirtilen portta başlatır. Port kullanımdaysa SocketException fırlatır.
    /// </summary>
    public void Start(int port)
    {
        if (IsRunning)
        {
            return;
        }

        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();

        Port = port;
        IsRunning = true;
        Log($"Sunucu {port} portunda dinlemeye başladı.");

        // Bağlantı kabul döngüsü arka planda çalışır; Start() beklemeden geri döner.
        _ = AcceptClientsAsync();
    }

    /// <summary>Tüm istemcileri bilgilendirip bağlantılarını kapatır ve dinlemeyi durdurur.</summary>
    public async Task StopAsync()
    {
        if (!IsRunning)
        {
            return;
        }

        IsRunning = false;
        _listener?.Stop();

        await BroadcastAsync(ChatMessage.CreateSystem("Sunucu kapatıldı."));

        foreach (ConnectedClient client in _clients.ToList())
        {
            client.Channel.Close();
        }
        _clients.Clear();

        Log("Sunucu durduruldu.");
    }

    /// <summary>Sunucu yöneticisinin tüm kullanıcılara duyuru göndermesi.</summary>
    public async Task SendAnnouncementAsync(string text)
    {
        ChatMessage announcement = ChatMessage.CreateSystem($"Duyuru: {text}");
        Log(announcement.ToDisplayString());
        await BroadcastAsync(announcement);
    }

    /// <summary>Bu bilgisayarın yerel ağdaki IPv4 adresleri (istemcilerin bağlanacağı adres).</summary>
    public static List<string> GetLocalIPv4Addresses()
    {
        try
        {
            return Dns.GetHostEntry(Dns.GetHostName()).AddressList
                .Where(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                .Select(ip => ip.ToString())
                .ToList();
        }
        catch (SocketException)
        {
            return new List<string>();
        }
    }

    private async Task AcceptClientsAsync()
    {
        while (IsRunning && _listener != null)
        {
            try
            {
                TcpClient tcpClient = await _listener.AcceptTcpClientAsync();
                var client = new ConnectedClient(new MessageChannel(tcpClient));
                Log($"Yeni bağlantı: {client.EndPoint}");

                // Her istemci kendi döngüsünde dinlenir; kabul döngüsü bir sonraki istemciyi bekler.
                _ = HandleClientAsync(client);
            }
            catch (Exception ex) when (ex is SocketException or ObjectDisposedException)
            {
                // _listener.Stop() çağrıldığında AcceptTcpClientAsync bu hatayla sonlanır.
                break;
            }
        }
    }

    /// <summary>Tek bir istemcinin katılma işlemini ve mesaj döngüsünü yönetir.</summary>
    private async Task HandleClientAsync(ConnectedClient client)
    {
        try
        {
            // 1) İlk mesaj kullanıcı adını içeren Join mesajı olmalı
            ChatMessage? joinMessage = await client.Channel.ReceiveAsync();
            if (joinMessage == null || joinMessage.Type != MessageType.Join)
            {
                return;
            }

            string? error = ValidateUsername(joinMessage.Sender);
            if (error != null)
            {
                await client.SendAsync(ChatMessage.CreateError(error));
                Log($"{client.EndPoint} reddedildi: {error}");
                return;
            }

            client.Username = joinMessage.Sender.Trim();
            _clients.Add(client);
            ClientJoined?.Invoke(this, client);
            Log($"{client.Username} ({client.EndPoint}) sohbete katıldı.");

            await client.SendAsync(ChatMessage.CreateSystem(
                $"Hoş geldin {client.Username}! Şu an sohbette {_clients.Count} kişi var."));
            await BroadcastAsync(ChatMessage.CreateSystem($"{client.Username} sohbete katıldı."), except: client);
            await BroadcastUserListAsync();

            // 2) Mesaj döngüsü: istemci ayrılana veya bağlantı kopana kadar
            while (IsRunning)
            {
                ChatMessage? message = await client.Channel.ReceiveAsync();
                if (message == null || message.Type == MessageType.Leave)
                {
                    break;
                }

                await ProcessMessageAsync(client, message);
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            // Bağlantı aniden koptu (ör. istemci penceresi kapatıldı). Aşağıda temizlenir.
        }
        finally
        {
            await RemoveClientAsync(client);
        }
    }

    private async Task ProcessMessageAsync(ConnectedClient sender, ChatMessage message)
    {
        if (string.IsNullOrWhiteSpace(message.Text))
        {
            return;
        }

        switch (message.Type)
        {
            case MessageType.Chat:
                // Gönderen adı ve zaman sunucu tarafından belirlenir (istemci başkası gibi davranamaz).
                ChatMessage chat = ChatMessage.CreateChat(sender.Username, message.Text);
                Log(chat.ToDisplayString());
                await BroadcastAsync(chat);
                break;

            case MessageType.Private:
                ConnectedClient? target = FindClient(message.Recipient);
                if (target == null)
                {
                    await sender.SendAsync(ChatMessage.CreateError($"'{message.Recipient}' adlı kullanıcı bulunamadı."));
                    break;
                }

                ChatMessage privateMessage = ChatMessage.CreatePrivate(sender.Username, target.Username, message.Text);
                // Gizlilik: özel mesajın içeriği sunucu kaydına yazılmaz.
                Log($"{sender.Username} → {target.Username} özel mesaj gönderdi.");
                await target.SendAsync(privateMessage);
                if (target != sender)
                {
                    await sender.SendAsync(privateMessage);
                }
                break;
        }
    }

    private async Task RemoveClientAsync(ConnectedClient client)
    {
        client.Channel.Close();

        // Listede yoksa (reddedildi veya sunucu kapatıldı) yapılacak başka bir şey yok.
        if (!_clients.Remove(client))
        {
            return;
        }

        ClientLeft?.Invoke(this, client);
        Log($"{client.Username} ({client.EndPoint}) ayrıldı.");

        await BroadcastAsync(ChatMessage.CreateSystem($"{client.Username} sohbetten ayrıldı."));
        await BroadcastUserListAsync();
    }

    /// <summary>Mesajı (isteğe bağlı olarak biri hariç) tüm bağlı istemcilere gönderir.</summary>
    private async Task BroadcastAsync(ChatMessage message, ConnectedClient? except = null)
    {
        // Gönderim sırasında liste değişebileceği için kopyası üzerinde dönülür.
        foreach (ConnectedClient client in _clients.ToList())
        {
            if (client == except)
            {
                continue;
            }

            try
            {
                await client.SendAsync(message);
            }
            catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException or InvalidOperationException)
            {
                // Bu istemcinin bağlantısı kopmuş; kendi döngüsü onu listeden çıkaracak.
            }
        }
    }

    private Task BroadcastUserListAsync()
    {
        return BroadcastAsync(ChatMessage.CreateUserList(_clients.Select(c => c.Username)));
    }

    private ConnectedClient? FindClient(string? username)
    {
        return _clients.FirstOrDefault(c =>
            string.Equals(c.Username, username, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Kullanıcı adı geçerliyse null, değilse hata açıklaması döner.</summary>
    private string? ValidateUsername(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return "Kullanıcı adı boş olamaz.";
        }

        if (username.Trim().Length > MaxUsernameLength)
        {
            return $"Kullanıcı adı en fazla {MaxUsernameLength} karakter olabilir.";
        }

        if (FindClient(username.Trim()) != null)
        {
            return $"'{username.Trim()}' kullanıcı adı zaten kullanılıyor.";
        }

        return null;
    }

    private void Log(string text)
    {
        LogMessage?.Invoke(this, text);
    }
}
