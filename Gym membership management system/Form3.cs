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
        private static readonly Color Zuta = Color.FromArgb(245, 197, 24);
        private static readonly Color Tekst = Color.FromArgb(26, 26, 26);

        private Panel traka;
        private TextBox txtPretraga;
        private List<Clan> _sviClanovi = new();

        public Pregled_Clanova()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "Pregled članova";

            NapraviIzgled();

        }
        private void NapraviIzgled()
        {
            StilizujDugme(BtnProduzi, Zuta, Tekst, false);
            this.Controls.Add(BtnProduzi);
            BtnProduzi.Text = "Produži";


            this.BackColor = Color.FromArgb(245, 246, 248);

           
            var staraTraka = PbIconNazad.Parent;
            traka = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Zuta };
            this.Controls.Add(traka);
            traka.SendToBack();

            traka.Controls.Add(PbIconNazad);
            PbIconNazad.BackColor = Color.Transparent;
            PbIconNazad.Cursor = Cursors.Hand;
            PbIconNazad.Location = new Point(20, (64 - PbIconNazad.Height) / 2);

            traka.Controls.Add(new Label
            {
                Text = "Pregled članova",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Tekst,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(80, 16)
            });

           
            if (staraTraka != this && staraTraka.Controls.Count == 0) staraTraka.Visible = false;
            var stariDonji = BtnObrisi.Parent;

            
            txtPretraga = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Pretraga po imenu ili prezimenu",
                Size = new Size(320, 30)
            };
            txtPretraga.TextChanged += (s, e) => PrikaziClanove();
            this.Controls.Add(txtPretraga);

            
            StilizujDugme(BtnIzmeniClana, Color.White, Tekst, true);
            StilizujDugme(BtnObrisi, Color.FromArgb(179, 38, 30), Color.White, false);
            this.Controls.Add(BtnIzmeniClana);
            this.Controls.Add(BtnObrisi);
            BtnIzmeniClana.Text = "Izmeni";
            BtnObrisi.Text = "Obriši";

            if (stariDonji != this && stariDonji.Controls.Count == 0) stariDonji.Visible = false;

            
            this.Controls.Add(dgvClanovi);
            dgvClanovi.Dock = DockStyle.None;
            StilizujGrid();

            dgvClanovi.CellFormatting += DgvClanovi_CellFormatting;

            this.Load += (s, e) => Rasporedi();
            this.Resize += (s, e) => Rasporedi();

            dgvClanovi.SelectionChanged += (s, e) => OsveziDugmeProduzi();
        }
        private void OsveziDugmeProduzi()
        {
            if (dgvClanovi.CurrentRow?.DataBoundItem is Clan c)
                BtnProduzi.Enabled = !c.JeAktivna;
            else
                BtnProduzi.Enabled = false;
        }

        private void StilizujDugme(Button btn, Color pozadina, Color tekst, bool okvir)
        {
            btn.Size = new Size(110, 38);
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = pozadina;
            btn.ForeColor = tekst;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.FlatAppearance.BorderSize = okvir ? 1 : 0;
            if (okvir) btn.FlatAppearance.BorderColor = Color.FromArgb(201, 206, 211);
        }

        private void StilizujGrid()
        {
            var g = dgvClanovi;
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 44, 48);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 44, 48);
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeight = 42;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowTemplate.Height = 38;
            g.RowHeadersVisible = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(230, 232, 235);
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            g.DefaultCellStyle.ForeColor = Tekst;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 241, 184);
            g.DefaultCellStyle.SelectionForeColor = Tekst;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 241, 184);
        }

        private void Rasporedi()
        {

            const int margina = 32;
            int y = traka.Height + 20;

            txtPretraga.Location = new Point(margina, y + 4);

            BtnObrisi.Location = new Point(this.ClientSize.Width - margina - BtnObrisi.Width, y);
            BtnIzmeniClana.Location = new Point(BtnObrisi.Left - 12 - BtnIzmeniClana.Width, y);

            int gridY = y + 38 + 16;
            dgvClanovi.Location = new Point(margina, gridY);
            dgvClanovi.Size = new Size(this.ClientSize.Width - 2 * margina,
                                       this.ClientSize.Height - gridY - margina);
            BtnProduzi.Location = new Point(BtnIzmeniClana.Left - 12 - BtnProduzi.Width, y);
        }

        private void DgvClanovi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvClanovi.Columns[e.ColumnIndex].Name != "StatusTekst") return;

            bool aktivna = e.Value?.ToString() == "Aktivna";
            e.CellStyle.ForeColor = aktivna ? Color.FromArgb(20, 83, 45) : Color.FromArgb(122, 23, 18);
            e.CellStyle.BackColor = aktivna ? Color.FromArgb(221, 243, 227) : Color.FromArgb(251, 224, 222);
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;
            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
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
            _sviClanovi = db.Clanovi.AsNoTracking().ToList();
            PrikaziClanove();

        }
        private void PrikaziClanove()
        {
            string q = txtPretraga?.Text.Trim() ?? "";

            var lista = string.IsNullOrEmpty(q)
                ? _sviClanovi
                : _sviClanovi.Where(c =>
                    c.Ime.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    c.Prezime.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvClanovi.DataSource = lista;

            dgvClanovi.ReadOnly = true;
            dgvClanovi.AllowUserToAddRows = false;
            dgvClanovi.AllowUserToDeleteRows = false;
            dgvClanovi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClanovi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClanovi.Columns["Id"].Visible = false;
            dgvClanovi.Columns["StatusClanarine"].Visible = false;
            dgvClanovi.Columns["Status_Clanarine"].Visible = false;
            dgvClanovi.Columns["JeAktivna"].Visible = false;
            dgvClanovi.Columns["Ime"].HeaderText = "Ime";
            dgvClanovi.Columns["Prezime"].HeaderText = "Prezime";
            dgvClanovi.Columns["Jmbg"].HeaderText = "JMBG";
            dgvClanovi.Columns["Email"].HeaderText = "E-mail";
            dgvClanovi.Columns["Email"].FillWeight = 160;
            dgvClanovi.Columns["BrojTelefona"].HeaderText = "Broj telefona";
            dgvClanovi.Columns["PaketTreninga"].HeaderText = "Paket";
            dgvClanovi.Columns["StatusTekst"].HeaderText = "Status";
            dgvClanovi.Columns["StatusTekst"].DisplayIndex = dgvClanovi.Columns["PaketTreninga"].DisplayIndex + 1;
            dgvClanovi.Columns["DatumUclanjenja"].HeaderText = "Datum učlanjenja";
            dgvClanovi.Columns["DatumUclanjenja"].DefaultCellStyle.Format = "dd.MM.yyyy.";
            dgvClanovi.Columns["DatumIstekaClanarine"].HeaderText = "Članarina ističe";
            dgvClanovi.Columns["DatumIstekaClanarine"].DefaultCellStyle.Format = "dd.MM.yyyy.";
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
            izmena_Clanova.FormClosed += (s, args) => UcitavanjeClanova();
            izmena_Clanova.Show();
        }

        private void BtnProduzi_Click(object sender, EventArgs e)
        {
            if (dgvClanovi.CurrentRow == null)
            {
                MessageBox.Show("Izaberite člana kome želite da produžite članarinu.",
                    "Produženje članarine", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var izabrani = (Clan)dgvClanovi.CurrentRow.DataBoundItem;

            if(izabrani.JeAktivna)
            {
                MessageBox.Show(
                    $"Članarina člana {izabrani.Ime} {izabrani.Prezime} je još aktivna (ističe {izabrani.DatumIstekaClanarine:dd.MM.yyyy.}). " +
                    "Produženje je moguće tek kad članarina istekne.",
                    "Članarina je aktivna", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int? meseci = IzaberiPaketZaProduzenje(izabrani);
            if (meseci == null) return;

            try
            {
                using var db = new TeretanaDbContext();
                var clan = db.Clanovi.Find(izabrani.Id);
                if (clan == null)
                {
                    MessageBox.Show("Član ne postoji u bazi.", "Greška",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (clan.DatumIstekaClanarine.Date >= DateTime.Today)
                {
                    MessageBox.Show("Članarina je još aktivna, produženje nije moguće.", "Članarina je aktivna",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                clan.DatumIstekaClanarine = DateTime.Today.AddMonths(meseci.Value);
                clan.PaketTreninga = meseci == 3 ? PaketTreninga.TriMeseca : PaketTreninga.JedanMesec;
                clan.StatusClanarine = StatusClanarine.Aktivna;

                db.SaveChanges();

                UcitavanjeClanova();
                MessageBox.Show($"Članarina je produžena do {clan.DatumIstekaClanarine:dd.MM.yyyy.}",
                    "Uspešno");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri produženju: {ex.Message}", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int? IzaberiPaketZaProduzenje(Clan clan)
        {
            using var forma = new Form
            {
                Text = "Produženje članarine",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(340, 190),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };

            var lblNaslov = new Label
            {
                Text = $"{clan.Ime} {clan.Prezime}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 16)
            };

            var rb1 = new RadioButton
            {
                Text = "Jednomesečni paket (1 mesec)",
                AutoSize = true,
                Location = new Point(20, 56),
                Checked = clan.PaketTreninga != PaketTreninga.TriMeseca
            };

            var rb3 = new RadioButton
            {
                Text = "Tromesečni paket (3 meseca)",
                AutoSize = true,
                Location = new Point(20, 86),
                Checked = clan.PaketTreninga == PaketTreninga.TriMeseca
            };

            var btnOk = new Button
            {
                Text = "Produži",
                DialogResult = DialogResult.OK,
                Size = new Size(100, 34),
                Location = new Point(120, 135)
            };
            StilizujDugme(btnOk, Zuta, Tekst, false);
            btnOk.Size = new Size(100, 34);

            var btnOdustani = new Button
            {
                Text = "Odustani",
                DialogResult = DialogResult.Cancel,
                Size = new Size(100, 34),
                Location = new Point(228, 135)
            };
            StilizujDugme(btnOdustani, Color.White, Tekst, true);
            btnOdustani.Size = new Size(100, 34);

            forma.Controls.AddRange(new Control[] { lblNaslov, rb1, rb3, btnOk, btnOdustani });
            forma.AcceptButton = btnOk;
            forma.CancelButton = btnOdustani;

            if (forma.ShowDialog(this) != DialogResult.OK) return null;
            return rb3.Checked ? 3 : 1;
        }
    }
}
