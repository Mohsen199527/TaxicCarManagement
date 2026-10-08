namespace TaxiCarManagement_Api.Domain
{
    public class Car
        : AggregateRoot
    {
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
        public int EnginCapacity { get; set; }

        public static Car Create(string brand, string model, int year, int enginCapacity)
        {
            return new Car
            {
                Brand = brand,
                Model = model,
                Year = year,
                EnginCapacity = enginCapacity,
            };
        }
    }
}
