using static System.Windows.Forms.DataFormats;

namespace Gym_membership_management_system
{
    public partial class FormGMS : Form
    {
        public FormGMS()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }
        private void FormGMS_Load(object sender, EventArgs e)
        {
            PbAddUser.Cursor = Cursors.Hand;
        }
        private void PbAddUser_Click(object sender, EventArgs e)
        {
            FormDodajClana formDodajClana = new FormDodajClana();
            this.Hide();
            formDodajClana.FormClosed += (s, args) => this.Show();

            formDodajClana.Show();
        }
    }
}
