namespace PlantPal.Models
{
    public class IndoorPlant : Plant
    {
        public override int GetWateringInterval() => 3;
        public override string GetTypeName() => "Indoor";
        public override string GetCareTip() =>
            "Keep in bright, indirect sunlight. Avoid overwatering.";
    }
}
