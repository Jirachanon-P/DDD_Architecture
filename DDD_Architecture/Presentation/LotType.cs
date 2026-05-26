using DDD_Architecture.Application;
using DDD_Architecture.Application.DTO.LotType;
using DDD_Architecture.Domain;
using DDD_Architecture.Shared.Result;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DDD_Architecture.Presentation
{
    [Route("api/[controller]")]
    [ApiController]
    public class LotTypeController : ControllerBase
    {
        protected readonly LotTypeService _lotTypeService;

        public LotTypeController(LotTypeService lotTypeService)
        {
            _lotTypeService = lotTypeService;
        }

        // GET api/LotTypeController
        [HttpGet]
        public IActionResult GetSome()
        {
            return Ok(this._lotTypeService.GetSome());
        }

        // GET api/LotTypeController/5
        [HttpGet("{id}")]
        public IActionResult GetEach(Guid id)
        {
            return Ok(this._lotTypeService.GetEach(id));
        }

        // POST api/LotTypeController
        [HttpPost]
        public IActionResult Post([FromBody] LotTypeDTO request)
        {
            LotType model = new LotType(request.Name);

            Result result = this._lotTypeService.Create(model);
            return Ok(result);
        }

        // PUT api/LotTypeController
        [HttpPut]
        public IActionResult Put([FromBody] LotType value)
        {
            this._lotTypeService.Update(value);
            return Ok(value);
        }

        // DELETE api/LotTypeController
        [HttpDelete]
        public IActionResult Delete([FromBody] LotType value)
        {
            this._lotTypeService.Delete(value);
            return Ok(value);
        }
    }
}
