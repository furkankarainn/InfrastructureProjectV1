using Business.Constants;
using Entities.Concrete;
using FluentValidation;

namespace Business.ValidationRules.FluentValidation
{
    public class ListingValidator : AbstractValidator<Listing>
    {
        public ListingValidator()
        {
            RuleFor(x => x.UserId).NotEmpty().WithMessage(Messages.Listing.UserIdRequired);
            RuleFor(x => x.TenantId).NotEmpty().WithMessage(Messages.Listing.TenantIdRequired);
            RuleFor(x => x.ListingTypeId).NotEmpty().WithMessage(Messages.Listing.ListingTypeRequired);
            RuleFor(x => x.PropertyTypeId).NotEmpty().WithMessage(Messages.Listing.PropertyTypeRequired);
            RuleFor(x => x.Title).NotEmpty().WithMessage(Messages.Listing.TitleRequired);
            RuleFor(x => x.Title).MaximumLength(200).WithMessage(Messages.Listing.TitleMaxLength);
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0).WithMessage(Messages.Listing.PriceMinValue);
            RuleFor(x => x.Location).MaximumLength(100).WithMessage(Messages.Listing.LocationMaxLength);
            RuleFor(x => x.Address).MaximumLength(500).WithMessage(Messages.Listing.AddressMaxLength);
        }
    }
}
