using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DDD_Architecture.Presentation
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProposalCollateralContractController : ControllerBase
    {
        // GET: api/<ProposalCollateralContractController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ProposalCollateralContractController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            return Ok(new { id });
        }

        // POST api/<ProposalCollateralContractController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
            
        }

        // PUT api/<ProposalCollateralContractController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ProposalCollateralContractController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }

        [HttpGet("search-loan-contract/{loanContractNumber}")]
        public IActionResult GetCCForm(string loanContractNumber)
        {
               return Ok(loanContractNumber);
        }
    }
}
