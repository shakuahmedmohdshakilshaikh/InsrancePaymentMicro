using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.DTO
{
    public class DeductBalanceDTO
    {
        public int PolicyId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }

    }
}
