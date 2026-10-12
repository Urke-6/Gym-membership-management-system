namespace Gym_membership_management_system
{
    partial class FormGMS
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGMS));
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            PBPozadina = new PictureBox();
            LblBar = new Label();
            PbIconUserSreach = new PictureBox();
            PbAddUser = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)PBPozadina).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PbIconUserSreach).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PbAddUser).BeginInit();
            SuspendLayout();
            // 
            // PBPozadina
            // 
            PBPozadina.Image = (Image)resources.GetObject("PBPozadina.Image");
            PBPozadina.Location = new Point(-1, 59);
            PBPozadina.Name = "PBPozadina";
            PBPozadina.Size = new Size(1328, 601);
            PBPozadina.SizeMode = PictureBoxSizeMode.StretchImage;
            PBPozadina.TabIndex = 0;
            PBPozadina.TabStop = false;
            // 
            // LblBar
            // 
            LblBar.BackColor = Color.Yellow;
            LblBar.Location = new Point(-1, 0);
            LblBar.Name = "LblBar";
            LblBar.Size = new Size(1328, 69);
            LblBar.TabIndex = 1;
            // 
            // PbIconUserSreach
            // 
            PbIconUserSreach.BackColor = Color.Yellow;
            PbIconUserSreach.Image = (Image)resources.GetObject("PbIconUserSreach.Image");
            PbIconUserSreach.Location = new Point(692, 12);
            PbIconUserSreach.Name = "PbIconUserSreach";
            PbIconUserSreach.Size = new Size(53, 50);
            PbIconUserSreach.SizeMode = PictureBoxSizeMode.StretchImage;
            PbIconUserSreach.TabIndex = 3;
            PbIconUserSreach.TabStop = false;
            PbIconUserSreach.Click += PbIconUserSreach_Click;
            // 
            // PbAddUser
            // 
            PbAddUser.BackColor = Color.Yellow;
            PbAddUser.Image = (Image)resources.GetObject("PbAddUser.Image");
            PbAddUser.Location = new Point(546, 12);
            PbAddUser.Name = "PbAddUser";
            PbAddUser.Size = new Size(53, 50);
            PbAddUser.SizeMode = PictureBoxSizeMode.StretchImage;
            PbAddUser.TabIndex = 4;
            PbAddUser.TabStop = false;
            PbAddUser.Click += PbAddUser_Click;
            // 
            // FormGMS
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1326, 659);
            Controls.Add(PbAddUser);
            Controls.Add(PbIconUserSreach);
            Controls.Add(LblBar);
            Controls.Add(PBPozadina);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormGMS";
            Text = "GMS";
            ((System.ComponentModel.ISupportInitialize)PBPozadina).EndInit();
            ((System.ComponentModel.ISupportInitialize)PbIconUserSreach).EndInit();
            ((System.ComponentModel.ISupportInitialize)PbAddUser).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private PictureBox PBPozadina;
        private Label LblBar;
        private PictureBox PbIconUserSreach;
        private PictureBox PbAddUser;
    }
}
