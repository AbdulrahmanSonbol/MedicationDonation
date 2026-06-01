using Domain.Entities.MedicationModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class GetAllDonationsSpecification : BaseSpecifications<Donation,int>
    {
        public GetAllDonationsSpecification(DonationQueryParams query)
       : base(d => true)
        {
            AddInclude(d => d.Medicine);
            AddInclude(d => d.User);

            AddOrderByDescending(d => d.CreatedAt);

            ApplyPagination(query.PageSize, query.PageIndex);
        }

    }
}
