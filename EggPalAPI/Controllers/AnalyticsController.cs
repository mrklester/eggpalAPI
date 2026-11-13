using EggPalAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace EggPalAPI.Controllers
{
    [Route("api/")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly AnalyticsService _analyticsService;

        public AnalyticsController(AnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet("analytics/profit-comparison")]
        public IActionResult GetProfitComparison(
            [FromQuery] int fromYear,
            [FromQuery] int fromMonth,
            [FromQuery] int toYear,
            [FromQuery] int toMonth
        )
        {
            try
            {
                if (fromMonth < 1 || fromMonth > 12 || toMonth < 1 || toMonth > 12)
                {
                    return BadRequest("Month must be between 1 and 12.");
                }

                if (fromYear < 1 || toYear < 1)
                {
                    return BadRequest("Year must be a positive number.");
                }

                var result = _analyticsService.GetProfitComparison(fromYear, fromMonth, toYear, toMonth);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("analytics/egg-production-comparison")]
        public IActionResult GetEggProductionComparison(
            [FromQuery] int fromYear,
            [FromQuery] int fromMonth,
            [FromQuery] int toYear,
            [FromQuery] int toMonth
        )
        {
            try
            {
                if (fromMonth < 1 || fromMonth > 12 || toMonth < 1 || toMonth > 12)
                {
                    return BadRequest("Month must be between 1 and 12.");
                }

                if (fromYear < 1 || toYear < 1)
                {
                    return BadRequest("Year must be a positive number.");
                }

                var result = _analyticsService.GetEggProductionComparison(fromYear, fromMonth, toYear, toMonth);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("analytics/egg-inventory-left")]
        public IActionResult GetEggInventoryLeft()
        {
            try
            {
                var result = _analyticsService.GetEggInventoryLeft();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

