using Microsoft.AspNetCore.Mvc;
using SalesApi.Services;

namespace SalesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ISalesReportService _salesReportService;

        public ReportsController(ISalesReportService salesReportService)
        {
            _salesReportService = salesReportService;
        }
        // GET api/Reports/DailySales?date=2026-02-11
        [HttpGet("DailySales")]
        public async Task<ActionResult<DailySalesDto>> GetDailySales([FromQuery] DateTime? date)
        {
            var targetDate = date ?? DateTime.UtcNow;

            var result = await _salesReportService.GetDailySalesAsync(targetDate);

            return Ok(result);
        }
    }
}
