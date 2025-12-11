using Core.Entities;
using Core.Entities.Concrete;

namespace Entities.Concrete
{
    public class Notification : BaseEntity, IEntity
    {
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }
        public Guid TypeId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
    }
}
