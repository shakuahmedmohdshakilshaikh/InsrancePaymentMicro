using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Domain.Model
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int PolicyId { get; set; }

        [Required]
        public int PremiumScheduleId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required]
        public string PaymentMode { get; set; } = string.Empty;

        [Required]
        public string PaymentStatus { get; set; } = "Pending";

        public string? TransactionId { get; set; }

        public int? CollectByAgentId { get; set; }

        public int? VerifiedByAdminId { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public string? Remarks { get; set; }
    }

}
