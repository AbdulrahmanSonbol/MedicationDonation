using Shared.DataTransferObject.DashboardDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetSummaryAsync();

    }
}
