using ClassCast.Shared.Models.Class;

namespace ClassCast;

public class HandsPanel : UserControl
{
    readonly IClassService service;
    readonly FlowLayoutPanel page = new()
    {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoScroll = true,
        Padding = new Padding(24)
    };
    readonly Label empty = MakeLabel("No raised hands.", Theme.TextSecondary);

    // Remembers each row by roll number, so nobody is listed twice.
    readonly Dictionary<string, Control> rows = new();

    public HandsPanel(IClassService service)
    {
        this.service = service;
        BackColor = Theme.Background;
        page.Controls.Add(MakeLabel("Raised hands", Theme.Text));
        page.Controls.Add(empty);
        Controls.Add(page);

        _ = Handle; // lets messages arrive while the screen is hidden
        service.HandChanged += student => BeginInvoke(() => ShowHand(student));
    }

    void ShowHand(Student student)
    {
        if (!student.HandRaised) { RemoveRow(student.RollNumber); return; }
        if (rows.ContainsKey(student.RollNumber)) return;

        var row = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            BackColor = Theme.Card,
            Padding = new Padding(8),
            Margin = new Padding(3, 0, 3, 8)
        };

        var name = MakeLabel($"{student.Name}, {student.RollNumber}", Theme.Text);
        name.MinimumSize = new Size(350, 0);

        var clear = new Button
        {
            Text = "Clear",
            Size = new Size(100, 40),
            FlatStyle = FlatStyle.Flat,
            BackColor = Theme.Primary,
            ForeColor = Theme.Background,
            Cursor = Cursors.Hand
        };
        clear.FlatAppearance.BorderSize = 0;
        clear.Click += async (s, e) =>
        {
            try
            {
                await service.ClearHand(student.RollNumber);
                RemoveRow(student.RollNumber);
            }
            catch (Exception ex) { MessageBox.Show("Could not clear: " + ex.Message); }
        };

        row.Controls.AddRange(new Control[] { name, MakeLabel("Hand up", Theme.Hand), clear });
        rows[student.RollNumber] = row;
        page.Controls.Add(row);
        empty.Visible = false;
    }

    void RemoveRow(string rollNumber)
    {
        if (rows.Remove(rollNumber, out var row)) row.Dispose();
        empty.Visible = rows.Count == 0;
    }

    static Label MakeLabel(string text, Color color) => new()
    {
        Text = text,
        ForeColor = color,
        AutoSize = true,
        UseMnemonic = false,
        Font = new Font("Segoe UI", 11),
        Margin = new Padding(8)
    };
}