using Domain.Entities.Enums;
using Domain.Entities.MedicationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class GetPendingRequestsSpecification : BaseSpecifications<Request, int>
    {
        public GetPendingRequestsSpecification()
            : base(r => r.Status == ApprovalStatus.Pending)
        {
            AddInclude(r => r.User);
            AddInclude(r => r.Medicine);
            AddOrderByDescending(r => r.CreatedAt);
        }
    }
}
