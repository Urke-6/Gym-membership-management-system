using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Teretana.Data;

namespace Gym_membership_management_system
{
    public partial class Pregled_Clanova : Form
    {
        public Pregled_Clanova()
        {
            InitializeComponent();
        }

        private void Pregled_Clanova_Load(object sender, EventArgs e)
        {
            UcitavanjeClanova();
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
        }
    }
}
