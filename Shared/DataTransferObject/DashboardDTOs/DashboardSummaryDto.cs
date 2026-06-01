using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.DashboardDTOs
{
    public class DashboardSummaryDto
    {
        public int TotalDonations { get; set; }
        public int TotalUsers { get; set; }
        public int ExpiredMedicines { get; set; }
    }
}
