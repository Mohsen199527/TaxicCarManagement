namespace TaxiCarManagement_UI.Contracts.DTOs
{
    public record LookupCarDto(Guid Id, string CarName);

    public record GetAllCarsResponse(IReadOnlyList<CarDto> Cars, int PageCount);

    /// <summary>يطابق GetAllCars.CarDto في الـ API (يتضمن Id اللازم للتعديل)</summary>
    public record CarDto(
        Guid Id,
        string Brand,
        string Model,
        int Year,
        int EnginCapacity);
}
