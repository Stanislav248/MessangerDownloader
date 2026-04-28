namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabDownloader;
        private System.Windows.Forms.TabPage tabMessenger;

        // Downloader controls
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.ListBox lstDownloads;

        // Messenger controls
        private System.Windows.Forms.RichTextBox txtChat;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.ListBox lstContacts;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDownloader = new System.Windows.Forms.TabPage();
            this.tabMessenger = new System.Windows.Forms.TabPage();

            this.txtUrl = new System.Windows.Forms.TextBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lstDownloads = new System.Windows.Forms.ListBox();

            this.txtChat = new System.Windows.Forms.RichTextBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lstContacts = new System.Windows.Forms.ListBox();

            this.tabControl.SuspendLayout();
            this.tabDownloader.SuspendLayout();
            this.tabMessenger.SuspendLayout();
            this.SuspendLayout();

            this.tabControl.Controls.Add(this.tabDownloader);
            this.tabControl.Controls.Add(this.tabMessenger);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;

            // --- Вкладка Downloader ---
            this.txtUrl.Location = new System.Drawing.Point(10, 10);
            this.txtUrl.Size = new System.Drawing.Size(350, 23);
            this.txtUrl.PlaceholderText = "Вставте посилання тут (наприклад, посилання на .jpg)";

            this.btnStart.Location = new System.Drawing.Point(370, 9);
            this.btnStart.Size = new System.Drawing.Size(75, 25);
            this.btnStart.Text = "Start";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            this.btnStop.Location = new System.Drawing.Point(450, 9);
            this.btnStop.Size = new System.Drawing.Size(75, 25);
            this.btnStop.Text = "Stop";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            this.progressBar.Location = new System.Drawing.Point(10, 40);
            this.progressBar.Size = new System.Drawing.Size(515, 23);

            this.lstDownloads.Location = new System.Drawing.Point(10, 70);
            this.lstDownloads.Size = new System.Drawing.Size(515, 250);

            this.tabDownloader.Controls.AddRange(new System.Windows.Forms.Control[] { txtUrl, btnStart, btnStop, progressBar, lstDownloads });
            this.tabDownloader.Text = "Downloader";

            // --- Вкладка Messenger ---
            this.btnConnect.Location = new System.Drawing.Point(10, 10);
            this.btnConnect.Size = new System.Drawing.Size(100, 25);
            this.btnConnect.Text = "Connect";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);

            this.lstContacts.Location = new System.Drawing.Point(10, 40);
            this.lstContacts.Size = new System.Drawing.Size(100, 240);

            this.txtChat.Location = new System.Drawing.Point(120, 10);
            this.txtChat.Size = new System.Drawing.Size(405, 270);
            this.txtChat.ReadOnly = true;

            this.txtMessage.Location = new System.Drawing.Point(120, 290);
            this.txtMessage.Size = new System.Drawing.Size(300, 23);

            this.btnSend.Location = new System.Drawing.Point(425, 289);
            this.btnSend.Size = new System.Drawing.Size(100, 25);
            this.btnSend.Text = "Send";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);

            this.tabMessenger.Controls.AddRange(new System.Windows.Forms.Control[] { btnConnect, lstContacts, txtChat, txtMessage, btnSend });
            this.tabMessenger.Text = "Messenger";

            this.ClientSize = new System.Drawing.Size(550, 380);
            this.Controls.Add(this.tabControl);
            this.Text = "STEP Project";
            this.tabControl.ResumeLayout(false);
            this.tabDownloader.ResumeLayout(false);
            this.tabDownloader.PerformLayout();
            this.tabMessenger.ResumeLayout(false);
            this.tabMessenger.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}