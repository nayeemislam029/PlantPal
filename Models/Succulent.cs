namespace PlantPal.Models
{
    public class Succulent : Plant
    {
        public override int GetWateringInterval() => 10;
        public override string GetTypeName() => "Succulent";
        public override string GetCareTip() =>
            "Water only when soil is completely dry. Use terracotta pot.";
    }
}
