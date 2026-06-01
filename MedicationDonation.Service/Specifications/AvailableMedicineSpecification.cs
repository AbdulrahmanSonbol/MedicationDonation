using Domain.Entities.Enums;
using Domain.Entities.MedicationModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    internal class AvailableMedicineSpecification : BaseSpecifications<Medicine,int>
    {
        // get all, not deleted
        public AvailableMedicineSpecification(MedicineQueryParams queryParams)
            : base(MedicineSpecificationsHelper.GetMedicineCriteria(queryParams))
        {

            switch(queryParams.Sort)
            {
                case MedicineSortingOptions.NameAsc:
                    AddOrderBy(M => M.Name);
                    break;

                case MedicineSortingOptions.NameDes:
                    AddOrderByDescending(M => M.Name);
                    break;

                case MedicineSortingOptions.QuantityAsc:
                    AddOrderBy(M => M.Quantity);
                    break;

                case MedicineSortingOptions.QuantityDes:
                    AddOrderByDescending(M => M.Quantity);
                    break;

                default:
                    AddOrderBy(M => M.Id);
                    break;
            }

            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);
        }

        // get by id, not deleted
        public AvailableMedicineSpecification(int id) : base(M => M.Id == id && !M.IsDeleted)
        {
             
        }

    }
}
