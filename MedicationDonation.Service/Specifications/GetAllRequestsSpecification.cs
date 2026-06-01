using Domain.Entities.MedicationModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    public class GetAllRequestsSpecification : BaseSpecifications<Request, int>
    {
        public GetAllRequestsSpecification(PaginationParams pagination)
            : base(r => true) 
        {
            AddInclude(r => r.User);
            AddInclude(r => r.Medicine);

            AddOrderByDescending(r => r.CreatedAt);

            ApplyPagination(pagination.PageSize, pagination.PageIndex);

        }
    }
}
