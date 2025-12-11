using Core.Utilities.Results;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IDefLookupService
    {
        IDataResult<List<DefLookup>> GetAll();
        IDataResult<List<DefLookup>> GetByFieldName(string fieldName);
        IDataResult<DefLookup> GetById(Guid id);
        IResult Add(DefLookup defLookup);
        IResult Update(DefLookup defLookup);
        IResult Delete(Guid id);
    }
}
