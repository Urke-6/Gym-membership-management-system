namespace Gym_membership_management_system
{
    partial class Pregled_Clanova
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pregled_Clanova));
            dgvClanovi = new DataGridView();
            PbIconNazad = new PictureBox();
            BtnIzmeniClana = new Button();
            BtnObrisi = new Button();
            BtnProduzi = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClanovi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PbIconNazad).BeginInit();
            SuspendLayout();
            // 
            // dgvClanovi
            // 
            dgvClanovi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClanovi.Location = new Point(0, 66);
            dgvClanovi.Name = "dgvClanovi";
            dgvClanovi.Size = new Size(1328, 492);
            dgvClanovi.TabIndex = 0;
            dgvClanovi.CellClick += dgvClanovi_CellClick;
            // 
            // PbIconNazad
            // 
            PbIconNazad.BackColor = Color.Yellow;
            PbIconNazad.Image = (Image)resources.GetObject("PbIconNazad.Image");
            PbIconNazad.Location = new Point(15, 10);
            PbIconNazad.Name = "PbIconNazad";
            PbIconNazad.Size = new Size(53, 50);
            PbIconNazad.SizeMode = PictureBoxSizeMode.StretchImage;
            PbIconNazad.TabIndex = 24;
            PbIconNazad.TabStop = false;
            PbIconNazad.Click += PbIconNazad_Click;
            // 
            // BtnIzmeniClana
            // 
            BtnIzmeniClana.Location = new Point(421, 583);
            BtnIzmeniClana.Name = "BtnIzmeniClana";
            BtnIzmeniClana.Size = new Size(185, 51);
            BtnIzmeniClana.TabIndex = 25;
            BtnIzmeniClana.Text = "Izmeni";
            BtnIzmeniClana.UseVisualStyleBackColor = true;
            BtnIzmeniClana.Click += BtnIzmeniClana_Click;
            // 
            // BtnObrisi
            // 
            BtnObrisi.Location = new Point(657, 583);
            BtnObrisi.Name = "BtnObrisi";
            BtnObrisi.Size = new Size(185, 51);
            BtnObrisi.TabIndex = 26;
            BtnObrisi.Text = "Obriši";
            BtnObrisi.UseVisualStyleBackColor = true;
            BtnObrisi.Click += BtnObrisi_Click;
            // 
            // BtnProduzi
            // 
            BtnProduzi.Location = new Point(855, 37);
            BtnProduzi.Name = "BtnProduzi";
            BtnProduzi.Size = new Size(75, 23);
            BtnProduzi.TabIndex = 27;
            BtnProduzi.Text = "button1";
            BtnProduzi.UseVisualStyleBackColor = true;
            BtnProduzi.Click += BtnProduzi_Click;
            // 
            // Pregled_Clanova
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1326, 659);
            Controls.Add(BtnProduzi);
            Controls.Add(BtnObrisi);
            Controls.Add(BtnIzmeniClana);
            Controls.Add(PbIconNazad);
            Controls.Add(dgvClanovi);
            Name = "Pregled_Clanova";
            Text = "Form3";
            Load += Pregled_Clanova_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClanovi).EndInit();
            ((System.ComponentModel.ISupportInitialize)PbIconNazad).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvClanovi;
        private PictureBox PbIconNazad;
        private Button BtnIzmeniClana;
        private Button BtnObrisi;
        private Button BtnProduzi;
    }
}