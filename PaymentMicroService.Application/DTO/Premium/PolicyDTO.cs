using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.DTO.Premium
{
    public class PolicyDTO
    {
        public int PolicyId { get; set; }
        public string PolicyNumber { get; set; }
        public string policyTypeName { get; set; }
        
        public CustomerDTO Customer { get; set; }
    }

    public class CustomerDTO
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
    }
}
