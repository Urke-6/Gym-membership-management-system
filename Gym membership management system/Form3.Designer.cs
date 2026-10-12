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
            dgvClanovi = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvClanovi).BeginInit();
            SuspendLayout();
            // 
            // dgvClanovi
            // 
            dgvClanovi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClanovi.Location = new Point(167, 35);
            dgvClanovi.Name = "dgvClanovi";
            dgvClanovi.Size = new Size(917, 492);
            dgvClanovi.TabIndex = 0;
            // 
            // Pregled_Clanova
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 638);
            Controls.Add(dgvClanovi);
            Name = "Pregled_Clanova";
            Text = "Form3";
            Load += Pregled_Clanova_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClanovi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvClanovi;
    }
}