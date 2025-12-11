using Business.Abstract;
using Business.BusinessAspect.Autofac;
using Business.Constants;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class DefLookupManager : IDefLookupService
    {
        IDefLookupDal _defLookupDal;

        public DefLookupManager(IDefLookupDal defLookupDal)
        {
            _defLookupDal = defLookupDal;
        }

        [SecuredOperation("deflookup.add")]
        [ValidationAspect(typeof(DefLookupValidator))]
        public IResult Add(DefLookup defLookup)
        {
            _defLookupDal.Add(defLookup);
            return new SuccessResult(Messages.AddSuccessful);
        }

        [SecuredOperation("deflookup.delete")]
        public IResult Delete(Guid id)
        {
            var current = _defLookupDal.Get(x => x.Id == id);
            current.Status = false;
            _defLookupDal.Update(current);
            return new SuccessResult(Messages.DeleteSuccessful);
        }

        [SecuredOperation("deflookup.list")]
        public IDataResult<List<DefLookup>> GetAll()
        {
            var result = _defLookupDal.GetAll();
            return new SuccessDataResult<List<DefLookup>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("deflookup.list")]
        public IDataResult<List<DefLookup>> GetByFieldName(string fieldName)
        {
            var result = _defLookupDal.GetAll(x => x.FieldName == fieldName);
            return new SuccessDataResult<List<DefLookup>>(result, Messages.ListedSuccessful);
        }

        [SecuredOperation("deflookup.list")]
        public IDataResult<DefLookup> GetById(Guid id)
        {
            var result = _defLookupDal.Get(p => p.Id == id);
            return new SuccessDataResult<DefLookup>(result);
        }

        [SecuredOperation("deflookup.update")]
        [ValidationAspect(typeof(DefLookupValidator))]
        public IResult Update(DefLookup defLookup)
        {
            _defLookupDal.Update(defLookup);
            return new SuccessResult(Messages.UpdateSuccessful);
        }
    }
}
