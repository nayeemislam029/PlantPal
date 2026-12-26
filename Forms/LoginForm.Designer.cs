namespace PlantPal.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnClear;
        private LinkLabel llRegister;
        private Label lblError;
        private Label btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnClear = new Button();
            llRegister = new LinkLabel();
            lblError = new Label();
            btnClose = new Label();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(46, 125, 50);
            lblTitle.Location = new Point(90, 30);
            lblTitle.Text = "PlantPal";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(120, 120, 120);
            lblSubtitle.Location = new Point(120, 70);
            lblSubtitle.Text = "Plant Care Reminder";

            // lblUsername
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.Location = new Point(50, 120);
            lblUsername.Text = "Username";

            // txtUsername
            txtUsername.Location = new Point(50, 145);
            txtUsername.Size = new Size(300, 25);
            txtUsername.Font = new Font("Segoe UI", 11F);

            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.Location = new Point(50, 185);
            lblPassword.Text = "Password";

            // txtPassword
            txtPassword.Location = new Point(50, 210);
            txtPassword.Size = new Size(300, 25);
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.PasswordChar = '•';

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(46, 125, 50);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.Location = new Point(50, 260);
            btnLogin.Size = new Size(145, 40);
            btnLogin.Text = "LOGIN";
            btnLogin.Click += BtnLogin_Click;

            // btnClear
            btnClear.BackColor = Color.FromArgb(120, 120, 120);
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClear.Location = new Point(205, 260);
            btnClear.Size = new Size(145, 40);
            btnClear.Text = "CLEAR";
            btnClear.Click += BtnClear_Click;

            // llRegister
            llRegister.AutoSize = true;
            llRegister.Font = new Font("Segoe UI", 10F);
            llRegister.LinkColor = Color.FromArgb(46, 125, 50);
            llRegister.Location = new Point(110, 330);
            llRegister.Text = "Don't have an account? Register";
            llRegister.LinkClicked += LlRegister_LinkClicked;

            // lblError
            lblError.AutoSize = true;
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(50, 310);
            lblError.Text = "";
            lblError.Visible = false;

            // btnClose
            btnClose.AutoSize = true;
            btnClose.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnClose.ForeColor = Color.Gray;
            btnClose.Location = new Point(390, 5);
            btnClose.Text = "✕";
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += BtnClose_Click;

            // Form
            BackColor = Color.White;
            ClientSize = new Size(420, 400);
            Controls.Add(btnClose);
            Controls.Add(lblError);
            Controls.Add(llRegister);
            Controls.Add(btnClear);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - PlantPal";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
