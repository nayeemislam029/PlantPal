namespace PlantPal.Models
{
    public abstract class Plant
    {
        private string name = "Unknown";

        public int PlantId { get; set; }
        public int UserId { get; set; }

        public string Name
        {
            get => name;
            set => name = string.IsNullOrWhiteSpace(value) ? "Unknown Plant" : value.Trim();
        }

        public string Species { get; set; }
        public string Location { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime LastWatered { get; set; }
        public string Notes { get; set; }

        // Abstract — each subclass defines its own
        public abstract int GetWateringInterval();
        public abstract string GetTypeName();
        public abstract string GetCareTip();

        // Business logic — same for all
        public bool NeedsWatering()
            => (DateTime.Today - LastWatered.Date).Days >= GetWateringInterval();

        public int DaysUntilWatering()
            => (LastWatered.Date.AddDays(GetWateringInterval()) - DateTime.Today).Days;

        public string GetStatusText()
        {
            if (NeedsWatering())
            {
                int overdue = -DaysUntilWatering();
                return overdue > 0 ? $"Overdue {overdue} day(s)" : "Water today";
            }
            return $"Next in {DaysUntilWatering()} day(s)";
        }
    }
}
