using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EggPalAPI.Models.Payload;
using EggPalAPI.Services;
using EggPalAPI.Models.Response;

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

        [HttpPost("log-egg-loss")]
        public IActionResult LogEggLoss([FromBody] LogEggLossPayload payload)
        {
            try
            {
                _logService.LogEggLoss(payload);
                return Ok(new { message = "Log Egg Loss Successful" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-harvest-history")]
        public IActionResult GetHarvestHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            try
            {
                if (page < 1 || pageSize < 1)
                {
                    return BadRequest("Invalid pagination parameters.");
                }

                PagedResponse<HarvestHistoryItemResponse> result = _logService.GetHarvestHistory(page, pageSize, search);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-sales-history")]
        public IActionResult GetSalesHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            try
            {
                if (page < 1 || pageSize < 1)
                {
                    return BadRequest("Invalid pagination parameters.");
                }

                PagedResponse<SalesHistoryItemResponse> result = _logService.GetSalesHistory(page, pageSize, search);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-egg-loss-history")]
        public IActionResult GetEggLossHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            try
            {
                if (page < 1 || pageSize < 1)
                {
                    return BadRequest("Invalid pagination parameters.");
                }

                PagedResponse<EggLossHistoryItemResponse> result = _logService.GetEggLossHistory(page, pageSize, search);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-expenses-history")]
        public IActionResult GetExpensesHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            try
            {
                if (page < 1 || pageSize < 1)
                {
                    return BadRequest("Invalid pagination parameters.");
                }

                PagedResponse<ExpensesHistoryItemResponse> result = _logService.GetExpensesHistory(page, pageSize, search);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
