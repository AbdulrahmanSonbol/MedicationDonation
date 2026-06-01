using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.DashboardDTOs
{
    public class DashboardStatsDTO
    {
        public int TotalMedicines { get; set; }
        public int PendingMedicines { get; set; }
        public int CompletedDonations { get; set; }
        public int TotalUsers { get; set; }
        public List<RecentActivityDTO> RecentActivities { get; set; }
    }

}
