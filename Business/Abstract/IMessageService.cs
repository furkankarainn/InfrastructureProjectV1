using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface IMessageService
    {
        IDataResult<List<Message>> GetAll();
        IDataResult<List<Message>> GetByConversationKey(Guid conversationKey);
        IDataResult<List<Message>> GetByUserId(Guid userId);
        IDataResult<Message> GetById(Guid id);
        IResult Add(Message message);
        IResult Update(Message message);
        IResult Delete(Guid id);
        IResult MarkAsRead(Guid id);
    }
}
