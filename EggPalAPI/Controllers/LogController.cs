using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EggPalAPI.Models.Payload;
using EggPalAPI.Services;

namespace EggPalAPI.Controllers
{
    [Route("api")]
    [ApiController]
    public class LogController : ControllerBase
    {
        private readonly LogService _logService;
        public LogController(LogService logService)
        {
            _logService = logService;
        }

        [HttpPost("log-harvest")]
        public IActionResult LogEggHarvest([FromBody] LogHarvest payload)
        {
            try
            {
                _logService.LogEggHarvest(payload);
                return Ok(new { message = "Log Egg Harvest Successful" });
            }
            catch(Exception ex) 
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("log-expenses")]
        public IActionResult LogExpenses([FromBody] LogExpensesPayload payload)
        {
            try
            {
                _logService.LogExpenses(payload);
                return Ok(new { message = "Log Expenses Successful" });
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("log-sales")]
        public IActionResult LogSales([FromBody] LogSalesPayload payload)
        {
            try
            {
                _logService.LogSales(payload);
                return Ok(new {message = "Log Sales Sucessfull"});
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
