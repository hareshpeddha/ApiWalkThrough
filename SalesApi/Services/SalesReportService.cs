using Microsoft.EntityFrameworkCore;
using SalesApi.Data;

namespace SalesApi.Services
{
    public class SalesReportService : ISalesReportService
    {
        private readonly SalesContext _context;

        public SalesReportService(SalesContext context)
        {
            _context = context;
        }

        public async Task<DailySalesDto> GetDailySalesAsync(DateTime date)
        {
            var start = date.Date;
            var end = start.AddDays(1);

            var query = _context.Orders
                .Where(o => o.CreatedAt >= start && o.CreatedAt < end);

            var orderCount = await query.CountAsync();
            var totalSales = orderCount > 0 ? await query.SumAsync(o => o.TotalAmount) : 0m;
            var average = orderCount > 0 ? totalSales / orderCount : 0m;

            return new DailySalesDto
            {
                Date = start,
                TotalSales = totalSales,
                OrderCount = orderCount,
                AverageOrderValue = average
            };
        }
    }
}
