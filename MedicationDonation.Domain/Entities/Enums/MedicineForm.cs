using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Enums
{
    public enum MedicineForm
    {
        [Display(Name = "أقراص / حبوب")]
        Tablets = 1,

        [Display(Name = "كبسولات")]
        Capsules = 2,

        [Display(Name = "شراب")]
        Syrup = 3,

        [Display(Name = "حقن (عضل/وريد)")]
        Injections = 4,

        [Display(Name = "دهان / مرهم / كريم")]
        Topical = 5,

        [Display(Name = "بخاخ")]
        Spray = 6,

        [Display(Name = "فوار")]
        Effervescent = 7,

        [Display(Name = "نقط (عين/أذن/أنف)")]
        Drops = 8,

        [Display(Name = "لبوس (تحاميل)")]
        Suppositories = 9,

        [Display(Name = "لصقات طبية")]
        Patches = 10,

        [Display(Name = "أخرى")]
        Other = 11
    }
}
