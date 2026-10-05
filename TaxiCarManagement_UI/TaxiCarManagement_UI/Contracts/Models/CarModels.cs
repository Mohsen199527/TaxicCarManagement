namespace TaxiCarManagement_UI.Contracts.Models
{
    public record CreateCarModel(string Make, string Model, int Year, int EnginCapacity);
    public record UpdateCarModel(Guid Id, string Make, string Model, int Year, int EnginCapacity);
}