using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.DTO
{
    public class VerifyRazorpayPaymentDTO
    {
        public int PolicyId { get; set; }
        public int PremiumScheduleId { get; set; }
        public decimal Amount { get; set; }

        public string RazorpayOrderId { get; set; } = string.Empty;
        public string RazorpayPaymentId { get; set; } = string.Empty;
        public string RazorpaySignature { get; set; } = string.Empty;
    }
}
