using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.DonationDTOs
{
    public class SubmitRequestDto
    {
        public int MedicineId { get; set; }
        
        [Range(1,3)]
        public int RequestedQuantity { get; set; }
        public string? Notes { get; set; }
    }
}
