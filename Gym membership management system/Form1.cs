using static System.Windows.Forms.DataFormats;

namespace Gym_membership_management_system
{

    public partial class FormGMS : Form
    {
        private static readonly Color Zuta = Color.FromArgb(245, 197, 24);
        private static readonly Color Tamna = Color.FromArgb(31, 35, 38);
        private static readonly Color Tekst = Color.FromArgb(26, 26, 26);

        private Panel pnlCentar;


        public FormGMS()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "GMS";

            NapraviIzgled();

        }
        private void NapraviIzgled()
        {
            this.BackColor = Tamna;
            this.BackgroundImage = null;

            // stare ikonice vise ne trebaju (ostaju zbog designera)
            PbAddUser.Visible = false;
            PbIconUserSreach.Visible = false;

            // zuta traka gore
            var traka = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Zuta };
            var lblGms = new Label
            {
                Text = "GMS",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Tekst,
                AutoSize = true,
                Location = new Point(32, 16)
            };
            traka.Controls.Add(lblGms);
            this.Controls.Add(traka);

            // centralni deo
            pnlCentar = new Panel { Size = new Size(560, 300), BackColor = Color.Transparent };

            var lblNaslov = new Label
            {
                Text = "Upravljanje članarinama",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(560, 60),
                Location = new Point(0, 0)
            };
            var lblPodnaslov = new Label
            {
                Text = "Evidencija članova, paketa i isteka članarina.",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(201, 206, 211),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(560, 30),
                Location = new Point(0, 62)
            };

            var btnDodaj = NapraviDugme("Dodaj člana", true, new Point(10, 140));
            var btnPregled = NapraviDugme("Pregled članova", false, new Point(290, 140));
            btnDodaj.Click += PbAddUser_Click;
            btnPregled.Click += PbIconUserSreach_Click;

            pnlCentar.Controls.AddRange(new Control[] { lblNaslov, lblPodnaslov, btnDodaj, btnPregled });
            this.Controls.Add(pnlCentar);
            pnlCentar.BringToFront();

            this.Resize += (s, e) => Centriraj();
            this.Load += (s, e) => Centriraj();
        }

        private Button NapraviDugme(string tekst, bool popunjeno, Point lokacija)
        {
            var btn = new Button
            {
                Text = tekst,
                Size = new Size(260, 130),
                Location = lokacija,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            if (popunjeno)
            {
                btn.BackColor = Zuta;
                btn.ForeColor = Tekst;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 213, 79);
            }
            else
            {
                btn.BackColor = Tamna;
                btn.ForeColor = Zuta;
                btn.FlatAppearance.BorderSize = 2;
                btn.FlatAppearance.BorderColor = Zuta;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 55, 60);
            }
            return btn;
        }

        private void Centriraj()
        {
            pnlCentar.Left = (this.ClientSize.Width - pnlCentar.Width) / 2;
            pnlCentar.Top = (this.ClientSize.Height - pnlCentar.Height) / 2 + 20;
        }



        private void PbAddUser_Click(object sender, EventArgs e)
        {
            FormDodajClana formDodajClana = new FormDodajClana();
            this.Hide();
            formDodajClana.FormClosed += (s, args) => this.Show();

            formDodajClana.Show();
        }

        private void PbIconUserSreach_Click(object sender, EventArgs e)
        {
            Pregled_Clanova pregled_clanova = new Pregled_Clanova();
            this.Hide();
            pregled_clanova.FormClosed += (s, args) => this.Show();
            pregled_clanova.Show();
        }

        
    }
}
