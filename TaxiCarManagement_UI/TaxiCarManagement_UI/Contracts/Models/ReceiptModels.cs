namespace TaxiCarManagement_UI.Contracts.Models
{
    public record CreateReceiptModel
    {
        public Guid DriverId { get; set; }
        public decimal Paid { get; set; }
        public string? Description { get; set; }
    }

}
