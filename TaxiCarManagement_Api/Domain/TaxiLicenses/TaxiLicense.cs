namespace TaxiCarManagement_Api.Domain
{
    public class TaxiLicense
        : AggregateRoot
    {
        public Guid DriverId { get; private set; }
        public Guid TaxiCarId { get; private set; }
        public DateTime ExpiredAt { get; private set; }
        public decimal Paid { get; private set; }
        public decimal Total { get; private set; }
        public LicenseState LicenseState { get; private set; }
        public HandOverState HandOverState { get; private set; }

        public Driver? Driver { get; private set; }
        public TaxiCar? TaxiCar { get; private set; }

        public static TaxiLicense Create(
            Guid driverId,
            Guid taxiCarId,
            DateTime expiredAt,
            decimal paid,
            decimal total)
            => new TaxiLicense
            {
                UpdateDate = DateTime.UtcNow,
                DriverId = driverId,
                TaxiCarId = taxiCarId,
                ExpiredAt = expiredAt,
                Paid = paid,
                Total = total,
                LicenseState = LicenseState.Activate,
                HandOverState = HandOverState.NotHandOver,
            };

        public void CancelTaxiLicense()
        {
            if (LicenseState == LicenseState.Canceled)
                throw new InvalidOperationException("Taxi license is already canceled.");
            this.LicenseState = LicenseState.Canceled;
        }

        public void HandOverTaxiLicense()
        {
            if (this.HandOverState == HandOverState.HandOver)
                throw new InvalidOperationException("Taxi license is already HandOverTaxiLicense.");

            this.HandOverState = HandOverState.HandOver;
        }
    }
}
