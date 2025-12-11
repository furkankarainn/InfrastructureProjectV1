using Core.Entities;
using Core.Entities.Concrete;

namespace Entities.Concrete
{
    public class Tenant : BaseEntity, IEntity
    {
        public string Name { get; set; }
        public string Subdomain { get; set; }
        public string LogoUrl { get; set; }
        public int PlanTypeId { get; set; }
        public int MaxUser { get; set; }
        public int MaxListing { get; set; }
    }
}
