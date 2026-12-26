using PlantPal.Database;
using PlantPal.Models;

namespace PlantPal.Forms
{
    public partial class PlantDetailsForm : Form
    {
        private int userId;
        private Plant? existingPlant;  // null = Add mode, not null = Edit mode
        private bool isEditMode;

        public PlantDetailsForm(int userId, Plant? plant)
        {
            InitializeComponent();
            this.userId = userId;
            this.existingPlant = plant;
            this.isEditMode = plant != null;
        }

        private void PlantDetailsForm_Load(object sender, EventArgs e)
        {
            // populate dropdown
            cmbType.Items.Clear();
            foreach (string t in PlantFactory.GetPlantTypes())
                cmbType.Items.Add(t);
            cmbType.SelectedIndex = 0;

            if (isEditMode && existingPlant != null)
            {
                Text = "Edit Plant";
                lblTitle.Text = "Edit Plant";
                txtName.Text = existingPlant.Name;
                txtSpecies.Text = existingPlant.Species ?? "";
                txtLocation.Text = existingPlant.Location ?? "";
                txtNotes.Text = existingPlant.Notes ?? "";
                dtpPurchase.Value = existingPlant.PurchaseDate;
                dtpWatered.Value = existingPlant.LastWatered;
                cmbType.SelectedItem = existingPlant.GetType().Name;

                btnDelete.Visible = true;
                btnWater.Visible = true;
            }
            else
            {
                Text = "Add Plant";
                lblTitle.Text = "Add New Plant";
                dtpPurchase.Value = DateTime.Today;
                dtpWatered.Value = DateTime.Today;
                btnDelete.Visible = false;
                btnWater.Visible = false;
            }

            cmbType_SelectedIndexChanged(null!, EventArgs.Empty);
        }

        private void CmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbType.SelectedItem == null) return;
            string type = cmbType.SelectedItem.ToString();
            var temp = PlantFactory.Create(type);
            lblInterval.Text = $"Water every {temp.GetWateringInterval()} day(s)";
            lblTip.Text = temp.GetCareTip();
        }

        // CREATE or UPDATE
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required");
                return;
            }

            string plantType = cmbType.SelectedItem?.ToString() ?? "IndoorPlant";
            Plant plant = PlantFactory.Create(plantType);

            plant.UserId = userId;
            plant.Name = txtName.Text.Trim();
            plant.Species = txtSpecies.Text.Trim();
            plant.Location = txtLocation.Text.Trim();
            plant.PurchaseDate = dtpPurchase.Value.Date;
            plant.LastWatered = dtpWatered.Value.Date;
            plant.Notes = txtNotes.Text.Trim();

            try
            {
                if (isEditMode && existingPlant != null)
                {
                    // UPDATE
                    plant.PlantId = existingPlant.PlantId;
                    if (DatabaseQueries.UpdatePlant(plant))
                    {
                        MessageBox.Show("Plant updated!");
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                }
                else
                {
                    // CREATE
                    int newId = DatabaseQueries.AddPlant(plant);
                    MessageBox.Show($"'{plant.Name}' added! Water every {plant.GetWateringInterval()} day(s).");
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        // UPDATE — quick water
        private void BtnWater_Click(object sender, EventArgs e)
        {
            if (existingPlant == null) return;

            existingPlant.LastWatered = DateTime.Today;
            if (DatabaseQueries.UpdatePlant(existingPlant))
            {
                MessageBox.Show("Watered!");
                dtpWatered.Value = DateTime.Today;
            }
        }

        // DELETE
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (existingPlant == null) return;

            if (MessageBox.Show($"Delete '{existingPlant.Name}'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (DatabaseQueries.DeletePlant(existingPlant.PlantId, userId))
            {
                MessageBox.Show("Plant deleted");
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
