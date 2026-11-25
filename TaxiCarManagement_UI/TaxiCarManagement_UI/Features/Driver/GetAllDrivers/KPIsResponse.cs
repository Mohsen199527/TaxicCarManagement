public record KPIsResponse(
    int Counts,
    int ValidLicense,
    int ExpiredLicense,
    int Reviews);

public static class KPIsExt
{
    public static KPIsModel ToModel(this KPIsResponse response, KPIsModel model)
    {
        model.Counts = response.Counts;
        model.ValidLicense = response.ValidLicense;
        model.ExpiredLicense = response.ExpiredLicense;
        model.Reviews = response.Reviews;

        return model;
    }
}
