using System.Text.Json;

namespace ChatApp.Common;

/// <summary>
/// Ağ üzerinden gönderilen tek bir mesaj. Her mesaj JSON'a çevrilip tek satır olarak gönderilir;
/// böylece mesaj metninde "|" veya ":" gibi karakterler olsa da ayrıştırma bozulmaz.
/// </summary>
public class ChatMessage
{
    public MessageType Type { get; set; }
    public string Sender { get; set; } = "";
    public string? Recipient { get; set; }
    public string Text { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.Now;

    /// <summary>Yalnızca UserList mesajlarında dolu olur.</summary>
    public List<string>? Users { get; set; }

    #region Fabrika metotları (mesaj oluşturmayı kolaylaştırır)

    public static ChatMessage CreateJoin(string username) =>
        new() { Type = MessageType.Join, Sender = username };

    public static ChatMessage CreateLeave(string username) =>
        new() { Type = MessageType.Leave, Sender = username };

    public static ChatMessage CreateChat(string sender, string text) =>
        new() { Type = MessageType.Chat, Sender = sender, Text = text };

    public static ChatMessage CreatePrivate(string sender, string recipient, string text) =>
        new() { Type = MessageType.Private, Sender = sender, Recipient = recipient, Text = text };

    public static ChatMessage CreateSystem(string text) =>
        new() { Type = MessageType.System, Sender = "Sunucu", Text = text };

    public static ChatMessage CreateError(string text) =>
        new() { Type = MessageType.Error, Sender = "Sunucu", Text = text };

    public static ChatMessage CreateUserList(IEnumerable<string> users) =>
        new() { Type = MessageType.UserList, Sender = "Sunucu", Users = users.ToList() };

    #endregion

    /// <summary>Mesajı tek satırlık JSON metnine çevirir.</summary>
    public string ToJson()
    {
        return JsonSerializer.Serialize(this);
    }

    /// <summary>JSON metninden mesaj oluşturur; metin geçersizse null döner.</summary>
    public static ChatMessage? FromJson(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<ChatMessage>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Mesajın arayüzde gösterilecek, zaman bilgili hâli.</summary>
    public string ToDisplayString()
    {
        string time = Timestamp.ToString("HH:mm:ss");

        return Type switch
        {
            MessageType.Chat => $"[{time}] {Sender}: {Text}",
            MessageType.Private => $"[{time}] (Özel) {Sender} → {Recipient}: {Text}",
            MessageType.System => $"[{time}] *** {Text} ***",
            MessageType.Error => $"[{time}] HATA: {Text}",
            _ => $"[{time}] {Text}"
        };
    }
}
