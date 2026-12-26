namespace PlantPal.Models
{
    public class OutdoorPlant : Plant
    {
        public override int GetWateringInterval() => 2;
        public override string GetTypeName() => "Outdoor";
        public override string GetCareTip() =>
            "Needs full sunlight. Check soil daily in summer.";
    }
}
