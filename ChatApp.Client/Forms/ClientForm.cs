using System.Net.Sockets;
using ChatApp.Client.Services;
using ChatApp.Common;

namespace ChatApp.Client.Forms;

/// <summary>
/// İstemci penceresi: sunucuya bağlanır, mesaj gönderir/alır ve çevrimiçi kullanıcıları gösterir.
/// </summary>
public partial class ClientForm : Form
{
    private const string EveryoneItem = "(Herkes)";

    private readonly ChatClient _client = new();
    private readonly ChatHistoryService _historyService = new();

    /// <summary>Bağlantıyı kullanıcı mı kesti? (Beklenmedik kopmalarda uyarı göstermek için.)</summary>
    private bool _userRequestedDisconnect;

    public ClientForm()
    {
        InitializeComponent();

        _client.MessageReceived += Client_MessageReceived;
        _client.UserListReceived += Client_UserListReceived;
        _client.Disconnected += Client_Disconnected;

        UpdateConnectionStatus();
    }

    #region Buton olayları

    private async void btnConnect_Click(object? sender, EventArgs e)
    {
        string host = txtServer.Text.Trim();
        string username = txtUsername.Text.Trim();
        int port = (int)nudPort.Value;

        if (host.Length == 0)
        {
            ShowWarning("Sunucu adresi boş olamaz.");
            txtServer.Focus();
            return;
        }

        if (username.Length == 0)
        {
            ShowWarning("Lütfen bir kullanıcı adı girin.");
            txtUsername.Focus();
            return;
        }

        btnConnect.Enabled = false;
        lblStatus.Text = "● Bağlanıyor...";
        lblStatus.ForeColor = Color.DarkOrange;

        try
        {
            _userRequestedDisconnect = false;
            await _client.ConnectAsync(host, port, username);
            AppendMessage($"[{DateTime.Now:HH:mm:ss}] Sunucuya bağlanıldı: {host}:{port}", Color.Gray);
            txtMessage.Focus();
        }
        catch (SocketException ex)
        {
            ShowError($"Sunucuya bağlanılamadı ({host}:{port}).\n" +
                      $"Sunucunun çalıştığından ve adresin doğru olduğundan emin olun.\n\nAyrıntı: {ex.Message}");
        }
        catch (OperationCanceledException)
        {
            ShowError("Bağlantı zaman aşımına uğradı (5 sn). Sunucu adresini ve ağ bağlantınızı kontrol edin.");
        }
        catch (IOException ex)
        {
            ShowError($"Bağlantı sırasında hata oluştu.\n\nAyrıntı: {ex.Message}");
        }
        finally
        {
            UpdateConnectionStatus();
        }
    }

    private async void btnDisconnect_Click(object? sender, EventArgs e)
    {
        _userRequestedDisconnect = true;
        await _client.DisconnectAsync();
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        string text = txtMessage.Text.Trim();
        if (text.Length == 0 || !_client.IsConnected)
        {
            return;
        }

        try
        {
            await _client.SendAsync(text, GetSelectedRecipient());
            txtMessage.Clear();
            txtMessage.Focus();
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException)
        {
            ShowError($"Mesaj gönderilemedi.\n\nAyrıntı: {ex.Message}");
        }
    }

    private void btnSaveHistory_Click(object? sender, EventArgs e)
    {
        if (rtbMessages.TextLength == 0)
        {
            ShowWarning("Kaydedilecek mesaj yok.");
            return;
        }

        string username = txtUsername.Text.Trim().Length > 0 ? txtUsername.Text.Trim() : "kullanici";

        using var dialog = new SaveFileDialog
        {
            Title = "Sohbet geçmişini kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = _historyService.CreateDefaultFileName(username)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _historyService.Save(dialog.FileName, username, rtbMessages.Lines);
            MessageBox.Show($"Sohbet geçmişi kaydedildi:\n{dialog.FileName}", "Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Dosya kaydedilemedi.\n\nAyrıntı: {ex.Message}", "Kaydetme Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void lstUsers_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string? recipient = GetSelectedRecipient();
        lblRecipient.Text = recipient == null
            ? "Alıcı: Herkes (özel mesaj için sağdan kullanıcı seçin)"
            : $"Alıcı: {recipient} (özel mesaj)";
        lblRecipient.ForeColor = recipient == null ? SystemColors.GrayText : Color.Purple;
    }

    private async void ClientForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_client.IsConnected)
        {
            return;
        }

        // Kapanmadan önce sunucuya "ayrıldım" mesajı gönderilir, sonra pencere kapatılır.
        e.Cancel = true;
        _userRequestedDisconnect = true;
        await _client.DisconnectAsync();
        Close();
    }

