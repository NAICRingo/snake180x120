namespace SnakeGame;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.WebBrowser webBrowser;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.webBrowser = new System.Windows.Forms.WebBrowser();
        this.SuspendLayout();

        this.webBrowser.Dock = System.Windows.Forms.DockStyle.Fill;
        this.webBrowser.Location = new System.Drawing.Point(0, 0);
        this.webBrowser.MinimumSize = new System.Drawing.Size(0, 0);
        this.webBrowser.Name = "webBrowser";
        this.webBrowser.Size = new System.Drawing.Size(188, 128);
        this.webBrowser.TabIndex = 0;
        this.webBrowser.ScriptErrorsSuppressed = true;
        this.webBrowser.ScrollBarsEnabled = false;
        this.webBrowser.IsWebBrowserContextMenuEnabled = false;
        this.webBrowser.WebBrowserShortcutsEnabled = false;
        this.webBrowser.AllowWebBrowserDrop = false;

        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(34, 34, 34);
        this.ClientSize = new System.Drawing.Size(188, 128);
        this.ControlBox = false;
        this.Controls.Add(this.webBrowser);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "Form1";
        this.ShowIcon = true;
        this.ShowInTaskbar = true;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Snake";
        this.TopMost = false;
        this.ResumeLayout(false);
    }
}
