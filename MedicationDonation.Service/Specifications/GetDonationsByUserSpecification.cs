using Domain.Entities.MedicationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class GetDonationsByUserSpecification : BaseSpecifications<Donation, int>
    {
        public GetDonationsByUserSpecification(string userId)
             : base(d => d.UserId == userId)
        {
            AddInclude(d => d.Medicine);
        }
    }
}
