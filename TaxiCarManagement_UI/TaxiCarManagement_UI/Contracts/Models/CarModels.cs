namespace TaxiCarManagement_UI.Contracts.Models
{

    public class BaseCarModel
    {
        public string Company { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int ReleaseYear { get; set; }
        public int EnginCapacity { get; set; }
    }
    public class CreateCarModel : BaseCarModel;


    public class UpdateCarModel : BaseCarModel
    {
        public Guid Id { get; set; }
    }
}