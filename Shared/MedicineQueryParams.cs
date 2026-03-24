using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class MedicineQueryParams
    {
        //public string? ExpiryStatus { get; set; }
        public string? MedicationCategory { get; set; }
        public string? Search { get; set; }
        public MedicineSortingOptions Sort { get; set; }

        private int _pageIndex = 1;
        public int PageIndex
        {
            get { return _pageIndex; }

            set
            {
                _pageIndex = (value <= 0) ? 1 : value;
            }

        }

        private const int DefaultPageSize = 10;
        private const int MaxPageSize = 20;

        private int _pageSize = DefaultPageSize;

        public int PageSize
        {
            get { return _pageSize; }

            set
            {
                if (value <= 0)
                    _pageSize = DefaultPageSize;

                else if (value > MaxPageSize)
                    _pageSize = MaxPageSize;

                else
                    _pageSize = value;
            }
        }

    }
}
