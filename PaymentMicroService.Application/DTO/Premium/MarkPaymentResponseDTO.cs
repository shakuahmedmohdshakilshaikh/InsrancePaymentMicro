using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.DTO.Premium
{
    public class MarkPaymentResponseDTO
    {
        public int PaymentId { get; set; }

        public int PremiumScheduleId { get; set; }

        public int PolicyId { get; set; }

        public DateTime DueDate { get; set; }

        public decimal Amount { get; set; }

        public DateTime? PaidDate { get; set; }
    }
}
