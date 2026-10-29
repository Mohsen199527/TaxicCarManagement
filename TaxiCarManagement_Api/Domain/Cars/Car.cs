namespace TaxiCarManagement_Api.Domain
{
    public class Car
        : AggregateRoot
    {
        public string? Company { get; private set; }
        public string? Model { get; private set; }
        public int ReleaseYear { get; private set; }
        public int EnginCapacity { get; private set; }

        public static Car Create(string company, string model, int releaseYear, int enginCapacity)
        {
            Validate(company, model, releaseYear, enginCapacity);

            return new Car
            {
                Company = company,
                Model = model,
                ReleaseYear = releaseYear,
                EnginCapacity = enginCapacity,
            };
        }

        static void Validate(string company, string model, int releaseYear, int enginCapacity)
        {
            if (string.IsNullOrWhiteSpace(company))
                throw new DomainException("حقل اسم الشركة فارغ");

            if (string.IsNullOrWhiteSpace(model))
                throw new DomainException("حقل طراز السيارة فارغ");

            if (releaseYear <= 0)
                throw new DomainException("حقل سنة الصنع غير صحيح");

            if (enginCapacity <= 0)
                throw new DomainException("حقل سعة المحرك غير صحيح");
        }

        public void UpdateDetails(string company, string model, int releaseYear, int enginCapacity)
        {
            Validate(company, model, releaseYear, enginCapacity);

            Company = company;
            Model = model;
            ReleaseYear = releaseYear;
            EnginCapacity = enginCapacity;
        }
    }
}
