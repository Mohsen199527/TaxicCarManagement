namespace TaxiCarManagement_UI.Common
{
    public record Result<TData>(bool Success, TData? Data, string Message = "")
    {
        public static Result<TData> SuccessResult(TData data, string message = "")
        => new Result<TData>(true, data, message);
        public static Result<TData> FailureResult(string message = "Failure")
            => new Result<TData>(false, default, message);
    }

}
