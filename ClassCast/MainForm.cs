namespace ClassCast
{
    public partial class MainForm : Form
    {
        private Action showLive = () => { };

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
                if (btnCreateClass.Parent != this)
                    return;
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
            lblCount.Location = new Point(10, 80);
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lstStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lblCount.Visible = lstStudents.Visible = false;

            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 72, BackColor = pnlTop.BackColor, Visible = false };
            var pnlScreen = new Panel { Location = new Point(292, 80), Size = new Size(ClientSize.Width - 308, ClientSize.Height - 168), BackColor = ColorTranslator.FromHtml("#221E3A"), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Visible = false };
            var btnShare = new Button { Text = "Share Screen", Location = new Point(16, 16), Size = new Size(180, 40), FlatStyle = FlatStyle.Flat, BackColor = ColorTranslator.FromHtml("#8FD9B6") };
            pnlBottom.Controls.Add(btnShare);
            Controls.Add(pnlScreen);
            Controls.Add(pnlBottom);
            lstStudents.Height = ClientSize.Height - 200;

            var pnlSide = new Panel { Location = new Point(0, pnlTop.Height), Size = new Size(276, ClientSize.Height - pnlTop.Height - pnlBottom.Height), BackColor = pnlTop.BackColor, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left, Visible = false };
            Controls.Add(pnlSide);

            lblCount.Parent = lstStudents.Parent = pnlSide;
            lblCount.Location = new Point(12, 16);
            lblCount.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblCount.ForeColor = ColorTranslator.FromHtml("#F0C38E");

            lstStudents.Location = new Point(12, 56);
            lstStudents.Size = new Size(260, pnlSide.Height - 68);
            lstStudents.BackColor = ColorTranslator.FromHtml("#312C51");
            lstStudents.ForeColor = ColorTranslator.FromHtml("#F8F6FF");
            lstStudents.Font = new Font("Segoe UI", 11);
            //lstStudents.BorderStyle = BorderStyle.None;
            lstStudents.BorderStyle = BorderStyle.FixedSingle;
            lstStudents.HorizontalScrollbar = true;

            var oldCode = lblCode.Bounds;
            var oldAddress = lblAddress.Bounds;
            var oldButton = btnCreateClass.Location;

            //temp:
            var btnTestJoin = new Button { Text = "Test Join", Location = new Point(220, 12), Size = new Size(120, 40), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Visible = false };
            pnlTop.Controls.Add(btnTestJoin);
            btnTestJoin.Click += (s, e) =>
            {
                int number = lstStudents.Items.Count + 1;
                StudentJoined("Student " + number, "REG-" + number);
            };
            btnCreateClass.Click += (s, e) => btnTestJoin.Visible = true;

            showLive = () =>
            {
                if (lblCode.Parent == pnlBottom) return;
                btnAnnounce.Visible = quizBtn.Visible = true;
                lblCount.Visible = lstStudents.Visible = true;
                pnlBottom.Visible = pnlScreen.Visible = pnlSide.Visible = true;
                lblCode.Parent = lblAddress.Parent = btnCreateClass.Parent = pnlBottom;
                lblCode.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblAddress.Font = new Font("Segoe UI", 11);
                btnCreateClass.Location = new Point(pnlBottom.Width - btnCreateClass.Width - 16, 6);
                btnCreateClass.Anchor = AnchorStyles.Top | AnchorStyles.Right;

                int width = btnCreateClass.Left - 226;
                lblCode.Bounds = new Rectangle(210, 0, width, 40);
                lblAddress.Bounds = new Rectangle(210, 40, width, 30);
                lblCode.Anchor = lblAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            };

            btnEndClass.Click += (s, e) =>
            {
                btnTestJoin.Visible = false;
                lblCode.Parent = lblAddress.Parent = btnCreateClass.Parent = this;
                pnlBottom.Visible = pnlScreen.Visible = pnlSide.Visible = false;
                lblCode.Font = new Font("Segoe UI", 28, FontStyle.Bold);
                lblAddress.Font = new Font("Segoe UI", 14);
                lblCode.Bounds = new Rectangle(0, oldCode.Y, ClientSize.Width, oldCode.Height);
                lblAddress.Bounds = new Rectangle(0, oldAddress.Y, ClientSize.Width, oldAddress.Height);
                lblCode.Anchor = lblAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                btnCreateClass.Anchor = AnchorStyles.Top;
                btnCreateClass.Location = new Point((ClientSize.Width - btnCreateClass.Width) / 2, oldButton.Y);
                btnCreateClass.Text = "Create Class";
            };
        }

        private bool StudentJoined(string name, string regNo)
        {
            if (lstStudents.Items.Count >= 100) return false; 

            lstStudents.Items.Add(name + " (" + regNo + ")");
            lblCount.Text = "Participants: " + lstStudents.Items.Count + "/100";
            showLive();
            return true;
        }

        private void BtnCreateClass_Click(object sender, EventArgs e)
        {
            
            if (btnEndClass.Visible) return;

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
        }

        private void BtnEndClass_Click(object sender, EventArgs e)
        {
            lblCode.Text = "No class yet";
            lblAddress.Text = "No address yet";
            btnEndClass.Visible = false;
            btnCreateClass.Text = "Create Class";
            btnAnnounce.Visible = quizBtn.Visible = false;
            lblCount.Visible = lstStudents.Visible = false;
            lstStudents.Items.Clear();
            lblCount.Text = "Participants: 0/100";
        }

        private void LblAddress_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }
    }
}