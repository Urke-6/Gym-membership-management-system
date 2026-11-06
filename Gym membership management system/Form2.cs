using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Teretana.Data;
using Teretana.Domain;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Gym_membership_management_system
{
    public partial class FormDodajClana : Form
    {
        string[] TipClanarine = { "1 Mesec", "3 Meseci" };

        private static readonly Color Zuta = Color.FromArgb(245, 197, 24);
        private static readonly Color Tekst = Color.FromArgb(26, 26, 26);
        private static readonly Color LabelBoja = Color.FromArgb(74, 80, 87);
        private static readonly Font FontPolja = new Font("Segoe UI", 11);

        private Panel pnlKartica;

        public FormDodajClana()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Dodaj člana";

            CBPaketTreninga.Items.AddRange(TipClanarine);
            CBPaketTreninga.SelectedIndex = 0;

            TxtBoxIme.MaxLength = 50;
            TxtBoxPrezime.MaxLength = 50;
            TxtBoxJmbg.MaxLength = 13;
            TxtBoxEmail.MaxLength = 100;
            TxtBoxTelefon.MaxLength = 20;

            NapraviIzgled();

        }
        private void NapraviIzgled()
        {
            this.BackColor = Color.FromArgb(245, 246, 248);
            this.AcceptButton = BtnDodajKorisnika;

            SakrijStareLabele(this);

            // ZAMENJENO: nova žuta traka umesto PbIconNazad.Parent
            var traka = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Zuta
            };
            this.Controls.Add(traka);

            traka.Controls.Add(PbIconNazad);
            PbIconNazad.BackColor = Color.Transparent;
            PbIconNazad.Cursor = Cursors.Hand;
            PbIconNazad.Location = new Point(20, (64 - PbIconNazad.Height) / 2);

            var lblNaslov = new Label
            {
                Text = "Dodaj člana",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Tekst,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(80, 16)
            };
            traka.Controls.Add(lblNaslov);

            pnlKartica = new Panel
            {
                BackColor = Color.White,
                Size = new Size(440, 470)
            };
            this.Controls.Add(pnlKartica);
            pnlKartica.BringToFront();

            const int levo = 32;
            const int puna = 376;
            const int pola = 180;

            DodajPolje("Ime", TxtBoxIme, levo, 32, pola, 0);
            DodajPolje("Prezime", TxtBoxPrezime, levo + pola + 16, 32, pola, 1);
            DodajPolje("JMBG", TxtBoxJmbg, levo, 102, puna, 2);
            DodajPolje("Email", TxtBoxEmail, levo, 172, puna, 3);
            DodajPolje("Broj telefona", TxtBoxTelefon, levo, 242, puna, 4);

            CBPaketTreninga.DropDownStyle = ComboBoxStyle.DropDownList;
            CBPaketTreninga.FlatStyle = FlatStyle.Flat;
            CBPaketTreninga.BackColor = Color.White;
            CBPaketTreninga.Font = FontPolja;
            DodajLabelu("Paket treninga", levo, 312);
            pnlKartica.Controls.Add(CBPaketTreninga);
            CBPaketTreninga.Location = new Point(levo, 334);
            CBPaketTreninga.Width = puna;
            CBPaketTreninga.TabIndex = 5;

            BtnDodajKorisnika.Parent = null;
            pnlKartica.Controls.Add(BtnDodajKorisnika);
            BtnDodajKorisnika.Text = "Dodaj korisnika";
            BtnDodajKorisnika.Size = new Size(puna, 46);
            BtnDodajKorisnika.Location = new Point(levo, 396);
            BtnDodajKorisnika.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            BtnDodajKorisnika.FlatStyle = FlatStyle.Flat;
            BtnDodajKorisnika.FlatAppearance.BorderSize = 0;
            BtnDodajKorisnika.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 213, 79);
            BtnDodajKorisnika.BackColor = Zuta;
            BtnDodajKorisnika.ForeColor = Tekst;
            BtnDodajKorisnika.Cursor = Cursors.Hand;
            BtnDodajKorisnika.TabIndex = 6;

            this.Load += (s, e) => Centriraj();
            this.Resize += (s, e) => Centriraj();
        }

        private void DodajPolje(string naslov, TextBox txt, int x, int y, int sirina, int tabIndex)
        {
            DodajLabelu(naslov, x, y);
            pnlKartica.Controls.Add(txt);   
            txt.Font = FontPolja;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Location = new Point(x, y + 22);
            txt.Width = sirina;
            txt.TabIndex = tabIndex;
        }

        private void DodajLabelu(string tekst, int x, int y)
        {
            pnlKartica.Controls.Add(new Label
            {
                Text = tekst,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = LabelBoja,
                AutoSize = true,
                Location = new Point(x, y)
            });
        }

        private void SakrijStareLabele(Control roditelj)
        {
            foreach (Control c in roditelj.Controls)
            {
                if (c is Label) c.Visible = false;
                else if (c.HasChildren) SakrijStareLabele(c);
            }
        }

        private void Centriraj()
        {
            pnlKartica.Left = (this.ClientSize.Width - pnlKartica.Width) / 2;
            pnlKartica.Top = 64 + (this.ClientSize.Height - 64 - pnlKartica.Height) / 2;
        }

        private void PbIconNazad_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void BtnDodajKorisnika_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBoxIme.Text) || string.IsNullOrEmpty(TxtBoxPrezime.Text)
                || string.IsNullOrEmpty(TxtBoxJmbg.Text) || string.IsNullOrEmpty(TxtBoxEmail.Text)
                || string.IsNullOrEmpty(TxtBoxTelefon.Text) )
            {

                MessageBox.Show("Moraju sva polja biti popunjena", "Greska", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            PaketTreninga paket;
            if (CBPaketTreninga.SelectedIndex == 0)
            {
                paket = PaketTreninga.JedanMesec;
            }
            else
            {
                paket = PaketTreninga.TriMeseca;
            }
            var danas = DateTime.Today;

            var clan = new Clan
            {
                Ime = TxtBoxIme.Text.Trim(),
                Prezime = TxtBoxPrezime.Text.Trim(),
                Jmbg = TxtBoxJmbg.Text.Trim(),
                Email = TxtBoxEmail.Text.Trim(),
                BrojTelefona = TxtBoxTelefon.Text.Trim(),
                PaketTreninga = paket,
                StatusClanarine = StatusClanarine.Aktivna,
                DatumUclanjenja = danas,
                DatumIstekaClanarine = danas.AddMonths((int)paket)
            };
            using var context = new TeretanaDbContext();
            context.Clanovi.Add(clan);
            context.SaveChanges();

            MessageBox.Show("Član je uspesno dodat", "Član je dodat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
    }
   
}
     
        

        
   
