using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PaymentMicroService.Application.DTO;
using PaymentMicroService.Application.DTO.Premium;
using PaymentMicroService.Application.Interface;
using PaymentMicroService.Application.Mapping;
using PaymentMicroService.Domain.Model;
using PaymentMicroService.Infrastructure.Data;
using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Payment = PaymentMicroService.Domain.Model.Payment;

namespace PaymentMicroService.Infrastructure.Service
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext db;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;
        private readonly PremiumScheduleClient premiumClient;
        private readonly PolicyClient policyClient;

        public PaymentService(
            ApplicationDbContext db,
            IMapper mapper,
            IConfiguration configuration,
            PremiumScheduleClient premiumClient,
            PolicyClient policyClient)
        {
            this.db = db;
            this.mapper = mapper;
            this.configuration = configuration;
            this.premiumClient = premiumClient;
            this.policyClient = policyClient;
        }

        // CASH PAYMENT (PENDING)
        public async Task<PaymentResponseDTO> CreateCashPaymentAsync(CreateCashPaymentDTO dto, int agentId)
        {
            var payment = new Payment
            {
                PolicyId = dto.PolicyId,
                PremiumScheduleId = dto.PremiumScheduleId,
                Amount = dto.Amount,
                PaymentMode = "Cash",
                PaymentStatus = "Pending",
                TransactionId = "Cash-" + Guid.NewGuid().ToString("N")[..10],
                CollectByAgentId = agentId,
                Remarks = dto.Remarks
            };

            db.Payments.Add(payment);
            await db.SaveChangesAsync();

            return mapper.Map<PaymentResponseDTO>(payment);
        }

        // VERIFY CASH
        public async Task<PaymentResponseDTO> VerifyCashPaymentAsync(int paymentId, int adminId)
        {
            var payment = await db.Payments.FindAsync(paymentId);

            if (payment == null)
                throw new Exception("Payment not found");

            payment.PaymentStatus = "Success";
            payment.VerifiedByAdminId = adminId;
            payment.VerifiedAt = DateTime.Now;

            await db.SaveChangesAsync();

            //  update premium
            premiumClient.MarkPaid(payment.PremiumScheduleId, payment.PaymentId);

            return mapper.Map<PaymentResponseDTO>(payment);
        }

        public async Task<PaymentResponseDTO> RejectCashPaymentAsync(int paymentId, int adminId, RejectCashPaymentDTO dto)
        {
            var payment = await db.Payments.FindAsync(paymentId);

            if (payment == null)
            {
                throw new Exception("Payment not found");
            }
            if (payment.PaymentMode != "Cash")
            {
                throw new Exception("Only cash payments can be rejected by admin");
            }
            if (payment.PaymentStatus == "Success")
            {
                throw new Exception("Success payment cannot be rejected");
            }
            payment.PaymentStatus = "Rejected";
            payment.VerifiedByAdminId = adminId;
            payment.VerifiedAt = DateTime.Now;
            payment.Remarks = dto.Remarks;

            await db.SaveChangesAsync();

            return mapper.Map<PaymentResponseDTO>(payment);
        }

        // RAZORPAY CREATE ORDER
        public Task<RazorpayOrderResponseDTO> CreateRazorpayOrderAsync(CreateRazorpayOrderDTO dto)
        {
            var client = new RazorpayClient(
                configuration["Razorpay:KeyId"],
                configuration["Razorpay:KeySecret"]);

            var options = new Dictionary<string, object>
        {
            { "amount", (int)(dto.Amount * 100) },
            { "currency", "INR" },
            { "receipt", Guid.NewGuid().ToString() }
        };

            var order = client.Order.Create(options);

            return Task.FromResult(new RazorpayOrderResponseDTO
            {
                OrderId = order["id"].ToString(),
                Amount = dto.Amount,
                Currency = "INR",
                Key = configuration["Razorpay:KeyId"]
            });
        }

        // VERIFY RAZORPAY
        public async Task<PaymentResponseDTO> VerifyRazorpayPaymentAsync(VerifyRazorpayPaymentDTO dto)
        {
            // OPTIONAL: signature validation
            Dictionary<string, string> attributes = new Dictionary<string, string>
    {
        { "razorpay_order_id", dto.RazorpayOrderId },
        { "razorpay_payment_id", dto.RazorpayPaymentId },
        { "razorpay_signature", dto.RazorpaySignature }
    };

            try
            {
                // Utils.verifyPaymentSignature(attributes);  // enable in production
            }
            catch
            {
                throw new Exception("Invalid Razorpay signature");
            }

            var payment = new Payment
            {
                PolicyId = dto.PolicyId,
                PremiumScheduleId = dto.PremiumScheduleId,
                Amount = dto.Amount,
                PaymentMode = "Razorpay",
                PaymentStatus = "Success",   // direct success
                TransactionId = dto.RazorpayPaymentId,
                PaymentDate = DateTime.Now,
                Remarks = "Razorpay payment successful"
            };

            db.Payments.Add(payment);
            await db.SaveChangesAsync();

            // IMPORTANT: update premium
            premiumClient.MarkPaid(payment.PremiumScheduleId, payment.PaymentId);

            return mapper.Map<PaymentResponseDTO>(payment);
        }

        // GET PAYMENTS BY POLICY
        public async Task<List<PaymentResponseDTO>> GetPaymentsByPolicyId(int policyId)
        {
            var payments = await db.Payments
                .Where(x => x.PolicyId == policyId)
                .ToListAsync();

            //return mapper.Map<List<PaymentResponseDTO>>(payments);

            var result = new List<PaymentResponseDTO>();

            foreach (var payment in payments)
            {
                result.Add(await BuildPaymentResponse(payment));
            }

            return result;
        }

        public async Task<PaymentResponseDTO?> GetPaymentById(int paymentId)
        {
            var payment = await db.Payments
                .FirstOrDefaultAsync(x => x.PaymentId == paymentId);

            if (payment == null)
                return null;

            var response = mapper.Map<PaymentResponseDTO>(payment);

            var policy = await policyClient.GetPolicy(payment.PolicyId);

            if (policy != null)
            {
                response.PolicyNumber = policy.PolicyNumber;
                response.policyTypeName = policy.policyTypeName;
                //response.CustomerName = policy.Customer?.FirstName + " " + policy.Customer?.LastName;
                response.CustomerName = policy.Customer?.FirstName;
            }

            return response;

          
        }

        public async Task<List<PaymentResponseDTO>> GetAllPaymentsAsync()
        {
            var payments = await db.Payments.ToListAsync();

            var result = new List<PaymentResponseDTO>();

            foreach (var p in payments)
            {
                var policy = await policyClient.GetPolicy(p.PolicyId);

                result.Add(new PaymentResponseDTO
                {
                    PaymentId = p.PaymentId,
                    PolicyId = p.PolicyId,
                    PolicyNumber = policy?.PolicyNumber,
                    policyTypeName = policy.policyTypeName,
                    CustomerName = policy?.Customer?.FirstName,
                   

                    PremiumScheduleId = p.PremiumScheduleId,

                    Amount = p.Amount,
                    PaymentMode = p.PaymentMode,
                    PaymentStatus = p.PaymentStatus
                });
            }

            return result;
        }

        public async Task<List<PaymentResponseDTO>> GetPaymentsByPremiumId(int premiumScheduleId)
        {
            var payments = await db.Payments
                .Where(x => x.PremiumScheduleId == premiumScheduleId)
                .OrderByDescending(x => x.PaymentDate)
                .ToListAsync();

            var result = new List<PaymentResponseDTO>();

            foreach (var payment in payments)
            {
                result.Add(await BuildPaymentResponse(payment));
            }

            return result;
        }

        public async Task<List<PaymentResponseDTO>> GetPendingCashPaymentsAsync()
        {
           var pending =  await db.Payments.Where(x => x.PaymentMode == "Cash" && x.PaymentStatus == "Pending").ToListAsync();

            var result = new List<PaymentResponseDTO>();

            foreach (var payment in pending)
            {
                result.Add(await BuildPaymentResponse(payment));
            }

            return result;

        }

        private async Task<PaymentResponseDTO> BuildPaymentResponse(Payment payment)
        {
            var response = mapper.Map<PaymentResponseDTO>(payment);

            var policy = await policyClient.GetPolicy(payment.PolicyId);

            if (policy != null)
            {
                response.PolicyNumber = policy.PolicyNumber;
                response.policyTypeName = policy.policyTypeName;
                response.CustomerName = policy.Customer?.FirstName;
            }

            return response;
        }
    }
}
    