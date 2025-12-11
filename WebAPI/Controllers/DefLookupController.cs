using Business.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DefLookupController : ControllerBase
    {
        IDefLookupService _defLookupService;

        public DefLookupController(IDefLookupService defLookupService)
        {
            _defLookupService = defLookupService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var result = _defLookupService.GetAll();
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("GetById")]
        public IActionResult GetById(Guid id)
        {
            var result = _defLookupService.GetById(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("GetByFieldName")]
        public IActionResult GetByFieldName(string fieldName)
        {
            var result = _defLookupService.GetByFieldName(fieldName);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("Add")]
        public IActionResult Add(DefLookup defLookup)
        {
            var result = _defLookupService.Add(defLookup);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("Update")]
        public IActionResult Update(DefLookup defLookup)
        {
            var result = _defLookupService.Update(defLookup);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("Delete")]
        public IActionResult Delete(Guid id)
        {
            var result = _defLookupService.Delete(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}
