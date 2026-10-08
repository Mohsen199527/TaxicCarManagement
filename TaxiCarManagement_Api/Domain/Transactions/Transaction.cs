using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TaxiCarManagement_Api.Domain
{
    public class Transaction
        : AggregateRoot
    {
        public Guid DriverId { get; set; }
        public decimal Debitor { get; set; }
        public decimal Creditor { get; set; }
        public TransactionTypes TransactionType { get; set; }
        public Driver? Driver { get; set; }

        public static Transaction Create(Guid driverId, decimal debitor, decimal creditor, TransactionTypes transactionType)
            => new Transaction()
            {
                CreateDate = DateTime.UtcNow,
                DriverId = driverId,
                Debitor = debitor,
                Creditor = creditor,
                TransactionType = transactionType
            };
    }
}
