using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Teretana.Data;
using Teretana.Domain;

namespace Gym_membership_management_system
{
    public partial class Izmena_Clanova : Form
    {
        private readonly int ClanId;
        public Izmena_Clanova(int clanId)
        {
            InitializeComponent();
            ClanId = clanId;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            TxtBoxImeIzmena.MaxLength = 50;
            TxtBoxPrezimeIzmena.MaxLength = 50;
            TxtBoxJmbgIzmena.MaxLength = 13;
            TxtBoxEmailIzmena.MaxLength = 100;
            TxtBoxTelefonIzmena.MaxLength = 20;
        }

        private void Izmena_Clanova_Load(object sender, EventArgs e)
        {
            using var db = new TeretanaDbContext();
            var clan = db.Clanovi.Find(ClanId);

            TxtBoxImeIzmena.Text = clan.Ime;
            TxtBoxPrezimeIzmena.Text = clan.Prezime;
            TxtBoxJmbgIzmena.Text = clan.Jmbg;
            TxtBoxEmailIzmena.Text = clan.Email;
            TxtBoxTelefonIzmena.Text = clan.BrojTelefona;

            CBPaketTreningaIzmena.DataSource = Enum.GetValues(typeof(PaketTreninga));
            CBPaketTreningaIzmena.SelectedItem = clan.PaketTreninga;
        }
        private static int BrojMeseci(PaketTreninga paket) => paket switch
        {
            PaketTreninga.JedanMesec => 1,
            PaketTreninga.TriMeseca => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(paket))
        };

        private void BtnIzmenI_Click(object sender, EventArgs e)
        {
            if (CBPaketTreningaIzmena.SelectedItem == null)
            {
                MessageBox.Show("Izaberi paket treninga.");
                return;
            }

            using var db = new TeretanaDbContext();
            var clan = db.Clanovi.Find(ClanId);

            clan.Ime = TxtBoxImeIzmena.Text;
            clan.Prezime = TxtBoxPrezimeIzmena.Text;
            clan.Jmbg = TxtBoxJmbgIzmena.Text;
            clan.Email = TxtBoxEmailIzmena.Text;
            clan.BrojTelefona = TxtBoxTelefonIzmena.Text;
            var noviPaket = (PaketTreninga)CBPaketTreningaIzmena.SelectedItem;
            var MBizmena = MessageBox.Show("Da li ste sigurni da zelite da izmenite podatke?","Izmena potvrda",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (MBizmena != DialogResult.Yes) 
            {
                return;
            }

           


            if (clan.PaketTreninga != noviPaket)
            {
                clan.PaketTreninga = noviPaket;
                clan.DatumIstekaClanarine = clan.DatumUclanjenja.AddMonths(BrojMeseci(noviPaket));
            }

            db.SaveChanges();
            MessageBox.Show("Clan je izmenjen.");

            this.Close();

        }
    }
}
