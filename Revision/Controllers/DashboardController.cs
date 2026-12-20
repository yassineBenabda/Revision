
using Revision.Models;
using Revision.Repositories;

namespace Revision.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly DashboardRepository dashboardRepository =
            new DashboardRepository();

        public DashboardStatistics GetStatistics()
        {
            // Only administrators can access dashboard statistics
            RequireAdmin();

            return dashboardRepository.GetStatistics();
        }
    }
}
