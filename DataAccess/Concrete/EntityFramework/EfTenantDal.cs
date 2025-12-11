using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfTenantDal : EfEntityRepositoryBase<Tenant, EmlakContext>, ITenantDal
    {

    }
}
