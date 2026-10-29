namespace TaxiCarManagement_UI.Contracts.Models
{
    public record CreateCarModel(string Company, string Model, int ReleaseYear, int EnginCapacity);
    public record UpdateCarModel(Guid Id, string Company, string Model, int ReleaseYear, int EnginCapacity);
}