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
        public FormDodajClana()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            CBPaketTreninga.Items.AddRange(TipClanarine);
            CBPaketTreninga.SelectedIndex = 0;

            TxtBoxIme.MaxLength = 50;
            TxtBoxPrezime.MaxLength = 50;
            TxtBoxJmbg.MaxLength = 13;
            TxtBoxEmail.MaxLength = 100;
            TxtBoxTelefon.MaxLength = 20;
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
     
        

        
   
