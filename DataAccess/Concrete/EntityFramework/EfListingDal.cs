using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfListingDal : EfEntityRepositoryBase<Listing, EmlakContext>, IListingDal
    {

    }
}