    #endregion

    #region İstemci olayları

    private void Client_MessageReceived(object? sender, ChatMessage message)
    {
        RunOnUiThread(() => AppendMessage(message.ToDisplayString(), GetMessageColor(message)));
    }

    private void Client_UserListReceived(object? sender, List<string> users)
    {
        RunOnUiThread(() =>
        {
            string? previousSelection = GetSelectedRecipient();

            lstUsers.BeginUpdate();
            lstUsers.Items.Clear();
            lstUsers.Items.Add(EveryoneItem);
            foreach (string user in users.Where(u => u != _client.Username).OrderBy(u => u))
            {
                lstUsers.Items.Add(user);
            }
            lstUsers.EndUpdate();

            // Önceki seçim hâlâ listede ise korunur, yoksa "Herkes" seçilir.
            int index = previousSelection == null ? 0 : lstUsers.Items.IndexOf(previousSelection);
            lstUsers.SelectedIndex = index >= 0 ? index : 0;

            lblUsers.Text = $"Çevrimiçi kullanıcılar ({users.Count}):";
        });
    }

    private void Client_Disconnected(object? sender, string reason)
    {
        RunOnUiThread(() =>
        {
            AppendMessage($"[{DateTime.Now:HH:mm:ss}] {reason}", Color.Gray);
            lstUsers.Items.Clear();
            lblUsers.Text = "Çevrimiçi kullanıcılar:";
            UpdateConnectionStatus();

            // Bağlantı kullanıcı isteği dışında koptuysa açıkça uyar (uygulama kapanmaz).
            if (!_userRequestedDisconnect && !IsDisposed)
            {
                ShowWarning(reason);
            }
        });
    }

    #endregion

    #region Yardımcı metotlar

    private string? GetSelectedRecipient()
    {
        string? selected = lstUsers.SelectedItem as string;
        return selected == null || selected == EveryoneItem ? null : selected;
    }

    private Color GetMessageColor(ChatMessage message)
    {
        return message.Type switch
        {
            MessageType.Chat when message.Sender == _client.Username => Color.RoyalBlue,
            MessageType.Chat => Color.Black,
            MessageType.Private => Color.Purple,
            MessageType.System => Color.Gray,
            MessageType.Error => Color.Red,
            _ => Color.Black
        };
    }

    /// <summary>RichTextBox'a renkli bir satır ekler ve en alta kaydırır.</summary>
    private void AppendMessage(string text, Color color)
    {
        rtbMessages.SelectionStart = rtbMessages.TextLength;
        rtbMessages.SelectionLength = 0;
        rtbMessages.SelectionColor = color;
        rtbMessages.AppendText(text + Environment.NewLine);
        rtbMessages.SelectionColor = rtbMessages.ForeColor;
        rtbMessages.ScrollToCaret();
    }

    private void UpdateConnectionStatus()
    {
        bool connected = _client.IsConnected;

        btnConnect.Enabled = !connected;
        btnDisconnect.Enabled = connected;
        txtServer.Enabled = !connected;
        nudPort.Enabled = !connected;
        txtUsername.Enabled = !connected;
        txtMessage.Enabled = connected;
        btnSend.Enabled = connected;

        lblStatus.Text = connected
            ? $"● Bağlı: {_client.Username} → {txtServer.Text}:{nudPort.Value}"
            : "● Bağlı değil";
        lblStatus.ForeColor = connected ? Color.Green : Color.Gray;
    }

    private void ShowError(string message)
    {
        MessageBox.Show(message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void ShowWarning(string message)
    {
        MessageBox.Show(message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>
    /// Kontroller yalnızca onları oluşturan (UI) iş parçacığından güncellenebilir.
    /// Olay başka bir iş parçacığından gelirse BeginInvoke ile UI iş parçacığına aktarılır.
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

    #endregion
}
