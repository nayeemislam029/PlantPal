using PlantPal.Database;
using PlantPal.Models;

namespace PlantPal.Forms
{
    public partial class MainForm : Form
    {
        private UserInfo currentUser;

        public MainForm(UserInfo user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {currentUser.Username} ({currentUser.Role})";
            LoadPlants();
        }

        private void LoadPlants()
        {
            lvPlants.Items.Clear();
            var plants = DatabaseQueries.GetPlantsByUser(currentUser.UserId);

            foreach (var plant in plants)
            {
                var item = new ListViewItem(plant.Name);
                item.SubItems.Add(plant.GetTypeName());
                item.SubItems.Add(plant.Species ?? "-");
                item.SubItems.Add(plant.LastWatered.ToString("yyyy-MM-dd"));
                item.SubItems.Add(plant.GetStatusText());

                if (plant.NeedsWatering())
                {
                    int overdue = -plant.DaysUntilWatering();
                    item.ForeColor = overdue > 0 ? Color.Red : Color.Orange;
                }
                else
                    item.ForeColor = Color.FromArgb(46, 125, 50);

                item.Tag = plant;
                lvPlants.Items.Add(item);
            }

            lblCount.Text = $"Total Plants: {plants.Count}";
            btnDetails.Enabled = lvPlants.SelectedItems.Count > 0;
        }

        private void LvPlants_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnDetails.Enabled = lvPlants.SelectedItems.Count > 0;
        }

        // CREATE - Add new plant
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var details = new PlantDetailsForm(currentUser.UserId, null))
            {
                if (details.ShowDialog() == DialogResult.OK)
                {
                    LoadPlants();
                }
            }
        }

        // READ + navigate to details (which has UPDATE + DELETE)
        private void BtnDetails_Click(object sender, EventArgs e)
        {
            if (lvPlants.SelectedItems.Count == 0) return;
            var plant = (Plant)lvPlants.SelectedItems[0].Tag;

            using (var details = new PlantDetailsForm(currentUser.UserId, plant))
            {
                details.ShowDialog();
                LoadPlants();
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadPlants();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Logout?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
