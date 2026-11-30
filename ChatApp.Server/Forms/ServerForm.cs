using System.Net.Sockets;
using ChatApp.Server.Services;

namespace ChatApp.Server.Forms;

/// <summary>
/// Sunucu penceresi: sunucuyu başlatır/durdurur, bağlı istemcileri ve sunucu kayıtlarını gösterir.
/// </summary>
public partial class ServerForm : Form
{
    private readonly ChatServer _server = new();

    public ServerForm()
    {
        InitializeComponent();

        _server.LogMessage += Server_LogMessage;
        _server.ClientJoined += Server_ClientJoined;
        _server.ClientLeft += Server_ClientLeft;
    }

    private void ServerForm_Load(object? sender, EventArgs e)
    {
        List<string> addresses = ChatServer.GetLocalIPv4Addresses();
        lblLocalIp.Text = addresses.Count > 0
            ? "Yerel IP: " + string.Join(", ", addresses)
            : "Yerel IP: bulunamadı";
    }

    #region Buton olayları

    private void btnStart_Click(object? sender, EventArgs e)
    {
        try
        {
            _server.Start((int)nudPort.Value);
            UpdateServerStatus();
        }
        catch (SocketException ex)
        {
            MessageBox.Show(
                $"Sunucu başlatılamadı. Port {nudPort.Value} başka bir uygulama tarafından kullanılıyor olabilir.\n\nAyrıntı: {ex.Message}",
                "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnStop_Click(object? sender, EventArgs e)
    {
        btnStop.Enabled = false;
        await _server.StopAsync();
        lvClients.Items.Clear();
        UpdateServerStatus();
    }

    private async void btnAnnounce_Click(object? sender, EventArgs e)
    {
        string text = txtAnnouncement.Text.Trim();
        if (text.Length == 0)
        {
            return;
        }

        await _server.SendAnnouncementAsync(text);
        txtAnnouncement.Clear();
    }

    private async void ServerForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_server.IsRunning)
        {
            return;
        }

        // Kapanma bir kez iptal edilir; istemcilere "Sunucu kapatıldı" bilgisi gönderildikten
        // sonra pencere tekrar kapatılır. (Aksi hâlde mesaj gitmeden uygulama sonlanabilir.)
        e.Cancel = true;
        await _server.StopAsync();
        Close();
    }

    #endregion

    #region Sunucu olayları

    private void Server_LogMessage(object? sender, string text)
    {
        RunOnUiThread(() =>
        {
            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
            rtbLog.ScrollToCaret();
        });
    }

    private void Server_ClientJoined(object? sender, ConnectedClient client)
    {
        RunOnUiThread(() =>
        {
            var item = new ListViewItem(client.Username) { Tag = client };
            item.SubItems.Add(client.EndPoint);
            item.SubItems.Add(client.ConnectedAt.ToString("HH:mm:ss"));
            lvClients.Items.Add(item);
            UpdateClientCount();
        });
    }

    private void Server_ClientLeft(object? sender, ConnectedClient client)
    {
        RunOnUiThread(() =>
        {
            foreach (ListViewItem item in lvClients.Items)
            {
                if (item.Tag == client)
                {
                    lvClients.Items.Remove(item);
                    break;
                }
            }
            UpdateClientCount();
        });
    }

    #endregion

    private void UpdateServerStatus()
    {
        bool running = _server.IsRunning;

        btnStart.Enabled = !running;
        btnStop.Enabled = running;
        nudPort.Enabled = !running;
        btnAnnounce.Enabled = running;

        lblStatus.Text = running ? $"● Çalışıyor (port {_server.Port})" : "● Sunucu kapalı";
        lblStatus.ForeColor = running ? Color.Green : Color.Gray;
        UpdateClientCount();
    }

    private void UpdateClientCount()
    {
        lblClients.Text = $"Bağlı istemciler: {lvClients.Items.Count}";
    }

    /// <summary>
    /// Kontroller yalnızca onları oluşturan (UI) iş parçacığından güncellenebilir.
    /// Olay başka bir iş parçacığından gelirse Invoke ile UI iş parçacığına aktarılır.
    /// </summary>
    private void RunOnUiThread(Action action)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(action);
        }
        else
        {
            action();
        }
    }
}
