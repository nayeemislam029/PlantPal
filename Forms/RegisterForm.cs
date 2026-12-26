using PlantPal.Database;

namespace PlantPal.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrEmpty(username) || username.Length < 3)
            { ShowError("Username must be at least 3 characters"); return; }

            if (string.IsNullOrEmpty(password) || password.Length < 6)
            { ShowError("Password must be at least 6 characters"); return; }

            if (password != confirm)
            { ShowError("Passwords do not match"); return; }

            if (DatabaseQueries.UsernameExists(username))
            { ShowError("Username already exists"); return; }

            if (DatabaseQueries.RegisterUser(username, email, password))
            {
                MessageBox.Show("Account created! You can now login.");
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                ShowError("Registration failed. Try another username.");
            }
        }

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirm.Text = "";
            lblError.Visible = false;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
