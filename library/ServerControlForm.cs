using System.Diagnostics;
using Microsoft.AspNetCore.Builder;

namespace test_aspnetcore_mvc_winforms;

public partial class ServerControlForm : Form
{
    private WebApplication? _app;
    private Task? _serverTask;

    public ServerControlForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Kestrel Server Control";
        this.Width = 400;
        this.Height = 250;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormClosing += (s, e) =>
        {
            if (_app != null)
            {
                StopServer();
            }
        };

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        var titleLabel = new Label
        {
            Text = "ASP.NET Core MVC Server",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 20)
        };

        var statusLabel = new Label
        {
            Text = "Status: Stopped",
            Name = "statusLabel",
            AutoSize = true,
            Location = new Point(20, 60),
            ForeColor = Color.Red
        };

        var urlLabel = new Label
        {
            Text = "http://localhost:5000",
            Name = "urlLabel",
            AutoSize = true,
            Location = new Point(20, 90),
            Font = new Font("Segoe UI", 10)
        };

        var startButton = new Button
        {
            Text = "Start Server",
            Name = "startButton",
            Location = new Point(20, 130),
            Width = 100
        };

        var stopButton = new Button
        {
            Text = "Stop Server",
            Name = "stopButton",
            Location = new Point(140, 130),
            Width = 100,
            Enabled = false
        };

        var openButton = new Button
        {
            Text = "Open Browser",
            Name = "openButton",
            Location = new Point(260, 130),
            Width = 100,
            Enabled = false
        };

        startButton.Click += (s, e) => StartServer(startButton, stopButton, openButton, statusLabel);
        stopButton.Click += (s, e) => StopServer(stopButton, startButton, openButton, statusLabel);
        openButton.Click += (s, e) => OpenBrowser();

        panel.Controls.Add(titleLabel);
        panel.Controls.Add(statusLabel);
        panel.Controls.Add(urlLabel);
        panel.Controls.Add(startButton);
        panel.Controls.Add(stopButton);
        panel.Controls.Add(openButton);

        this.Controls.Add(panel);
    }

    public void SetWebApplication(WebApplication app)
    {
        _app = app;
    }

    private void StartServer(Button startButton, Button stopButton, Button openButton, Label statusLabel)
    {
        if (_app == null)
            return;

        startButton.Enabled = false;
        _serverTask = _app.RunAsync();

        statusLabel.Text = "Status: Running";
        statusLabel.ForeColor = Color.Green;
        stopButton.Enabled = true;
        openButton.Enabled = true;
    }

    private void StopServer(Button? stopButton = null, Button? startButton = null, Button? openButton = null, Label? statusLabel = null)
    {
        if (_app == null)
            return;

        try
        {
            _app.StopAsync().Wait(5000);
            _serverTask?.Wait(5000);
        }
        catch
        {
            // Server already stopped or timeout
        }

        if (stopButton != null) stopButton.Enabled = false;
        if (startButton != null) startButton.Enabled = true;
        if (openButton != null) openButton.Enabled = false;
        if (statusLabel != null)
        {
            statusLabel.Text = "Status: Stopped";
            statusLabel.ForeColor = Color.Red;
        }
    }

    private void OpenBrowser()
    {
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "http://localhost:5000",
                UseShellExecute = true
            };
            Process.Start(psi);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to open browser: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
