using System.ComponentModel.DataAnnotations;

namespace TaxiCarManagement_Api.Domain
{
    public abstract class EntityBase
    {
        [Key]
        public Guid Id { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
