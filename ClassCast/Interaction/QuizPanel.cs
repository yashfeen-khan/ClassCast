using ClassCast.Shared.Models.Class;

namespace ClassCast;

public class QuizPanel : UserControl
{
    readonly IClassService service;
    readonly TextBox questionBox = MakeBox();
    readonly TextBox[] optionBoxes = new TextBox[4];
    readonly RadioButton[] correct = new RadioButton[4];
    readonly Label error = MakeLabel("", Theme.Stop);
    readonly Button publish = MakeButton("Publish", Theme.Primary);
    readonly Button close = MakeButton("Close question", Theme.Stop);
    readonly FlowLayoutPanel editor = MakeColumn();
    readonly FlowLayoutPanel results = MakeColumn();
    Question? current;

    public QuizPanel(IClassService service)
    {
        this.service = service;
        BackColor = Theme.Background;

        editor.Controls.Add(MakeLabel("Question", Theme.Text));
        editor.Controls.Add(questionBox);
        editor.Controls.Add(MakeLabel("Options (fill at least 2)", Theme.Text));
        for (int i = 0; i < 4; i++)
        {
            optionBoxes[i] = MakeBox();
            editor.Controls.Add(optionBoxes[i]);
        }

        // Radio buttons in the same box: only one can be ticked.
        editor.Controls.Add(MakeLabel("Correct option", Theme.Text));
        var choices = new FlowLayoutPanel { AutoSize = true };
        for (int i = 0; i < 4; i++)
        {
            correct[i] = new RadioButton { Text = "Option " + (i + 1), AutoSize = true, ForeColor = Theme.Text };
            choices.Controls.Add(correct[i]);
        }
        editor.Controls.Add(choices);

        close.Enabled = false;
        publish.Click += async (s, e) => await Publish();
        close.Click += async (s, e) => await CloseCurrent();
        var buttons = new FlowLayoutPanel { AutoSize = true };
        buttons.Controls.AddRange(new Control[] { publish, close });

        var page = MakeColumn();
        page.AutoSize = false;
        page.Dock = DockStyle.Fill;
        page.AutoScroll = true;
        page.Padding = new Padding(24);
        page.Controls.AddRange(new Control[] { editor, error, buttons, results });
        Controls.Add(page);

        _ = Handle; // lets results arrive while the screen is hidden
        service.ResultsChanged += counts => BeginInvoke(() => ShowResults(counts));
    }

    async Task Publish()
    {
        var options = new List<string>();
        int answer = -1;
        for (int i = 0; i < 4; i++)
        {
            string text = optionBoxes[i].Text.Trim();
            if (text == "") continue; // skip empty boxes
            if (correct[i].Checked) answer = options.Count;
            options.Add(text);
        }

        if (questionBox.Text.Trim() == "") { error.Text = "Type a question."; return; }
        if (options.Count < 2) { error.Text = "Add at least two options."; return; }
        if (answer < 0) { error.Text = "Tick a correct option that is not empty."; return; }

        var question = new Question
        {
            Text = questionBox.Text.Trim(),
            Options = options,
            CorrectIndex = answer,
            IsOpen = true
        };

        publish.Enabled = false;
        try
        {
            await service.PublishQuestion(question);
            current = question;
            editor.Enabled = false;
            close.Enabled = true;
            error.Text = "";
            ShowResults(new int[options.Count]);

            // Empty the form for the next question.
            questionBox.Clear();
            foreach (var box in optionBoxes) box.Clear();
            foreach (var radio in correct) radio.Checked = false;
        }
        catch (Exception ex) { publish.Enabled = true; error.Text = "Not published: " + ex.Message; }
    }

    // Public so MainForm can also close the question when the class ends.
    public async Task CloseCurrent()
    {
        if (current == null || !current.IsOpen) return;
        try
        {
            await service.CloseQuestion();
            current.IsOpen = false;
            editor.Enabled = publish.Enabled = true;
            close.Enabled = false;
        }
        catch (Exception ex) { error.Text = "Not closed: " + ex.Message; }
    }

    void ShowResults(int[] counts)
    {
        if (current == null || counts.Length != current.Options.Count) return;

        results.Controls.Clear();
        results.Controls.Add(MakeLabel($"{current.Text} ({counts.Sum()} answers)", Theme.Text));
        for (int i = 0; i < counts.Length; i++)
        {
            bool right = i == current.CorrectIndex;
            string mark = right ? " (correct)" : "";
            results.Controls.Add(MakeLabel($"{current.Options[i]}: {counts[i]}{mark}",
                right ? Theme.Live : Theme.TextSecondary));
        }
    }

    static FlowLayoutPanel MakeColumn() => new()
    {
        AutoSize = true,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false
    };

    static TextBox MakeBox() => new()
    {
        Width = 600,
        MaxLength = 300,
        Font = new Font("Segoe UI", 12),
        BackColor = Theme.Background,
        ForeColor = Theme.Text,
        BorderStyle = BorderStyle.FixedSingle
    };

    static Label MakeLabel(string text, Color color) => new()
    {
        Text = text,
        ForeColor = color,
        AutoSize = true,
        UseMnemonic = false,
        MaximumSize = new Size(600, 0),
        Font = new Font("Segoe UI", 11)
    };

    static Button MakeButton(string text, Color color) => new()
    {
        Text = text,
        Size = new Size(180, 40),
        FlatStyle = FlatStyle.Flat,
        BackColor = color,
        ForeColor = Theme.Background,
        Cursor = Cursors.Hand
    };
}