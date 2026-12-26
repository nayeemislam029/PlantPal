namespace PlantPal.Models
{
    public static class PlantFactory
    {
        public static Plant Create(string plantType)
        {
            return plantType switch
            {
                "IndoorPlant"  => new IndoorPlant(),
                "OutdoorPlant" => new OutdoorPlant(),
                "Succulent"    => new Succulent(),
                _              => new IndoorPlant()
            };
        }

        public static string[] GetPlantTypes() =>
            new[] { "IndoorPlant", "OutdoorPlant", "Succulent" };

        public static string GetDisplayName(string plantType) =>
            plantType switch
            {
                "IndoorPlant"  => "Indoor",
                "OutdoorPlant" => "Outdoor",
                "Succulent"    => "Succulent",
                _              => plantType
            };
    }
}
