using Business.Constants;
using Entities.Concrete;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class DefLookupValidator : AbstractValidator<DefLookup>
    {
        public DefLookupValidator()
        {
            RuleFor(x => x.FieldName).NotEmpty().WithMessage(Messages.DefLookup.FieldNameRequired);
            RuleFor(x => x.FieldName).MaximumLength(100).WithMessage(Messages.DefLookup.FieldNameMaxLength);
            RuleFor(x => x.FieldValue1).MaximumLength(250).WithMessage(Messages.DefLookup.FieldValueMaxLength);
            RuleFor(x => x.FieldValue2).MaximumLength(250).WithMessage(Messages.DefLookup.FieldValueMaxLength);
            RuleFor(x => x.FieldValue3).MaximumLength(250).WithMessage(Messages.DefLookup.FieldValueMaxLength);
        }
    }
}
