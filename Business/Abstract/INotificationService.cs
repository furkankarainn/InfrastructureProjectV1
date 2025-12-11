using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface INotificationService
    {
        IDataResult<List<Notification>> GetAll();
        IDataResult<List<Notification>> GetByUserId(Guid userId);
        IDataResult<Notification> GetById(Guid id);
        IResult Add(Notification notification);
        IResult Update(Notification notification);
        IResult Delete(Guid id);
    }
}
