using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Teretana.Data;
using Teretana.Domain;

namespace Gym_membership_management_system
{
    public partial class Pregled_Clanova : Form
    {
        public Pregled_Clanova()
        {
            InitializeComponent();
            PbIconNazad.Cursor = Cursors.Hand;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

        }

        private void Pregled_Clanova_Load(object sender, EventArgs e)
        {
            UcitavanjeClanova();
            dgvClanovi.AllowUserToOrderColumns = false;
            dgvClanovi.AllowUserToResizeColumns = false;
            dgvClanovi.AllowUserToResizeRows = false;

        }
        private void UcitavanjeClanova()
        {
            using var db = new TeretanaDbContext();

            dgvClanovi.DataSource = db.Clanovi
                .AsNoTracking()
                .ToList();

            dgvClanovi.ReadOnly = true;
            dgvClanovi.AllowUserToAddRows = false;
            dgvClanovi.AllowUserToDeleteRows = false;
            dgvClanovi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClanovi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClanovi.Columns["Id"].Visible = false;
            dgvClanovi.Columns["Status_Clanarine"].Visible = false;
            dgvClanovi.Columns["Ime"].HeaderText = "Ime";
            dgvClanovi.Columns["Prezime"].HeaderText = "Prezime";
            dgvClanovi.Columns["Jmbg"].HeaderText = "JMBG";
            dgvClanovi.Columns["Email"].HeaderText = "E-mail";
            dgvClanovi.Columns["BrojTelefona"].HeaderText = "Broj telefona";
            dgvClanovi.Columns["PaketTreninga"].HeaderText = "Paket";
            dgvClanovi.Columns["StatusClanarine"].HeaderText = "Status";
            dgvClanovi.Columns["DatumUclanjenja"].HeaderText = "Datum učlanjenja";
            dgvClanovi.Columns["DatumIstekaClanarine"].HeaderText = "Članarina ističe";

        }

        private void PbIconNazad_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvClanovi_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnObrisi_Click(object sender, EventArgs e)
        {
            if (dgvClanovi.CurrentRow == null)
            {
                MessageBox.Show("Niste izabrali clana! Molimo vas izaberite clana za brisanje", "Greska u brisanju", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var clan = (Clan)dgvClanovi.CurrentRow.DataBoundItem;

            var odgovor = MessageBox.Show($"Da li ste sigurni da ocete da izbisete clana {clan.Ime} {clan.Prezime}?", "Potvrda brisanja člana", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (odgovor != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var db = new TeretanaDbContext())
                {
                    var zaBrisanje = db.Clanovi.Find(clan.Id);
                    if (zaBrisanje == null)
                    {
                        Console.WriteLine("Član ne postiji u bazi");
                        return;
                    }
                    db.Clanovi.Remove(zaBrisanje);
                    db.SaveChanges();
                }
                UcitavanjeClanova();
                MessageBox.Show("Član je uspešno obrisan.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri brisanju {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void BtnIzmeniClana_Click(object sender, EventArgs e)
        {
            if (dgvClanovi.CurrentRow == null)
            {
                MessageBox.Show("Niste izabrali clana! Molimo vas izaberite clana za izmenu", "Greska u izmeni", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var clan = (Clan)dgvClanovi.CurrentRow.DataBoundItem;

            Izmena_Clanova izmena_Clanova = new Izmena_Clanova(clan.Id);
            izmena_Clanova.Show();
        }
    }
}
