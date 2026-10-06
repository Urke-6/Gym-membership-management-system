using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Gym_membership_management_system
{
    public partial class FormDodajClana : Form
    {
        string[] TipClanarine = { "1 Mesec", "3 Meseci" };
        public FormDodajClana()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            PbIconNazad.Cursor = Cursors.Hand;
            CBPaketTreninga.Items.AddRange(TipClanarine);
            CBPaketTreninga.SelectedIndex = 0;

        }
        private void PbIconNazad_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void BtnDodajKorisnika_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtBoxIme.Text) || string.IsNullOrEmpty(TxtBoxPrezime.Text)
                || string.IsNullOrEmpty(TxtBoxJmbg.Text) || string.IsNullOrEmpty(TxtBoxEmail.Text)
                || string.IsNullOrEmpty(TxtBoxTelefon.Text) || CBPaketTreninga ==null ) 
            {

                MessageBox.Show("Moraju sva polja biti popunjena","Greska", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }
        }
    }
}
