using System.Data;
using System.Threading.Tasks;
using FastServePOS.Repositories;

namespace FastServePOS.Services
{
    public sealed class ReportService
    {
        private readonly ReportRepository _reportRepository = new ReportRepository();

        public Task<DataTable> GetReportAsync(string reportMode)
        {
            return Task.Run(() => _reportRepository.GetSalesReport(reportMode));
        }
    }
}
