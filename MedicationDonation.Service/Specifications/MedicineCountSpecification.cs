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
    internal class MedicineCountSpecification : BaseSpecifications<Medicine, int>
    {
        public MedicineCountSpecification(MedicineQueryParams queryParams)
            : base(MedicineSpecificationsHelper.GetMedicineCriteria(queryParams))
        {
        }
    }
}