using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObject.DonationDTOs
{
    public class SubmitDonationDto
    {
        public string RejectionReason { get; set; } = null!;
        public int MedicineId { get; set; }
        public int Quantity { get; set; }

    }
}
