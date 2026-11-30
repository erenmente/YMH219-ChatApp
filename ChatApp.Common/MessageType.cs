using System.Text.Json.Serialization;

namespace ChatApp.Common;

/// <summary>
/// Sunucu ile istemci arasında gönderilen mesajın türü.
/// JSON'a sayı yerine okunabilir metin olarak ("Chat", "Join" ...) yazılır.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum MessageType
{
    Join,       // İstemci → Sunucu: kullanıcı adıyla katılma isteği
    Leave,      // İstemci → Sunucu: ayrılma
    Chat,       // Herkese açık sohbet mesajı
    Private,    // Tek bir kullanıcıya özel mesaj
    System,     // Sunucunun bilgi mesajı (ör. "Ali sohbete katıldı")
    UserList,   // Sunucu → İstemci: çevrimiçi kullanıcı listesi
    Error       // Sunucu → İstemci: hata bildirimi (ör. kullanıcı adı kullanımda)
}
