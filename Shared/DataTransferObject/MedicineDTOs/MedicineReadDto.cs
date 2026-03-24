using Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.MedicineDTO
{
    public class MedicineReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int Quantity { get; set; }
        public string PictureUrl { get; set; } = default!;
        public MedicationCategory MedicationCategory { get; set; }
        public MedicineForm Form { get; set; }
        public MedicineStatus MedicineStatus { get; set; }
        public DateTime ExpiryDate { get; set; }
        public ExpiryStatus ExpiryStatus { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
