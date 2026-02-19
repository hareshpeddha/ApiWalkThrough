namespace SalesApi.Services
{
    public interface ISalesReportService
    {
        Task<DailySalesDto> GetDailySalesAsync(DateTime date);
    }
}
