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

        [HttpGet("analytics/egg-production-trend")]
        public IActionResult GetEggProductionTrend([FromQuery] int year, [FromQuery] int month, [FromQuery] int months = 6)
        {
            try
            {
                if (month < 1 || month > 12)
                {
                    return BadRequest("Month must be between 1 and 12.");
                }
                if (year < 2000 || year > 9000)
                {
                    return BadRequest("Year is not valid.");
                }
                if (months < 1 || months > 24)
                {
                    return BadRequest("Months must be between 1 and 24.");
                }

                return Ok(_analyticsService.GetEggProductionTrend(year, month, months));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("analytics/egg-price-inputs")]
        public IActionResult GetEggPriceInputs([FromQuery] int year, [FromQuery] int month)
        {
            try
            {
                if (month < 1 || month > 12)
                {
                    return BadRequest("Month must be between 1 and 12.");
                }
                if (year < 2000 || year > 9000)
                {
                    return BadRequest("Year is not valid.");
                }

                return Ok(_analyticsService.GetEggPriceInputs(year, month));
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

