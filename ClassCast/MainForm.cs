namespace ClassCast
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            BackColor = ColorTranslator.FromHtml("#312C51");

            foreach (Button b in new[] { btnCreateClass, btnEndClass })
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Size = new Size(250, 60);
                b.Font = new Font("Segoe UI", 15, FontStyle.Bold);
                b.ForeColor = ColorTranslator.FromHtml("#312C51");
                b.Cursor = Cursors.Hand;
            }
            btnCreateClass.BackColor = ColorTranslator.FromHtml("#F0C38E");
            btnEndClass.BackColor = ColorTranslator.FromHtml("#FF5D73");
            btnEndClass.Visible = false;
            btnCreateClass.Anchor = AnchorStyles.Top;
            btnEndClass.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnAnnounce.Width = 250;

            void CenterButton()
            {
                btnCreateClass.Left = (ClientSize.Width - btnCreateClass.Width) / 2;
            }
            Resize += (s, e) => CenterButton();
            CenterButton();

            pnlTop.BackColor = ColorTranslator.FromHtml("#48426D");
            foreach (Button b in new[] { btnAnnounce, quizBtn })
            {
                b.FlatStyle = FlatStyle.Flat;
                b.BackColor = Color.White;
                b.ForeColor = ColorTranslator.FromHtml("#312C51");
                b.Visible = false;
            }

            foreach (Button b in new[] { btnAnnounce, quizBtn, btnEndClass })
            {
                b.Parent = pnlTop;
                b.Size = new Size(180, 40);
                b.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            void PlaceButtons()
            {
                btnEndClass.Location = new Point(pnlTop.Width - 196, 12);
                quizBtn.Location = new Point(pnlTop.Width - 408, 12);
                btnAnnounce.Location = new Point(quizBtn.Left - btnAnnounce.Width - 12, 12);
            }
            pnlTop.Resize += (s, e) => PlaceButtons();
            PlaceButtons();

            lblCode.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblCode.ForeColor = ColorTranslator.FromHtml("#F0C38E");
            lblAddress.Font = new Font("Segoe UI", 14);
            lblAddress.ForeColor = ColorTranslator.FromHtml("#CFCBE8");

            foreach (Label label in new[] { lblCode, lblAddress })
            {
                label.AutoSize = false;
                label.Left = 0;
                label.Width = ClientSize.Width;
                label.Height = 100;
                label.TextAlign = ContentAlignment.MiddleCenter;
                label.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            }

            lblLogo.Text = "CC";
            lblLogo.AutoSize = false;
            lblLogo.Size = new Size(50, 50);
            lblLogo.Location = new Point(16, 12);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.BackColor = ColorTranslator.FromHtml("#F0C38E");
            lblLogo.ForeColor = ColorTranslator.FromHtml("#312C51");
            lblLogo.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            lblTitle.Location = new Point(68, 16);
            lblTitle.ForeColor = ColorTranslator.FromHtml("#F8F6FF");
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);

            lblCount.Text = "Participants: 0/100";
            lblCount.Location = new Point(16, 80);
            lstStudents.Location = new Point(16, 112);
            lstStudents.Size = new Size(260, ClientSize.Height - 128);
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lstStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblCount.Visible = lstStudents.Visible = false;

            // ---------- A3 screens: announcements, hands, quiz ----------
            FakeClassService service = null!;
            AnnouncementsPanel announcements = null!;
            HandsPanel hands = null!;
            QuizPanel quiz = null!;
            UserControl[] screens = Array.Empty<UserControl>();

            // Makes new, empty screens. Used at start and after each class.
            void BuildScreens()
            {
                foreach (var old in screens)
                {
                    Controls.Remove(old);
                    old.Dispose();
                }

                service = new FakeClassService();
                announcements = new AnnouncementsPanel(service) { Visible = false };
                hands = new HandsPanel(service) { Visible = false };
                quiz = new QuizPanel(service) { Visible = false };
                screens = new UserControl[] { announcements, hands, quiz };

                foreach (var screen in screens)
                {
                    Controls.Add(screen);
                    screen.Bounds = new Rectangle(0, pnlTop.Bottom, ClientSize.Width, ClientSize.Height - pnlTop.Bottom);
                    screen.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                }
            }
            BuildScreens();

            btnAnnounce.Text = "Announcement";

            var btnHands = new Button
            {
                Text = "Hands",
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Theme.Background,
                Visible = false
            };
            pnlTop.Controls.Add(btnHands);
            void PlaceHands() => btnHands.Location = new Point(btnAnnounce.Left - 132, 12);
            pnlTop.Resize += (s, e) => PlaceHands();
            PlaceHands();

            void Toggle(UserControl screen)
            {
                bool show = !screen.Visible;
                foreach (var other in screens) other.Visible = false;
                screen.Visible = show;
                screen.BringToFront();
            }

            btnAnnounce.Click += (s, e) => Toggle(announcements);
            quizBtn.Click += (s, e) => Toggle(quiz);
            btnHands.Click += (s, e) =>
            {
                service.RaiseTestHand(); // temporary, for testing only
                Toggle(hands);
            };
            btnCreateClass.Click += (s, e) => btnHands.Visible = true;
            btnEndClass.Click += async (s, e) =>
            {
                btnHands.Visible = false;
                await quiz.CloseCurrent(); // stop the open question first
                BuildScreens();            // throw away the old class's data
            };
        }

        private void btnCreateClass_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            string letters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            string code = "";

            for (int i = 0; i < 6; i++)
            {
                code = code + letters[random.Next(letters.Length)];
            }

            lblCode.Text = "Class code: " + code.Substring(0, 3) + "-" + code.Substring(3);
            btnCreateClass.Text = "Class created!";

            string ip = "not found";

            foreach (var item in System.Net.Dns.GetHostAddresses(System.Net.Dns.GetHostName()))
            {
                if (item.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    ip = item.ToString();
                }
            }

            lblAddress.Text = "Address: http://" + ip + ":5000";
            btnEndClass.Visible = true;
            btnAnnounce.Visible = quizBtn.Visible = true;
            lblCount.Visible = lstStudents.Visible = true;
        }

        private void btnEndClass_Click(object sender, EventArgs e)
        {
            lblCode.Text = "No class yet";
            lblAddress.Text = "No address yet";
            btnEndClass.Visible = false;
            btnCreateClass.Text = "Create Class";
            btnAnnounce.Visible = quizBtn.Visible = false;
            lblCount.Visible = lstStudents.Visible = false;
        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}