using static System.Windows.Forms.DataFormats;

namespace Gym_membership_management_system
{
    public partial class FormGMS : Form
    {
        public FormGMS()
        {
            InitializeComponent();
            PbAddUser.Cursor = Cursors.Hand;
            PbIconUserSreach.Cursor = Cursors.Hand;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

        }

        private void PbAddUser_Click(object sender, EventArgs e)
        {
            FormDodajClana formDodajClana = new FormDodajClana();
            this.Hide();
            formDodajClana.FormClosed += (s, args) => this.Show();

            formDodajClana.Show();
        }

        private void PbIconUserSreach_Click(object sender, EventArgs e)
        {
            Pregled_Clanova pregled_clanova = new Pregled_Clanova();
            this.Hide();
            pregled_clanova.FormClosed += (s, args) => this.Show();
            pregled_clanova.Show();
        }

        
    }
}
