using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.DTO
{
    public class CreateCashPaymentDTO
    {
        public int PolicyId { get; set; }
        public int PremiumScheduleId { get; set; }
        public decimal Amount { get; set; }
        public string? Remarks { get; set; }
    }
}
