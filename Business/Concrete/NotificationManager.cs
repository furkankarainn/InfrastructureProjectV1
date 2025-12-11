using Business.Abstract;
using Business.BusinessAspect.Autofac;
using Business.Constants;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;

namespace Business.Concrete
{
    public class NotificationManager : INotificationService
    {
        INotificationDal _notificationDal;

        public NotificationManager(INotificationDal notificationDal)
        {
            _notificationDal = notificationDal;
        }

        [SecuredOperation("notification.add")]
        [ValidationAspect(typeof(NotificationValidator))]
        public IResult Add(Notification notification)
        {
            _notificationDal.Add(notification);
            return new SuccessResult(Messages.AddSuccessful);
        }

        [SecuredOperation("notification.delete")]
        public IResult Delete(Guid id)
        {
            var currentNotification = _notificationDal.Get(x => x.Id == id);
            currentNotification.Status = false;
            _notificationDal.Update(currentNotification);
            return new SuccessResult(Messages.DeleteSuccessful);
        }

        [SecuredOperation("notification.list")]
        public IDataResult<List<Notification>> GetAll()
        {
            var result = _notificationDal.GetAll();
            return new SuccessDataResult<List<Notification>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("notification.list")]
        public IDataResult<List<Notification>> GetByUserId(Guid userId)
        {
            var result = _notificationDal.GetAll(x => x.UserId == userId);
            return new SuccessDataResult<List<Notification>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("notification.list")]
        public IDataResult<Notification> GetById(Guid id)
        {
            var result = _notificationDal.Get(p => p.Id == id);
            return new SuccessDataResult<Notification>(result);
        }

        [SecuredOperation("notification.update")]
        [ValidationAspect(typeof(NotificationValidator))]
        public IResult Update(Notification notification)
        {
            _notificationDal.Update(notification);
            return new SuccessResult(Messages.UpdateSuccessful);
        }
    }
}
