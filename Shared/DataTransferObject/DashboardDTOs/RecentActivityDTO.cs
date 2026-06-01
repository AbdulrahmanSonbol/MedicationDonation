using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.DashboardDTOs
{
    public class RecentActivityDTO
    {
        public string Action { get; set; } = default!;
        public string User { get; set; } = default!;
        public DateTime DateTime { get; set; }
    }
}
