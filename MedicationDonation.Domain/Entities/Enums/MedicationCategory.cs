using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Enums
{
    public enum MedicationCategory
    {
        [Display(Name = "مسكنات الألم وخافضات الحرارة")]
        AnalgesicsAndAntipyretics = 1,

        [Display(Name = "أدوية الجهاز الهضمي")]
        Gastrointestinal = 2,

        [Display(Name = "أدوية الحساسية والجهاز التنفسي")]
        RespiratoryAndAllergy = 3,

        [Display(Name = "المضادات الحيوية")]
        Antibiotics = 4,

        [Display(Name = "الفيتامينات والمكملات الغذائية")]
        VitaminsAndSupplements = 5,

        [Display(Name = "أدوية الأمراض المزمنة")]
        ChronicDiseases = 6,

        [Display(Name = "أدوية الجلدية والتجميل")]
        Dermatological = 7,

        [Display(Name = "الإسعافات الأولية والطوارئ")]
        FirstAid = 8,

        [Display(Name = "أدوية الأطفال")]
        PediatricMedicines = 9,

        [Display(Name = "أخرى")]
        Other = 10
    }
}
