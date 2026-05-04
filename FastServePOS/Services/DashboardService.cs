using System.Threading.Tasks;
using FastServePOS.Models;
using FastServePOS.Repositories;

namespace FastServePOS.Services
{
    public sealed class DashboardService
    {
        private readonly DashboardRepository _dashboardRepository = new DashboardRepository();

        public Task<DashboardSummary> GetSummaryAsync()
        {
            return Task.Run(() => _dashboardRepository.GetSummary());
        }
    }
}
