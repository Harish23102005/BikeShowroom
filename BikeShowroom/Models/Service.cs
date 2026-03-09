namespace BikeShowroom.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string ServiceType { get; set; }

        public string BikeId { get; set; }
        public string BikeName { get; set; }
        public string BikeModel { get; set; }
        public decimal ServiceCost { get; set; }
    }
}
