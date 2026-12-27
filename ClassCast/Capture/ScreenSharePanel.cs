using System.Diagnostics;

namespace ClassCast.Capture
{
    public partial class ScreenSharePanel : UserControl
    {
        private Process? ffmpeg;

        public ScreenSharePanel()
        {
            InitializeComponent();
            btnStop.Enabled = false;
            HandleDestroyed += (s, e) => StopSharing();
        }

        private void btnShare_Click(object? sender, EventArgs e)
        {
            ffmpeg = new Process();
            ffmpeg.StartInfo.FileName = "ffmpeg";
            ffmpeg.StartInfo.Arguments = "-f gdigrab -framerate 15 -i desktop -c:v libx264 -preset ultrafast -tune zerolatency -pix_fmt yuv420p -g 30 -f rtsp -rtsp_transport tcp rtsp://localhost:8554/screen";
            ffmpeg.StartInfo.UseShellExecute = false;
            ffmpeg.StartInfo.CreateNoWindow = true;
            ffmpeg.StartInfo.RedirectStandardInput = true;

            // notice if FFmpeg stops by itself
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
                running.StandardInput.Write("q"); // same as pressing q
                if (!running.WaitForExit(3000)) running.Kill();
            }
            running.Dispose();

            lblStatus.Text = "Not sharing";
            btnShare.Enabled = true;
            btnStop.Enabled = false;
        }
    }
}