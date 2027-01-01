using ClassCast.Shared.Models.Class;
using System.Diagnostics;

namespace ClassCast;

public class AnnouncementsPanel : UserControl
{
    public AnnouncementsPanel(IClassService service)
    {
        BackColor = Theme.Background;

        // A column that stacks items from top to bottom and can scroll.
        var page = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(24)
        };

        var message = new TextBox { Multiline = true, Width = 600, Height = 80, MaxLength = 500 };
        var link = new TextBox { Width = 600, PlaceholderText = "https://..." };
        foreach (var box in new[] { message, link })
        {
            box.Font = new Font("Segoe UI", 12);
            box.BackColor = Theme.Background;
            box.ForeColor = Theme.Text;
            box.BorderStyle = BorderStyle.FixedSingle;
        }

        var error = MakeLabel("", Theme.Stop);

        var send = new Button
        {
            Text = "Send",
            Size = new Size(160, 40),
            FlatStyle = FlatStyle.Flat,
            BackColor = Theme.Primary,
            ForeColor = Theme.Background,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        send.FlatAppearance.BorderSize = 0;

        // The list of announcements already sent.
        var sent = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };

        send.Click += async (s, e) =>
        {
            string text = message.Text.Trim();
            string url = link.Text.Trim();

            if (text == "" && url == "") { error.Text = "Type a message or a link."; return; }
            if (url != "" && !url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                error.Text = "Link must start with http:// or https://";
                return;
            }

            var announcement = new Announcement
            {
                Message = text,
                Link = url == "" ? null : url,
                SentAt = DateTime.Now
            };

            send.Enabled = false; // stops double clicks
            try
            {
                await service.SendAnnouncement(announcement);
                var card = MakeCard(announcement);
                sent.Controls.Add(card);
                sent.Controls.SetChildIndex(card, 0); // newest on top
                message.Clear();
                link.Clear();
                error.Text = "";
            }
            catch (Exception ex) { error.Text = "Not sent: " + ex.Message; }
            finally { send.Enabled = true; }
        };

        page.Controls.AddRange(new Control[]
        {
            MakeLabel("Message", Theme.Text), message,
            MakeLabel("Link (optional)", Theme.Text), link,
            error, send,
            MakeLabel("Sent", Theme.Text), sent
        });
        Controls.Add(page);
    }

    static Label MakeLabel(string text, Color color) => new()
    {
        Text = text,
        ForeColor = color,
        AutoSize = true,
        UseMnemonic = false,
        MaximumSize = new Size(560, 0),
        Font = new Font("Segoe UI", 11),
        Margin = new Padding(3, 8, 3, 4)
    };

    private void InitializeComponent()
    {}

    // One sent announcement: orange bar, time, message and link.
    static Control MakeCard(Announcement a)
    {
        var card = new FlowLayoutPanel
        {
            AutoSize = true,
            MinimumSize = new Size(600, 0),
            WrapContents = false,
            FlowDirection = FlowDirection.TopDown,
            BackColor = Theme.Card,
            Padding = new Padding(16, 8, 16, 8),
            Margin = new Padding(3, 0, 3, 16)
        };
        card.Paint += (s, e) =>
        {
            using var brush = new SolidBrush(Theme.Primary);
            e.Graphics.FillRectangle(brush, 0, 0, 4, card.Height);
        };

        card.Controls.Add(MakeLabel(a.SentAt.ToString("HH:mm"), Theme.TextSecondary));
        if (a.Message != "") card.Controls.Add(MakeLabel(a.Message, Theme.Text));

        if (a.Link != null)
        {
            var link = new LinkLabel
            {
                Text = a.Link,
                AutoSize = true,
                LinkColor = Theme.Live,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 11)
            };
            link.LinkClicked += (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo(a.Link) { UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show("Could not open link: " + ex.Message); }
            };
            card.Controls.Add(link);
        }
        return card;
    }
}