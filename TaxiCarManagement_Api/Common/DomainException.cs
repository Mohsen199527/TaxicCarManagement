namespace TaxiCarManagement_Api.Domain;
public class DomainException 
    : Exception
{
    public DomainException(string exception)
        : base(exception)
    {
        
    }
}