using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Enums
{
    public enum ExpiryStatus
    {
        [Display(Name = "صالح للاستخدام")]
        Valid = 1,

        [Display(Name = "ينتهي قريباً")]
        ExpiringSoon = 2,

        [Display(Name = "منتهي الصلاحية")]
        Expired = 3
    }
}
