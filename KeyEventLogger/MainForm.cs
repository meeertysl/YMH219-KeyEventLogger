using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger;

/// <summary>
/// Eğitsel tuş olayı kaydedici.
///
/// KAPSAM: Yalnızca bu pencere etkinken (odaktayken) yapılan tuş girişleri kaydedilir.
/// Sistem genelinde klavye dinleme (global hook) yoktur, uygulama gizli çalışmaz,
/// başlangıçta kendiliğinden açılmaz ve veriyi ağ üzerinden göndermez.
/// </summary>
public class MainForm : Form
{
    private readonly List<KeyLogEntry> _entries = new();
    private readonly HashSet<Keys> _heldKeys = new(); // Basılı tutulan tuşun tekrar eden KeyDown olayları yok sayılır
    private bool _recording;

    private readonly Button _startButton = new() { Text = "Başlat", AutoSize = true, TabStop = false };
    private readonly Button _stopButton = new() { Text = "Durdur", AutoSize = true, TabStop = false, Enabled = false };
    private readonly Button _clearButton = new() { Text = "Temizle", AutoSize = true, TabStop = false };
    private readonly Button _saveButton = new() { Text = "TXT'ye Kaydet", AutoSize = true, TabStop = false };

    private readonly Label _indicator = new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 11F, FontStyle.Bold),
        Anchor = AnchorStyles.Left,
        Margin = new Padding(16, 6, 3, 3)
    };

    private readonly ListBox _logList = new()
    {
        Dock = DockStyle.Fill,
        Font = new Font("Consolas", 10F),
        IntegralHeight = false,
        HorizontalScrollbar = true,
        TabStop = false
    };

    private readonly Label _noticeLabel = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = true,
        ForeColor = SystemColors.GrayText,
        Text = "Yalnızca bu pencere etkinken yapılan tuş girişleri kaydedilir. " +
               "Sistem genelinde dinleme yapılmaz, veri ağa gönderilmez; kayıt yalnızca isterseniz yerel .txt dosyasına yazılır."
    };

    private readonly ToolStripStatusLabel _statsLabel = new() { Spring = true, TextAlign = ContentAlignment.MiddleLeft };

    public MainForm()
    {
        Text = "Key Event Logger (Eğitsel)";
        ClientSize = new Size(780, 540);
        MinimumSize = new Size(640, 400);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true; // Tuşlar önce forma gelsin

        BuildLayout();
        WireEvents();
        UpdateRecordingState();
        UpdateStatistics();
    }

    // ---------------------------------------------------------------- Arayüz

    private void BuildLayout()
    {
        var topBar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8, 8, 8, 4), WrapContents = false };
        topBar.Controls.AddRange(new Control[] { _startButton, _stopButton, _clearButton, _saveButton, _indicator });

        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(10, 4, 10, 4) };
        bottomPanel.Controls.Add(_noticeLabel);

        var statusStrip = new StatusStrip();
        statusStrip.Items.Add(_statsLabel);

        var listHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 4, 8, 4) };
        listHost.Controls.Add(_logList);

        // Eklenme sırası: Fill önce, kenara yaslananlar sonra.
        Controls.Add(listHost);
        Controls.Add(bottomPanel);
        Controls.Add(statusStrip);
        Controls.Add(topBar);
    }

    private void WireEvents()
    {
        _startButton.Click += (_, _) => StartRecording();
        _stopButton.Click += (_, _) => StopRecording();
        _clearButton.Click += (_, _) => ClearEntries();
        _saveButton.Click += (_, _) => SaveToFile();

        KeyDown += OnFormKeyDown;
        KeyUp += OnFormKeyUp;

        // Pencere odağı kaybedince tuşlar artık alınmaz; kullanıcı bunu görsün.
        Activated += (_, _) => UpdateRecordingState();
        Deactivate += (_, _) =>
        {
            _heldKeys.Clear(); // Odak dışında bırakılan tuşun KeyUp olayı gelmeyecek
            UpdateRecordingState();
        };
    }

    // ------------------------------------------------------ Kayıt kontrolü

    private void StartRecording()
    {
        _recording = true;
        _heldKeys.Clear();
        UpdateRecordingState();
        ActiveControl = null; // Odak butonda kalmasın; boşluk/Enter butonu tetiklemesin
    }

    private void StopRecording()
    {
        _recording = false;
        _heldKeys.Clear();
        UpdateRecordingState();
        ActiveControl = null;
    }

    private void UpdateRecordingState()
    {
        _startButton.Enabled = !_recording;
        _stopButton.Enabled = _recording;

        if (!_recording)
        {
            _indicator.Text = "■ KAYIT KAPALI";
            _indicator.ForeColor = Color.Gray;
        }
        else if (!ContainsFocus && !Focused && ActiveForm != this)
        {
            _indicator.Text = "● KAYIT AÇIK (pencere pasif, tuşlar alınmıyor)";
            _indicator.ForeColor = Color.DarkOrange;
        }
        else
        {
            _indicator.Text = "● KAYIT AÇIK";
            _indicator.ForeColor = Color.Firebrick;
        }
    }

    // -------------------------------------------------------- Tuş olayları

    private void OnFormKeyDown(object? sender, KeyEventArgs e)
    {
        if (!_recording)
        {
            return;
        }

        RecordKeyDown(e.KeyCode, e.Modifiers);
        e.Handled = true;
        e.SuppressKeyPress = true; // Kayıt sırasında tuşlar başka kontrolleri tetiklemesin
    }

    private void OnFormKeyUp(object? sender, KeyEventArgs e)
    {
        if (!_recording)
        {
            return;
        }

        // Yalnızca basılışı kaydedilmiş tuşların bırakılışı yazılır.
        if (_heldKeys.Remove(e.KeyCode))
        {
            AddEntry(KeyEventType.KeyUp, e.KeyCode, e.Modifiers);
        }

        e.Handled = true;
    }

    /// <summary>
    /// Tab, Enter, Escape ve ok tuşları Windows tarafından gezinme için işlendiğinden
    /// KeyDown olayı oluşmaz; kayıt sırasında bu tuşlar burada yakalanır.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        Keys key = keyData & Keys.KeyCode;
        if (_recording && key is Keys.Tab or Keys.Enter or Keys.Escape or Keys.Up or Keys.Down or Keys.Left or Keys.Right)
        {
            RecordKeyDown(key, keyData & Keys.Modifiers);
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void RecordKeyDown(Keys key, Keys modifiers)
    {
        if (!_heldKeys.Add(key))
        {
            return; // Tuş basılı tutuluyor, otomatik tekrar kaydedilmez
        }

        AddEntry(KeyEventType.KeyDown, key, modifiers);
    }

    private void AddEntry(KeyEventType type, Keys key, Keys modifiers)
    {
        string modifierText = IsModifierKey(key) ? string.Empty : DescribeModifiers(modifiers);
        var entry = new KeyLogEntry(DateTime.Now, type, DescribeKey(key), modifierText);

        _entries.Add(entry);
        _logList.Items.Add(entry.ToString());
        _logList.TopIndex = Math.Max(0, _logList.Items.Count - 1); // Son kayda kaydır

        if (type == KeyEventType.KeyDown)
        {
            UpdateStatistics();
        }
    }

    // ------------------------------------------------------------- İşlemler

    private void ClearEntries()
    {
        _entries.Clear();
        _logList.Items.Clear();
        UpdateStatistics();
        ActiveControl = null;
    }

    private void SaveToFile()
    {
        if (_entries.Count == 0)
        {
            MessageBox.Show(this, "Kaydedilecek tuş kaydı yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Tuş kayıtlarını kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"tus-kaydi-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            KeyLogFileWriter.Save(dialog.FileName, _entries);
            MessageBox.Show(this, $"{_entries.Count} kayıt şuraya yazıldı:\n{dialog.FileName}", "Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (LogFileException ex)
        {
            MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdateStatistics() => _statsLabel.Text = KeyStatistics.Summary(_entries);

    // -------------------------------------------------------- Tuş adları

    private static bool IsModifierKey(Keys key) =>
        key is Keys.ShiftKey or Keys.ControlKey or Keys.Menu
            or Keys.LShiftKey or Keys.RShiftKey or Keys.LControlKey or Keys.RControlKey or Keys.LMenu or Keys.RMenu;

    private static string DescribeModifiers(Keys modifiers)
    {
        string text = string.Empty;
        if (modifiers.HasFlag(Keys.Control))
        {
            text += "Ctrl+";
        }

        if (modifiers.HasFlag(Keys.Shift))
        {
            text += "Shift+";
        }

        if (modifiers.HasFlag(Keys.Alt))
        {
            text += "Alt+";
        }

        return text;
    }

    private static string DescribeKey(Keys key)
    {
        if (key >= Keys.D0 && key <= Keys.D9)
        {
            return ((int)key - (int)Keys.D0).ToString();
        }

        return key switch
        {
            Keys.ControlKey or Keys.LControlKey or Keys.RControlKey => "Ctrl",
            Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey => "Shift",
            Keys.Menu or Keys.LMenu or Keys.RMenu => "Alt",
            Keys.Return => "Enter",
            Keys.Back => "Backspace",
            Keys.Capital => "CapsLock",
            Keys.Oemcomma => ",",
            Keys.OemPeriod => ".",
            _ => key.ToString()
        };
    }
}
