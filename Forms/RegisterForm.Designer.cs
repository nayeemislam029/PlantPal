namespace PlantPal.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblUsername, lblEmail, lblPassword, lblConfirm;
        private TextBox txtUsername, txtEmail, txtPassword, txtConfirm;
        private Button btnRegister, btnClear;
        private Label lblError;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirm = new Label();
            txtConfirm = new TextBox();
            btnRegister = new Button();
            btnClear = new Button();
            lblError = new Label();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(46, 125, 50);
            lblTitle.Location = new Point(60, 20);
            lblTitle.Text = "Create Account";

            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.Location = new Point(50, 80);
            lblUsername.Text = "Username";

            txtUsername.Location = new Point(50, 105);
            txtUsername.Size = new Size(320, 25);
            txtUsername.Font = new Font("Segoe UI", 11F);

            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmail.Location = new Point(50, 140);
            lblEmail.Text = "Email";

            txtEmail.Location = new Point(50, 165);
            txtEmail.Size = new Size(320, 25);
            txtEmail.Font = new Font("Segoe UI", 11F);

            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.Location = new Point(50, 200);
            lblPassword.Text = "Password";

            txtPassword.Location = new Point(50, 225);
            txtPassword.Size = new Size(320, 25);
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.PasswordChar = '•';

            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConfirm.Location = new Point(50, 260);
            lblConfirm.Text = "Confirm Password";

            txtConfirm.Location = new Point(50, 285);
            txtConfirm.Size = new Size(320, 25);
            txtConfirm.Font = new Font("Segoe UI", 11F);
            txtConfirm.PasswordChar = '•';

            btnRegister.BackColor = Color.FromArgb(46, 125, 50);
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegister.Location = new Point(50, 340);
            btnRegister.Size = new Size(155, 40);
            btnRegister.Text = "REGISTER";
            btnRegister.Click += BtnRegister_Click;

            btnClear.BackColor = Color.FromArgb(120, 120, 120);
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClear.Location = new Point(215, 340);
            btnClear.Size = new Size(155, 40);
            btnClear.Text = "CLEAR";
            btnClear.Click += BtnClear_Click;

            lblError.AutoSize = true;
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(50, 390);
            lblError.Visible = false;

            BackColor = Color.White;
            ClientSize = new Size(420, 440);
            Controls.Add(lblError);
            Controls.Add(btnClear);
            Controls.Add(btnRegister);
            Controls.Add(txtConfirm);
            Controls.Add(lblConfirm);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Register - PlantPal";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
