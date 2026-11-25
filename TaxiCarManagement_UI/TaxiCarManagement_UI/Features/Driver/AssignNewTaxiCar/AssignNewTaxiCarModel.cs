using System.ComponentModel.DataAnnotations;

public class AssignNewTaxiCarModel
{
    [Required(ErrorMessage = "يجب اختيار مالك السيارة")]
    public Guid OwnerId { get; set; }

    [Required(ErrorMessage = "يجب اختيار السيارة")]
    public Guid? CarId { get; set; }

    [Required(ErrorMessage = "الرقم المرجعي مطلوب")]
    [StringLength(50, ErrorMessage = "الرقم المرجعي يجب ألا يتجاوز 50 حرفًا")]
    public string ReferenceNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "الرقم التسلسلي مطلوب")]
    [StringLength(50, ErrorMessage = "الرقم التسلسلي يجب ألا يتجاوز 50 حرفًا")]
    public string SerialNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم المحرك مطلوب")]
    [StringLength(50, ErrorMessage = "رقم المحرك يجب ألا يتجاوز 50 حرفًا")]
    public string EngineNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهيكل مطلوب")]
    [StringLength(50, ErrorMessage = "رقم الهيكل يجب ألا يتجاوز 50 حرفًا")]
    public string VIN { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم اللوحة مطلوب")]
    [StringLength(20, ErrorMessage = "رقم اللوحة يجب ألا يتجاوز 20 حرفًا")]
    public string PlateNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "تاريخ الفحص الفني مطلوب")]
    public DateTime? TechnicalInspection { get; set; }

    [Required(ErrorMessage = "تاريخ انتهاء التأمين مطلوب")]
    public DateTime? InsuranceExpireDate { get; set; }
}

public static class AssignNewTaxiCarModelExt
{
    public static AssignNewTaxiCarRequest ToRequest(
    this AssignNewTaxiCarModel model)
    {
        return new AssignNewTaxiCarRequest(
            model.OwnerId,
            model.CarId!.Value,
            model.ReferenceNumber,
            model.SerialNumber,
            model.EngineNumber,
            model.VIN,
            model.PlateNumber,
            DateOnly.FromDateTime(model.TechnicalInspection.HasValue 
            ? model.TechnicalInspection.Value 
            : DateTime.MinValue),
            DateOnly.FromDateTime(model.InsuranceExpireDate.HasValue 
            ? model.InsuranceExpireDate.Value 
            : DateTime.MinValue)
        );
    }
}