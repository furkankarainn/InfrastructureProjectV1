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
    public class ListingManager : IListingService
    {
        IListingDal _listingDal;

        public ListingManager(IListingDal listingDal)
        {
            _listingDal = listingDal;
        }

        [SecuredOperation("listing.add")]
        [ValidationAspect(typeof(ListingValidator))]
        public IResult Add(Listing listing)
        {
            _listingDal.Add(listing);
            return new SuccessResult(Messages.AddSuccessful);
        }

        [SecuredOperation("listing.delete")]
        public IResult Delete(Guid id)
        {
            var current = _listingDal.Get(x => x.Id == id);
            current.Status = false;
            _listingDal.Update(current);
            return new SuccessResult(Messages.DeleteSuccessful);
        }

        [SecuredOperation("listing.list")]
        public IDataResult<List<Listing>> GetAll()
        {
            var result = _listingDal.GetAll();
            return new SuccessDataResult<List<Listing>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("listing.list")]
        public IDataResult<List<Listing>> GetByTenantId(Guid tenantId)
        {
            var result = _listingDal.GetAll(x => x.TenantId == tenantId);
            return new SuccessDataResult<List<Listing>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("listing.list")]
        public IDataResult<List<Listing>> GetByUserId(Guid userId)
        {
            var result = _listingDal.GetAll(x => x.UserId == userId);
            return new SuccessDataResult<List<Listing>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("listing.list")]
        public IDataResult<Listing> GetById(Guid id)
        {
            var result = _listingDal.Get(p => p.Id == id);
            return new SuccessDataResult<Listing>(result);
        }

        [SecuredOperation("listing.update")]
        [ValidationAspect(typeof(ListingValidator))]
        public IResult Update(Listing listing)
        {
            _listingDal.Update(listing);
            return new SuccessResult(Messages.UpdateSuccessful);
        }
    }
}
