namespace TaxiCarManagement_Api.Domain
{
    public class Receipt
        : AggregateRoot
    {
        public Guid DriverId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }

        public Driver? Driver { get; set; }

        public static Receipt Create(Guid driverId, decimal amount, string? description)
            => new Receipt
            {
                CreateDate = DateTime.UtcNow,
                DriverId = driverId,
                Amount = amount,
                Description = description
            };
    }
}
