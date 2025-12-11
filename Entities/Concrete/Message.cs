using Core.Entities;
using Core.Entities.Concrete;

namespace Entities.Concrete
{
    public class Message : BaseEntity, IEntity
    {
        public Guid ConversationKey { get; set; }
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }
        public bool IsRead { get; set; }
    }
}
