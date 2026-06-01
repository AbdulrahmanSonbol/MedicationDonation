using Domain.Entities.Enums;
using Domain.Entities.MedicationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class GetPendingDonationsSpecification : BaseSpecifications<Donation, int>
    {
        public GetPendingDonationsSpecification()
            : base(d => d.Status == ApprovalStatus.Pending)
        {
            AddInclude(d => d.User);
            AddInclude(d => d.Medicine);
            AddOrderByDescending(d => d.CreatedAt);
        }
    }
}
