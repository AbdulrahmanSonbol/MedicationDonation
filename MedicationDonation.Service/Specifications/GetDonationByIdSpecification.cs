using Domain.Entities.MedicationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class GetDonationByIdSpecification : BaseSpecifications<Donation, int>
    {
        public GetDonationByIdSpecification(int id)
        : base(d => d.Id == id)
        {
            AddInclude(d => d.Medicine);
            AddInclude(d => d.User);
        }
    }
}
