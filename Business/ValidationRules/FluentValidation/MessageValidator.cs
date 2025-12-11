using Business.Constants;
using Entities.Concrete;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class MessageValidator : AbstractValidator<Message>
    {
        public MessageValidator()
        {
            RuleFor(x => x.ConversationKey).NotEmpty().WithMessage(Messages.Message.ConversationKeyRequired);
            RuleFor(x => x.UserId).NotEmpty().WithMessage(Messages.Message.UserIdRequired);
            RuleFor(x => x.TenantId).NotEmpty().WithMessage(Messages.Message.TenantIdRequired);
        }
    }
}
