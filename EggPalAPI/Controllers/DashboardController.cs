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
        public IActionResult GetProfit()
        {
            try
            {
                var profit = _dashboardService.GetProfit();
                return Ok(new { profit = profit });
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-sales")]
        public IActionResult GetSales()
        {
            try
            {
                var sales = _dashboardService.GetSales();
                return Ok(new { sales = sales });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-expenses")]
        public IActionResult GetExpenses()
        {
            try
            {
                var expenses = _dashboardService.GetExpenses();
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
