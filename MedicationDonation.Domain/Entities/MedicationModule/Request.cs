using Domain.Entities.Enums;
using Domain.Entities.Identityodule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.MedicationModule
{
    public class Request : BaseEntity<int>
    {
        public int RequestedQuantity { get; set; }
        public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

        public string? RejectionReason { get; set; }
        public string? ApprovedById { get; set; }     
        public DateTime? ApprovedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Relations
        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        public ApplicationUser? ApprovedBy { get; set; }

    }
}
