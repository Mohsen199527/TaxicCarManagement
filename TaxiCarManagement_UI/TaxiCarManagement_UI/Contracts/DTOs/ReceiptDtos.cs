namespace TaxiCarManagement_UI.Contracts.DTOs
{
    public record GetAllReceiptsResponse(IReadOnlyList<ReceiptDto> Receipts, int PageCount);
    public record GetDriverReceiptsResponse(IReadOnlyList<ReceiptDto> Receipts, int PageCount);

    public record ReceiptDto(Guid Id, string DriverName, string Description, decimal Amount);
}
