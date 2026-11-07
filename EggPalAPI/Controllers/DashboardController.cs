using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EggPalAPI.Services;

namespace EggPalAPI.Controllers
{
    [Route("api/")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _dashboardService;
        public DashboardController(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("get-profit")]
        public IActionResult GetProfit([FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                if (month < 1 || month > 12)
                {
                    return BadRequest("Month must be between 1 and 12.");
                }
                if (year < 1)
                {
                    return BadRequest("Year must be a positive number.");
                }

                var profit = _dashboardService.GetProfit(year, month);
                return Ok(new { profit = profit });
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-sales")]
        public IActionResult GetSales([FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                if (month < 1 || month > 12)
                {
                    return BadRequest("Month must be between 1 and 12.");
                }
                if (year < 1)
                {
                    return BadRequest("Year must be a positive number.");
                }

                var sales = _dashboardService.GetSales(year, month);
                return Ok(new { sales = sales });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-expenses")]
        public IActionResult GetExpenses([FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                if (month < 1 || month > 12)
                {
                    return BadRequest("Month must be between 1 and 12.");
                }
                if (year < 1)
                {
                    return BadRequest("Year must be a positive number.");
                }

                var expenses = _dashboardService.GetExpenses(year, month);
                return Ok(new { expenses = expenses });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-egg-production")]
        public IActionResult GetEggProduction([FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                if (month < 1 || month > 12)
                {
                    return BadRequest("Month must be between 1 and 12.");
                }

                var production = _dashboardService.GetEggProductionMonth(year, month);
                return Ok(production);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-egg-production-stats")]
        public IActionResult GetEggProductionStats([FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                if (month < 1 || month > 12)
                {
                    return BadRequest("Month must be between 1 and 12.");
                }

                var stats = _dashboardService.GetEggProductionStatsBySize(year, month);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
