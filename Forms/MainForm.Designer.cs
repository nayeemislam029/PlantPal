namespace PlantPal.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblWelcome;
        private Label lblCount;
        private ListView lvPlants;
        private Button btnAdd, btnDetails, btnRefresh, btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            lblCount = new Label();
            lvPlants = new ListView();
            btnAdd = new Button();
            btnDetails = new Button();
            btnRefresh = new Button();
            btnLogout = new Button();
            SuspendLayout();

            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(46, 125, 50);
            lblWelcome.Location = new Point(20, 15);
            lblWelcome.Text = "Welcome";

            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCount.ForeColor = Color.FromArgb(120, 120, 120);
            lblCount.Location = new Point(20, 55);
            lblCount.Text = "Total Plants: 0";

            lvPlants.View = View.Details;
            lvPlants.FullRowSelect = true;
            lvPlants.GridLines = true;
            lvPlants.Font = new Font("Segoe UI", 10F);
            lvPlants.Location = new Point(20, 90);
            lvPlants.Size = new Size(740, 320);
            lvPlants.Columns.Add("Name", 160);
            lvPlants.Columns.Add("Type", 100);
            lvPlants.Columns.Add("Species", 130);
            lvPlants.Columns.Add("Last Watered", 130);
            lvPlants.Columns.Add("Status", 180);
            lvPlants.SelectedIndexChanged += LvPlants_SelectedIndexChanged;

            btnAdd.BackColor = Color.FromArgb(46, 125, 50);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.Location = new Point(20, 430);
            btnAdd.Size = new Size(140, 40);
            btnAdd.Text = "+ Add Plant";
            btnAdd.Click += BtnAdd_Click;

            btnDetails.BackColor = Color.FromArgb(33, 150, 243);
            btnDetails.ForeColor = Color.White;
            btnDetails.FlatStyle = FlatStyle.Flat;
            btnDetails.FlatAppearance.BorderSize = 0;
            btnDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDetails.Location = new Point(170, 430);
            btnDetails.Size = new Size(160, 40);
            btnDetails.Text = "View / Edit Details";
            btnDetails.Enabled = false;
            btnDetails.Click += BtnDetails_Click;

            btnRefresh.BackColor = Color.FromArgb(120, 120, 120);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.Location = new Point(340, 430);
            btnRefresh.Size = new Size(120, 40);
            btnRefresh.Text = "Refresh";
            btnRefresh.Click += BtnRefresh_Click;

            btnLogout.BackColor = Color.FromArgb(220, 60, 60);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.Location = new Point(640, 430);
            btnLogout.Size = new Size(120, 40);
            btnLogout.Text = "Logout";
            btnLogout.Click += BtnLogout_Click;

            BackColor = Color.White;
            ClientSize = new Size(780, 490);
            Controls.Add(btnLogout);
            Controls.Add(btnRefresh);
            Controls.Add(btnDetails);
            Controls.Add(btnAdd);
            Controls.Add(lvPlants);
            Controls.Add(lblCount);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PlantPal - Dashboard";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
