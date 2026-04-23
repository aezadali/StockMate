using SIMS.Models;

namespace SIMS.Services.Interfaces
{
    public interface IAnalyticsService
    {
        AnalyticsData GetDashboardData(int days = 7, int lowStockThreshold = 10);
    }
}
