using Business.Constants;
using Entities.Concrete;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class NotificationValidator : AbstractValidator<Notification>
    {
        public NotificationValidator()
        {
            RuleFor(x => x.UserId).NotEmpty().WithMessage(Messages.Notification.UserIdRequired);
            RuleFor(x => x.TenantId).NotEmpty().WithMessage(Messages.Notification.TenantIdRequired);
            RuleFor(x => x.TypeId).NotEmpty().WithMessage(Messages.Notification.TypeIdRequired);
            RuleFor(x => x.Title).NotEmpty().WithMessage(Messages.Notification.TitleRequired);
            RuleFor(x => x.Title).MaximumLength(200).WithMessage(Messages.Notification.TitleMaxLength);
            RuleFor(x => x.Message).NotEmpty().WithMessage(Messages.Notification.MessageRequired);
            RuleFor(x => x.Message).MaximumLength(1000).WithMessage(Messages.Notification.MessageMaxLength);
        }
    }
}
