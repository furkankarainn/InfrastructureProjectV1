using Business.Constants;
using Entities.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.ValidationRules.FluentValidation
{
    public class TenantValidator : AbstractValidator<Tenant>
    {
        public TenantValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage(Messages.Tenant.NameRequired);
            RuleFor(x => x.Name).MaximumLength(100).WithMessage(Messages.Tenant.NameMaxLength);

            RuleFor(x => x.Subdomain).NotEmpty().WithMessage(Messages.Tenant.SubdomainRequired);
            RuleFor(x => x.Subdomain).MaximumLength(50).WithMessage(Messages.Tenant.SubdomainMaxLength);
            RuleFor(x => x.Subdomain).Matches("^[a-z0-9]+(-[a-z0-9]+)*$").WithMessage(Messages.Tenant.SubdomainInvalid);

            RuleFor(x => x.LogoUrl).MaximumLength(250).WithMessage(Messages.Tenant.LogoUrlMaxLength);
            RuleFor(x => x.LogoUrl)
                .Must(x => string.IsNullOrWhiteSpace(x) || BeValidUrl(x))
                .WithMessage(Messages.Tenant.LogoUrlInvalid);

            RuleFor(x => x.MaxUser).GreaterThanOrEqualTo(0).WithMessage(Messages.Tenant.MaxUserMinValue);
            RuleFor(x => x.MaxListing).GreaterThanOrEqualTo(0).WithMessage(Messages.Tenant.MaxListingMinValue);

            RuleFor(x => x.PlanTypeId).NotEmpty().WithMessage(Messages.Tenant.PlanTypeRequired);
        }

        private bool BeValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var _);
        }
    }
}
