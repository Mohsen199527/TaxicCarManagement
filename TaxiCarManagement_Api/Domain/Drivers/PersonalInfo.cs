
using TaxiCarManagement_Api.Domain;

namespace TaxiCarManagement_Api.ValueObject;

public record PersonalInfo
{
    public PersonalInfo(
    string fullName,
    string sureName,
    string motherName,
    string placeOfBirth,
    DateOnly dateOfBirth,
    string nationality,
    MaritalStatus maritalStatus,
    string currentJob,
    string driverImagePath
    )
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("حقل الاسم فارغ");

        if (string.IsNullOrWhiteSpace(sureName))
            throw new DomainException("حقل اللقب فارغ");

        if (string.IsNullOrWhiteSpace(motherName))
            throw new DomainException("حقل اسم الوالدة فارغ");

        if (string.IsNullOrWhiteSpace(placeOfBirth))
            throw new DomainException("حقل مكان الولادة فارغ");

        if (DateOnly.MinValue == dateOfBirth)
            throw new DomainException("حقل تاريخ الميلاد فارغ");

        if (string.IsNullOrWhiteSpace(nationality))
            throw new DomainException("حقل اسم الدولة فارغ");

        if (string.IsNullOrWhiteSpace(currentJob))
            throw new DomainException("حقل الوظيفة الحالية فارغ");

        if (string.IsNullOrWhiteSpace(driverImagePath))
            throw new DomainException("حقل مسار الصورة فارغ");


        FullName = fullName;
        SureName = sureName;
        MotherName = motherName;
        POB = placeOfBirth;
        DOB = dateOfBirth;
        Nationality = nationality;
        MaritalStatus = maritalStatus;
        CurrentJob = currentJob;
        DriverImagePath = driverImagePath;
    }

    public string FullName { get; }
    public string SureName { get; }
    public string MotherName { get; }
    public string POB { get; init; }
    public DateOnly DOB { get; init; }
    public string Nationality { get; }
    public MaritalStatus MaritalStatus { get; }
    public string CurrentJob { get; }
    public string DriverImagePath { get; }
}
