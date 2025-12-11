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
    public class MessageManager : IMessageService
    {
        IMessageDal _messageDal;

        public MessageManager(IMessageDal messageDal)
        {
            _messageDal = messageDal;
        }

        [SecuredOperation("message.add")]
        [ValidationAspect(typeof(MessageValidator))]
        public IResult Add(Message message)
        {
            _messageDal.Add(message);
            return new SuccessResult(Messages.AddSuccessful);
        }

        [SecuredOperation("message.delete")]
        public IResult Delete(Guid id)
        {
            var current = _messageDal.Get(x => x.Id == id);
            current.Status = false;
            _messageDal.Update(current);
            return new SuccessResult(Messages.DeleteSuccessful);
        }

        [SecuredOperation("message.list")]
        public IDataResult<List<Message>> GetAll()
        {
            var result = _messageDal.GetAll();
            return new SuccessDataResult<List<Message>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("message.list")]
        public IDataResult<List<Message>> GetByConversationKey(Guid conversationKey)
        {
            var result = _messageDal.GetAll(x => x.ConversationKey == conversationKey);
            return new SuccessDataResult<List<Message>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("message.list")]
        public IDataResult<List<Message>> GetByUserId(Guid userId)
        {
            var result = _messageDal.GetAll(x => x.UserId == userId);
            return new SuccessDataResult<List<Message>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("message.list")]
        public IDataResult<Message> GetById(Guid id)
        {
            var result = _messageDal.Get(p => p.Id == id);
            return new SuccessDataResult<Message>(result);
        }

        [SecuredOperation("message.update")]
        public IResult MarkAsRead(Guid id)
        {
            var message = _messageDal.Get(x => x.Id == id);
            message.IsRead = true;
            _messageDal.Update(message);
            return new SuccessResult(Messages.UpdateSuccessful);
        }

        [SecuredOperation("message.update")]
        [ValidationAspect(typeof(MessageValidator))]
        public IResult Update(Message message)
        {
            _messageDal.Update(message);
            return new SuccessResult(Messages.UpdateSuccessful);
        }
    }
}
