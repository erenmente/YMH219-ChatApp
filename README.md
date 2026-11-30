# YMH219 – İstemci-Sunucu Chat Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

**TcpListener / TcpClient** ile aynı bilgisayarda veya aynı yerel ağda çalışan, Windows Forms tabanlı bir
sohbet sistemi. Bir **sunucu** uygulaması birden fazla **istemciyi** kabul eder; istemciler kullanıcı adıyla
bağlanır, herkese açık veya özel mesaj gönderir. Tüm ağ işlemleri `async/await` ile yapılır, böylece
arayüz donmaz.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|-----------|----------|
| C# / .NET 8 | Uygulama dili ve çalışma ortamı |
| Windows Forms | Sunucu ve istemci arayüzleri |
| `TcpListener`, `TcpClient`, `NetworkStream` | TCP/IP iletişimi |
| `StreamReader` / `StreamWriter` | Satır tabanlı mesaj okuma/yazma |
| `System.Text.Json` | Mesajların JSON'a çevrilmesi |
| `async` / `await`, `SemaphoreSlim` | Arayüzü dondurmayan ağ işlemleri |

Harici NuGet paketi kullanılmamıştır.

## Proje Yapısı

```
YMH219-ChatApp.sln
├── ChatApp.Common/              # Sunucu ve istemcinin ortak sınıf kütüphanesi
│   ├── MessageType.cs           # Join, Leave, Chat, Private, System, UserList, Error
│   ├── ChatMessage.cs           # Mesaj modeli, JSON dönüşümü, zamanlı gösterim
│   └── MessageChannel.cs        # TCP bağlantısı üzerinden mesaj gönder/al
├── ChatApp.Server/              # Sunucu (Windows Forms)
│   ├── Services/ChatServer.cs       # Bağlantı kabulü, yayın, özel mesaj, kullanıcı doğrulama
│   ├── Services/ConnectedClient.cs  # Bağlı istemci bilgisi (ad, IP:port, bağlanma zamanı)
│   └── Forms/ServerForm.cs
└── ChatApp.Client/              # İstemci (Windows Forms)
    ├── Services/ChatClient.cs         # Bağlanma, gönderme, dinleme, bağlantıyı kesme
    ├── Services/ChatHistoryService.cs # Sohbet geçmişini .txt'ye kaydetme
    └── Forms/ClientForm.cs
```

**Mesaj protokolü:** Her mesaj bir `ChatMessage` nesnesidir ve tek satırlık JSON olarak gönderilir:

```json
{"Type":"Chat","Sender":"Ali","Recipient":null,"Text":"Merhaba","Timestamp":"2026-11-30T17:05:12","Users":null}
```

1. İstemci bağlanınca `Join` mesajı gönderir; sunucu kullanıcı adını doğrular (boş, 20 karakterden uzun veya
   kullanımdaysa `Error` ile reddeder).
2. Sunucu katılımı herkese duyurur ve güncel kullanıcı listesini (`UserList`) gönderir.
3. `Chat` mesajları herkese, `Private` mesajlar yalnızca alıcıya ve gönderene iletilir.
4. İstemci ayrılırken `Leave` gönderir; bağlantı aniden koparsa sunucu bunu algılayıp listeden çıkarır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2022 veya 2026 (".NET masaüstü geliştirme" iş yükü)
ya da .NET 8 (veya daha yeni) SDK.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/erenmente/YMH219-ChatApp.git`
2. `YMH219-ChatApp.sln` dosyasını açın.
3. Çözüme sağ tıklayın → **Configure Startup Projects** → **Multiple startup projects** →
   `ChatApp.Server` ve `ChatApp.Client` için **Start** seçin. `F5` ile ikisi birlikte açılır.
4. Sunucu penceresinde **Sunucuyu Başlat**'a basın (varsayılan port 5000).
5. İstemcide kullanıcı adı yazıp **Bağlan**'a basın. İkinci bir istemci için Solution Explorer'da
   `ChatApp.Client` → sağ tık → **Debug → Start New Instance**.

**Komut satırı ile** (her komut ayrı bir terminalde):
```bash
dotnet run --project ChatApp.Server
dotnet run --project ChatApp.Client
dotnet run --project ChatApp.Client
```

**Yerel ağda kullanım:** Sunucu penceresinin sağ üstünde bilgisayarın yerel IP adresi yazar. Diğer
bilgisayardaki istemcide **Sunucu** alanına bu IP'yi girin. İlk çalıştırmada Windows Güvenlik Duvarı izin
isterse "Özel ağlar" için izin verin.

## Temel Özellikler

**Sunucu**
- Port seçimi, **Sunucuyu Başlat / Durdur**, renkli durum göstergesi ve yerel IP bilgisi
- Bağlı istemcilerin **kullanıcı adı, IP:port ve bağlanma zamanı** listesi
- Zaman bilgili sunucu kayıtları (katılma, ayrılma, mesajlar)
- Tüm kullanıcılara **duyuru** gönderme
- Port kullanımdaysa uygulama kapanmadan hata mesajı

**İstemci**
- Sunucu adresi, port ve **kullanıcı adı ile bağlanma**
- **Mesaj Gönder** (Enter ile) ve **Bağlantıyı Kes**
- Gönderilen ve alınan mesajlar **zaman bilgisiyle**, türüne göre renkli gösterilir
- Çevrimiçi kullanıcı listesi; listeden kullanıcı seçerek **özel mesaj**
- **Sohbet geçmişini .txt dosyasına kaydetme**
- Sunucuya ulaşılamaması, zaman aşımı, sunucunun kapanması gibi durumlar uygulama kapanmadan bildirilir

## Ekran Görüntüleri

| Sunucu | İstemciler |
|--------|------------|
| ![Sunucu](docs/screenshots/01-sunucu.png) | ![İstemciler](docs/screenshots/02-istemci.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Mesajlar şifrelenmeden gönderilir; yalnızca güvenilir yerel ağda kullanım içindir.
- Tek bir sohbet odası vardır; birden fazla oda desteği eklenebilir.
- Sunucu kapatılınca mesaj geçmişi sunucuda saklanmaz (istemci kendi geçmişini kaydedebilir).

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Eren Mente
- **Öğrenci No:** 250542026
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
