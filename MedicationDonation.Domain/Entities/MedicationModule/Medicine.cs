using Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.MedicationModule
{
    public class Medicine : BaseEntity<int>
    {
        [Required(ErrorMessage = "اسم الدواء مطلوب")]
        [MinLength(2)]
        public string Name { get; set; } = default!; 

        [Required(ErrorMessage = "الوصف مطلوب")]
        [MinLength(20)]
        public string Description { get; set; } = default!;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Url]
        public string PictureUrl { get; set; } = default!;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public MedicationCategory MedicationCategory { get; set; } = MedicationCategory.Other;
        public MedicineStatus MedicineStatus { get; set; } = MedicineStatus.Available;
        public DateTime ExpiryDate { get; set; }
        public MedicineForm Form { get; set; } = MedicineForm.Other;

        [NotMapped]
        public ExpiryStatus ExpiryStatus
        {
            get
            {
                var daysRemaining = (ExpiryDate.Date - DateTime.UtcNow.Date).Days;

                if (daysRemaining < 0)
                    return ExpiryStatus.Expired;

                if (daysRemaining <= 30)
                    return ExpiryStatus.ExpiringSoon;

                return ExpiryStatus.Valid;
            }
        }

    }
}
