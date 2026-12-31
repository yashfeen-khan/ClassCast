using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ClassCast.Capture
{
    public partial class ScreenSharePanel : UserControl
    {
        private Process? ffmpeg;

        // Windows functions to find a window and bring it to the front
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }
        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(IntPtr window, int what, out RECT rect, int size);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr window);
        [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr window, int how);
        [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr window);

        private record Source(string Name, IntPtr Window, Rectangle Area)
        {
            public override string ToString() => Name;
        }

        public ScreenSharePanel()
        {
            InitializeComponent();
            btnStop.Enabled = false;
            cmbSource.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSource.DropDown += (s, e) => LoadSources();
            LoadSources();
            HandleDestroyed += (s, e) => StopSharing();
        }

        private void LoadSources()
        {
            cmbSource.Items.Clear();

            int number = 1;
            foreach (Screen screen in Screen.AllScreens)
                cmbSource.Items.Add(new Source("Screen " + number++, IntPtr.Zero, screen.Bounds));

            foreach (Process p in Process.GetProcesses())
            {
                if (p.MainWindowTitle == "" || p.Id == Environment.ProcessId) continue;

                // Calculator, Settings etc. hide behind one shared name, so use their title
                string name = p.ProcessName == "ApplicationFrameHost"
                    ? p.MainWindowTitle
                    : char.ToUpper(p.ProcessName[0]) + p.ProcessName.Substring(1);

                cmbSource.Items.Add(new Source(name, p.MainWindowHandle, Rectangle.Empty));
            }
            cmbSource.SelectedIndex = 0;
        }

        private static Rectangle WindowArea(IntPtr window)
        {
            if (IsIconic(window)) ShowWindow(window, 9); // un-minimize
            SetForegroundWindow(window);
            Thread.Sleep(500); // give it time to appear

            DwmGetWindowAttribute(window, 9, out RECT r, Marshal.SizeOf<RECT>());
            Rectangle area = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
            return Rectangle.Intersect(area, SystemInformation.VirtualScreen);
        }

        private void btnShare_Click(object? sender, EventArgs e)
        {
            if (cmbSource.SelectedItem is not Source source) return;

            Rectangle a = source.Window == IntPtr.Zero ? source.Area : WindowArea(source.Window);
            if (a.Width < 2 || a.Height < 2)
            {
                MessageBox.Show("That window is not visible. Open it and try again.");
                return;
            }

            ffmpeg = new Process();
            ffmpeg.StartInfo.FileName = "ffmpeg";
            ffmpeg.StartInfo.Arguments =
                $"-f gdigrab -framerate 15 -offset_x {a.X} -offset_y {a.Y} -video_size {a.Width}x{a.Height} -i desktop" +
                " -vf crop=trunc(iw/2)*2:trunc(ih/2)*2" +
                " -c:v libx264 -preset ultrafast -tune zerolatency -pix_fmt yuv420p -g 30" +
                " -f rtsp -rtsp_transport tcp rtsp://localhost:8554/screen";
            ffmpeg.StartInfo.UseShellExecute = false;
            ffmpeg.StartInfo.CreateNoWindow = true;
            ffmpeg.StartInfo.RedirectStandardInput = true;
            ffmpeg.SynchronizingObject = this;
            ffmpeg.EnableRaisingEvents = true;
            ffmpeg.Exited += (s, args) => StopSharing();

            try
            {
                ffmpeg.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not start FFmpeg: " + ex.Message);
                return;
            }

            lblStatus.Text = "Live";
            btnShare.Enabled = false;
            cmbSource.Enabled = false;
            btnStop.Enabled = true;
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            StopSharing();
        }

        private void StopSharing()
        {
            if (ffmpeg == null) return;

            Process running = ffmpeg;
            ffmpeg = null;
            running.EnableRaisingEvents = false;

            if (!running.HasExited)
            {
                running.StandardInput.Write("q");
                if (!running.WaitForExit(3000)) running.Kill();
            }
            running.Dispose();

            lblStatus.Text = "Not sharing";
            btnShare.Enabled = true;
            cmbSource.Enabled = true;
            btnStop.Enabled = false;
        }
    }
}