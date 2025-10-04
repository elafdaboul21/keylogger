using System;
using System.IO;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Keylogger
{
    public partial class MainWindow : Window
    {
        private readonly string _logPath;
        private readonly StreamWriter _writer;

        public MainWindow()
        {
            InitializeComponent();

            Focusable = true;
            Opened += (_, __) => this.Focus();

            _logPath = Path.GetFullPath("./keystrokes.log");
            Header.Text += $"\n\nKayıt konumu:\n{_logPath}";

            _writer = new StreamWriter(_logPath, append: true, System.Text.Encoding.UTF8) { AutoFlush = true };
            _writer.WriteLine($"--- Session start: {DateTime.Now:yyyy-MM-dd HH:mm:ss} ---");

            // capture keys while the window is focused
            this.AddHandler(InputElement.KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);

            OpenLogBtn.Click += OpenLogBtn_Click!;
        }

        private void OpenLogBtn_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (!File.Exists(_logPath))
                {
                    var w = new Window
                    {
                        Width = 300,
                        Height = 100,
                        Content = new TextBlock { Text = "Log dosyası henüz oluşmadı." }
                    };
                    _ = w.ShowDialog(this);
                    return;
                }

                // Open/show file in OS file manager
                if (OperatingSystem.IsMacOS())
                {
                    // Reveal in Finder
                    Process.Start("open", $"-R \"{_logPath}\"");
                }
                else if (OperatingSystem.IsWindows())
                {
                    Process.Start(new ProcessStartInfo("explorer.exe", $"\"{_logPath}\"") { UseShellExecute = true });
                }
                else // Linux
                {
                    Process.Start("xdg-open", $"\"{Path.GetDirectoryName(_logPath)}\"");
                }
            }
            catch (Exception ex)
            {
                var w = new Window
                {
                    Width = 420,
                    Height = 140,
                    Content = new TextBlock { Text = "Hata: " + ex.Message, TextWrapping = Avalonia.Media.TextWrapping.Wrap }
                };
                _ = w.ShowDialog(this);
            }
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            // exit shortcuts
            if (e.Key == Key.Escape || (e.Key == Key.Q && e.KeyModifiers.HasFlag(KeyModifiers.Control)))
            {
                Close();
                return;
            }

            var mods = "";
            if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) mods += "Ctrl+";
            if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) mods += "Shift+";
            if (e.KeyModifiers.HasFlag(KeyModifiers.Alt)) mods += "Alt+";

            var keyLabel = string.IsNullOrEmpty(mods) ? e.Key.ToString() : mods + e.Key;

            var line = $"{DateTime.Now:HH:mm:ss.fff}  {keyLabel}";
            _writer.WriteLine(line);

            // Just add; Items is read-only ItemCollection
            LiveList.Items.Add(line);
            var count = LiveList.Items.Count;
            if (count > 0)
            {
                var last = LiveList.Items[count - 1];
                LiveList.ScrollIntoView(last);
            }
        }

        protected override void OnClosing(WindowClosingEventArgs e)
        {
            _writer.WriteLine($"--- Session end: {DateTime.Now:yyyy-MM-dd HH:mm:ss} ---");
            _writer.Dispose();
            base.OnClosing(e);
        }
    }
}
