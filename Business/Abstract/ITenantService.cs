using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface ITenantService
    {
        IDataResult<List<Tenant>> GetAll();
        IDataResult<Tenant> GetById(Guid id);
        IResult Add(Tenant product);
        IResult Update(Tenant product);
        IResult Delete(Guid product);
    }
}
