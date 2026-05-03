using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.DTO.Premium
{
    public class PolicyClient
    {
        private readonly HttpClient client;

        public PolicyClient(HttpClient client)
        {
            this.client = client;
        }

        public async Task<PolicyDTO?> GetPolicy(int policyId)
        {
            var res = await client.GetFromJsonAsync<ApiResponse<PolicyDTO>>(
                $"api/v1/policy/{policyId}"
            );

            return res?.Data;
        }
    }
}
