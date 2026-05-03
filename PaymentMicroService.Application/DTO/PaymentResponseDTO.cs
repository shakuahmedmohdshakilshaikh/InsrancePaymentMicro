using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.DTO
{
    public class PaymentResponseDTO
    {
         public int PaymentId { get; set; }
    public int PolicyId { get; set; }
    public int PremiumScheduleId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMode { get; set; }
    public string PaymentStatus { get; set; }

        public string policyTypeName { get; set; }

        public string? PolicyNumber { get; set; }   
        public string? CustomerName { get; set; }   
    }
}
