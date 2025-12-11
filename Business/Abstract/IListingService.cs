using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface IListingService
    {
        IDataResult<List<Listing>> GetAll();
        IDataResult<List<Listing>> GetByTenantId(Guid tenantId);
        IDataResult<List<Listing>> GetByUserId(Guid userId);
        IDataResult<Listing> GetById(Guid id);
        IResult Add(Listing listing);
        IResult Update(Listing listing);
        IResult Delete(Guid id);
    }
}
