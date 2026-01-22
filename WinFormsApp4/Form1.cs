using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp4;
public partial class Form1 : Form
{
    private TcpClient? _client;
    private StreamReader? _reader;
    private StreamWriter? _writer;

    public Form1()
    {
        InitializeComponent();
        txtChat.Multiline = true;
        txtChat.ScrollBars = ScrollBars.Vertical;
        txtChat.ReadOnly = true;

        SetUiConnected(false);
    }

    private void SetUiConnected(bool connected)
    {
        btnSend.Enabled = connected;
        btnRefresh.Enabled = connected;
        txtMsg.Enabled = connected;

        btnConnect.Enabled = !connected;
        txtUser.Enabled = !connected;
    }

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        try
        {
            string username = txtUser.Text.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("¬веди username");
                return;
            }

            _client = new TcpClient();
            await _client.ConnectAsync("127.0.0.1", 5001);

            var stream = _client.GetStream();
            _reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
            _writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true) { AutoFlush = true };

            // перше пов≥домленн€: USER|username
            await _writer.WriteLineAsync("USER|" + username);

            SetUiConnected(true);

            // одразу п≥дт€гнемо чат
            await PullAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Connect error: " + ex.Message);
            Cleanup();
            SetUiConnected(false);
        }
    }

    private async void btnSend_Click(object sender, EventArgs e)
    {
        if (_writer == null) return;

        string msg = txtMsg.Text.Trim();
        if (msg.Length == 0) return;

        try
        {
            await _writer.WriteLineAsync("SEND|" + msg);
            txtMsg.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Send error: " + ex.Message);
        }
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        try
        {
            await PullAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Refresh error: " + ex.Message);
        }
    }

    private async Task PullAsync()
    {
        if (_writer == null || _reader == null) return;

        await _writer.WriteLineAsync("PULL");

        while (true)
        {
            string? line = await _reader.ReadLineAsync();
            if (line == null) throw new IOException("Server closed connection");

            if (line == "END") break;

            txtChat.AppendText(line + Environment.NewLine);
        }
    }

    private void Cleanup()
    {
        try { _writer?.Dispose(); } catch { }
        try { _reader?.Dispose(); } catch { }
        try { _client?.Close(); } catch { }

        _writer = null;
        _reader = null;
        _client = null;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        try { _writer?.WriteLine("QUIT"); } catch { }
        Cleanup();
        base.OnFormClosed(e);
    }
}
