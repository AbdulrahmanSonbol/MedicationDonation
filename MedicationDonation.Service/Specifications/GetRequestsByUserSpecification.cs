using Domain.Entities.MedicationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class GetRequestsByUserSpecification : BaseSpecifications<Request, int>
    {
        public GetRequestsByUserSpecification(string userId)
            : base(r => r.UserId == userId)
        {
        }
    }
}
