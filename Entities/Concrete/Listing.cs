using Core.Entities;
using Core.Entities.Concrete;

namespace Entities.Concrete
{
    public class Listing : BaseEntity, IEntity
    {
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }
        public Guid PhotoKey { get; set; }
        public Guid ListingTypeId { get; set; }
        public Guid PropertyTypeId { get; set; }
        public string Title { get; set; }
        public decimal Description { get; set; }
        public decimal Price { get; set; }
        public string Location { get; set; }
        public string Address { get; set; }
        public string Rooms { get; set; }
        public string Area2 { get; set; }
    }
}
