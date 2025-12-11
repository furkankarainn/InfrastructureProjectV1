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
    public class TenantManager : ITenantService
    {
        ITenantDal _tenantDal;

        public TenantManager(ITenantDal tenantDal)
        {
            _tenantDal = tenantDal;
        }

        [SecuredOperation("tenant.add")]
        [ValidationAspect(typeof(TenantValidator))]
        public IResult Add(Tenant tenant)
        {
            _tenantDal.Add(tenant);
            return new SuccessResult(Messages.AddSuccessful);
        }
        [SecuredOperation("tenant.add")]
        public IResult Delete(Guid tenant)
        {
            var currentTenant = _tenantDal.Get(x => x.Id == tenant);
            currentTenant.Status = false;
            _tenantDal.Update(currentTenant);
            return new SuccessResult(Messages.DeleteSuccessful);
        }

        [SecuredOperation("tenant.add")]
        public IDataResult<List<Tenant>> GetAll()
        {
            var result = _tenantDal.GetAll();
            return new SuccessDataResult<List<Tenant>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("tenant.add")]
        public IDataResult<Tenant> GetById(Guid id)
        {
            var result = _tenantDal.Get(p => p.Id == id);
            return new SuccessDataResult<Tenant>(result);
        }

        [SecuredOperation("tenant.add")]
        public IResult Update(Tenant tenant)
        {
            _tenantDal.Update(tenant);
            return new SuccessResult(Messages.UpdateSuccessful);
        }
    }
}
