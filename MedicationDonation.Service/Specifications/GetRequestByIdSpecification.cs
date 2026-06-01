using Domain.Entities.MedicationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class GetRequestByIdSpecification : BaseSpecifications<Request, int>
    {
        public GetRequestByIdSpecification(int id)
        : base(r => r.Id == id)
        {
            AddInclude(r => r.Medicine);
            AddInclude(r => r.User);
        }
    }
}
