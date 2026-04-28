using System;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private CancellationTokenSource _downloadCts;
        private TcpClient _chatClient;
        private NetworkStream _chatStream;

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrl.Text)) return;
            SaveFileDialog sfd = new SaveFileDialog { FileName = "file" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _downloadCts = new CancellationTokenSource();
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                try
                {
                    await DownloadFileAsync(txtUrl.Text, sfd.FileName, _downloadCts.Token);
                    lstDownloads.Items.Add($"Готово: {Path.GetFileName(sfd.FileName)}");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
                finally
                {
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                    progressBar.Value = 0;
                }
            }
        }

        private void btnStop_Click(object sender, EventArgs e) => _downloadCts?.Cancel();

        private async Task DownloadFileAsync(string url, string path, CancellationToken token)
        {
            using (var client = new HttpClient())
            using (var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token))
            {
                var totalBytes = response.Content.Headers.ContentLength ?? -1L;
                using (var stream = await response.Content.ReadAsStreamAsync())
                using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                {
                    var buffer = new byte[8192];
                    long totalRead = 0;
                    int read;
                    while ((read = await stream.ReadAsync(buffer, 0, buffer.Length, token)) > 0)
                    {
                        await fs.WriteAsync(buffer, 0, read, token);
                        totalRead += read;
                        if (totalBytes != -1)
                        {
                            int progress = (int)((double)totalRead / totalBytes * 100);
                            progressBar.Invoke((MethodInvoker)(() => progressBar.Value = progress));
                        }
                    }
                }
            }
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                _chatClient = new TcpClient();
                await _chatClient.ConnectAsync("127.0.0.1", 8888);
                _chatStream = _chatClient.GetStream();
                btnConnect.Enabled = false;
                _ = ReceiveMessagesAsync();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (_chatStream == null) return;
            byte[] data = Encoding.UTF8.GetBytes(txtMessage.Text);
            await _chatStream.WriteAsync(data, 0, data.Length);
            txtChat.AppendText($"Вы: {txtMessage.Text}\n");
            txtMessage.Clear();
        }

        private async Task ReceiveMessagesAsync()
        {
            byte[] buffer = new byte[8192];
            try
            {
                while (true)
                {
                    int read = await _chatStream.ReadAsync(buffer, 0, buffer.Length);
                    if (read == 0) break;
                    string msg = Encoding.UTF8.GetString(buffer, 0, read);
                    txtChat.Invoke((MethodInvoker)(() => txtChat.AppendText($"Сервер: {msg}\n")));
                }
            }
            catch { }
        }

        private void lstDownloads_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
