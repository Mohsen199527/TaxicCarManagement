namespace TaxiCarManagement_UI.Contracts.DTOs
{
    public record LookupCarDto(Guid Id, string CarName);

    public record GetAllCarsResponse(IReadOnlyList<CarDto> Cars, int PageCount);

    public record CarDto(
        string Brand,
        string Model,
        int Year,
        int EnginCapacity);
}
