using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.DTO.Premium
{
    public class PremiumScheduleClient
    {
        private readonly HttpClient client;

        
        public PremiumScheduleClient(HttpClient client)
        {
            this.client = client;
        }

        //public void MarkPaidByPolicy(int policyId, MarkPaymentResponseDTO dto) {

        //    //var response = client.PutAsJsonAsync($"api/PremiumSchedule/mark-paid/{policyId}", dto).Result;

        //    var response = client.GetFromJsonAsync<Ma>

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        var error = response.Content.ReadAsStringAsync().Result;
        //        throw new Exception("Premium schedule update failed: " + error);

        //    }


        //}

        public void MarkPaid(int premiumScheduleId, int paymentId)
        {
            var response = client.PutAsJsonAsync(
                $"api/mark-paid/{premiumScheduleId}",
                new { PaymentId = paymentId }
            ).Result;

            if (!response.IsSuccessStatusCode)
            {
                var error = response.Content.ReadAsStringAsync().Result;
                throw new Exception("Premium update failed: " + error);
            }
        }
    }
}
