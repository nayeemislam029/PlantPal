using PlantPal.Database;

namespace PlantPal.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter username and password";
                lblError.Visible = true;
                return;
            }

            var user = DatabaseQueries.AuthenticateUser(username, password);
            if (user == null)
            {
                lblError.Text = "Invalid username or password";
                lblError.Visible = true;
                return;
            }

            if (!user.IsActive)
            {
                lblError.Text = "Account deactivated";
                lblError.Visible = true;
                return;
            }

            DatabaseQueries.UpdateLastLogin(user.UserId);

            this.Hide();
            using (var main = new MainForm(user))
            {
                main.ShowDialog();
            }
            this.Close();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            lblError.Visible = false;
            txtUsername.Focus();
        }

        private void LlRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var reg = new RegisterForm())
                reg.ShowDialog();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Exit?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
                Application.Exit();
        }
    }
}
