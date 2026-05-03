using PaymentMicroService.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentMicroService.Application.Interface
{
    public interface IPaymentService
    {
        Task<PaymentResponseDTO> CreateCashPaymentAsync(CreateCashPaymentDTO dto, int agentId);

        Task<PaymentResponseDTO> VerifyCashPaymentAsync(int paymentId, int adminId);

        Task<PaymentResponseDTO> RejectCashPaymentAsync(int paymentId, int adminId, RejectCashPaymentDTO dto);

        Task<List<PaymentResponseDTO>> GetPendingCashPaymentsAsync();


        Task<RazorpayOrderResponseDTO> CreateRazorpayOrderAsync(CreateRazorpayOrderDTO dto);
        Task<PaymentResponseDTO> VerifyRazorpayPaymentAsync(VerifyRazorpayPaymentDTO dto);

    

        Task<List<PaymentResponseDTO>> GetPaymentsByPolicyId(int policyId);

        Task<PaymentResponseDTO?> GetPaymentById(int paymentId);

        Task<List<PaymentResponseDTO>> GetAllPaymentsAsync();

        Task<List<PaymentResponseDTO>> GetPaymentsByPremiumId(int premiumScheduleId);

        //Task DeductBalance(DeductBalanceDTO dto);
        //    Task<List<PaymentResponseDTO>> GetMyPaymentsAsync(int policyId);
        //    Task<List<PaymentResponseDTO>> GetAllPaymentsAsync();
    }
}
