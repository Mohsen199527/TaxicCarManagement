

        public record AssignNewTaxiCarRequest(
            Guid OwnerId,
            Guid CarId,
            string ReferenceNumber,
            string SerialNumber,
            string EngineNumber,
            string VIN,
            string PlateNumber,
            DateOnly TechnicalInspection,
            DateOnly InsuranceExpireDate);