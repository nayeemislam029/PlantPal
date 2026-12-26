namespace PlantPal.Forms
{
    partial class PlantDetailsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblName, lblSpecies, lblType, lblLocation;
        private Label lblPurchase, lblWatered, lblNotes;
        private Label lblInterval, lblTip;
        private TextBox txtName, txtSpecies, txtLocation, txtNotes;
        private ComboBox cmbType;
        private DateTimePicker dtpPurchase, dtpWatered;
        private Button btnSave, btnDelete, btnWater, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblSpecies = new Label();
            txtSpecies = new TextBox();
            lblType = new Label();
            cmbType = new ComboBox();
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblPurchase = new Label();
            dtpPurchase = new DateTimePicker();
            lblWatered = new Label();
            dtpWatered = new DateTimePicker();
            lblNotes = new Label();
            txtNotes = new TextBox();
            lblInterval = new Label();
            lblTip = new Label();
            btnSave = new Button();
            btnDelete = new Button();
            btnWater = new Button();
            btnCancel = new Button();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(46, 125, 50);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Text = "Add New Plant";

            // Name
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblName.Location = new Point(20, 60);
            lblName.Text = "Name *";

            txtName.Location = new Point(20, 80);
            txtName.Size = new Size(200, 22);
            txtName.Font = new Font("Segoe UI", 10F);

            // Species
            lblSpecies.AutoSize = true;
            lblSpecies.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSpecies.Location = new Point(240, 60);
            lblSpecies.Text = "Species";

            txtSpecies.Location = new Point(240, 80);
            txtSpecies.Size = new Size(200, 22);
            txtSpecies.Font = new Font("Segoe UI", 10F);

            // Type
            lblType.AutoSize = true;
            lblType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblType.Location = new Point(20, 115);
            lblType.Text = "Type";

            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Location = new Point(20, 135);
            cmbType.Size = new Size(200, 25);
            cmbType.Font = new Font("Segoe UI", 10F);
            cmbType.SelectedIndexChanged += CmbType_SelectedIndexChanged;

            // Location
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLocation.Location = new Point(240, 115);
            lblLocation.Text = "Location";

            txtLocation.Location = new Point(240, 135);
            txtLocation.Size = new Size(200, 22);
            txtLocation.Font = new Font("Segoe UI", 10F);

            // Purchase date
            lblPurchase.AutoSize = true;
            lblPurchase.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPurchase.Location = new Point(20, 175);
            lblPurchase.Text = "Purchase Date";

            dtpPurchase.Format = DateTimePickerFormat.Short;
            dtpPurchase.Location = new Point(20, 195);
            dtpPurchase.Size = new Size(200, 25);

            // Last watered
            lblWatered.AutoSize = true;
            lblWatered.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblWatered.Location = new Point(240, 175);
            lblWatered.Text = "Last Watered";

            dtpWatered.Format = DateTimePickerFormat.Short;
            dtpWatered.Location = new Point(240, 195);
            dtpWatered.Size = new Size(200, 25);

            // Interval info
            lblInterval.AutoSize = true;
            lblInterval.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInterval.ForeColor = Color.FromArgb(33, 150, 243);
            lblInterval.Location = new Point(20, 235);
            lblInterval.Text = "Water every X days";

            // Tip
            lblTip.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblTip.ForeColor = Color.FromArgb(120, 120, 120);
            lblTip.Location = new Point(20, 260);
            lblTip.Size = new Size(420, 40);
            lblTip.Text = "Care tip will appear here";

            // Notes
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNotes.Location = new Point(20, 305);
            lblNotes.Text = "Notes";

            txtNotes.Location = new Point(20, 325);
            txtNotes.Size = new Size(420, 60);
            txtNotes.Multiline = true;
            txtNotes.Font = new Font("Segoe UI", 10F);

            // Buttons
            btnSave.BackColor = Color.FromArgb(46, 125, 50);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.Location = new Point(20, 405);
            btnSave.Size = new Size(120, 40);
            btnSave.Text = "SAVE";
            btnSave.Click += BtnSave_Click;

            btnWater.BackColor = Color.FromArgb(33, 150, 243);
            btnWater.ForeColor = Color.White;
            btnWater.FlatStyle = FlatStyle.Flat;
            btnWater.FlatAppearance.BorderSize = 0;
            btnWater.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnWater.Location = new Point(150, 405);
            btnWater.Size = new Size(120, 40);
            btnWater.Text = "💧 Water Now";
            btnWater.Visible = false;
            btnWater.Click += BtnWater_Click;

            btnDelete.BackColor = Color.FromArgb(220, 60, 60);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.Location = new Point(280, 405);
            btnDelete.Size = new Size(120, 40);
            btnDelete.Text = "DELETE";
            btnDelete.Visible = false;
            btnDelete.Click += BtnDelete_Click;

            btnCancel.BackColor = Color.FromArgb(120, 120, 120);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.Location = new Point(410, 405);
            btnCancel.Size = new Size(100, 40);
            btnCancel.Text = "Cancel";
            btnCancel.Click += BtnCancel_Click;

            BackColor = Color.White;
            ClientSize = new Size(540, 465);
            Controls.Add(btnCancel);
            Controls.Add(btnDelete);
            Controls.Add(btnWater);
            Controls.Add(btnSave);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(lblTip);
            Controls.Add(lblInterval);
            Controls.Add(dtpWatered);
            Controls.Add(lblWatered);
            Controls.Add(dtpPurchase);
            Controls.Add(lblPurchase);
            Controls.Add(txtLocation);
            Controls.Add(lblLocation);
            Controls.Add(cmbType);
            Controls.Add(lblType);
            Controls.Add(txtSpecies);
            Controls.Add(lblSpecies);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PlantDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Plant Details";
            Load += PlantDetailsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
