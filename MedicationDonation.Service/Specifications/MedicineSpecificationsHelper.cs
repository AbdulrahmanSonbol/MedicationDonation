using Domain.Entities.Enums;
using Domain.Entities.MedicationModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    internal class MedicineSpecificationsHelper
    {
        public static Expression<Func<Medicine, bool>> GetMedicineCriteria(MedicineQueryParams queryParams)
        {
            return M => (!M.IsDeleted)
            &&
            (string.IsNullOrEmpty(queryParams.MedicationCategory) || M.MedicationCategory == ParseCategory(queryParams.MedicationCategory))
            &&
            (string.IsNullOrEmpty(queryParams.Search) || M.Name.ToLower().Contains(queryParams.Search) || M.Description.ToLower().Contains(queryParams.Search) || M.MedicationCategory.ToString().ToLower().Contains(queryParams.Search)
            );
        }


        private static MedicationCategory ParseCategory(string category)
          => Enum.TryParse<MedicationCategory>(category, true, out var result) ? result : default;

    }
}
