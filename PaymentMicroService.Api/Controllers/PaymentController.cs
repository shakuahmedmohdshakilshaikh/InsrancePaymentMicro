using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentMicroService.Application.DTO;
using PaymentMicroService.Application.Interface;

namespace PaymentMicroService.Api.Controllers
{
    [Route("api/payment")]
    [ApiController]
    //[Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService service;

        public PaymentController(IPaymentService service)
        {
            this.service = service;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("userId").Value);
        }

        [HttpPost("cash")]
        //[Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> CashPayment(CreateCashPaymentDTO dto)
        {
            var agentId = GetUserId();
            var data = await service.CreateCashPaymentAsync(dto, agentId);
            return Ok(ApiResponse<PaymentResponseDTO>.SuccessResponse(
          data,
          "Cash payment request created successfully"
      ));
        }

        [HttpPut("cash/verify/{paymentId}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> VerifyCash(int paymentId)
        {
            var adminId = GetUserId();
            var data = await service.VerifyCashPaymentAsync(paymentId, adminId);
            return Ok(ApiResponse<object>.SuccessResponse(
            data,
            "Cash payment verified successfully"
        ));
        }

        [HttpPut("cash/reject/{paymentId}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> RejectCashPayment(int paymentId, RejectCashPaymentDTO dto)
        {
            var adminId = GetUserId();

            var result = await service.RejectCashPaymentAsync(paymentId, adminId, dto);

            return Ok(ApiResponse<PaymentResponseDTO>.SuccessResponse(result, "Cash payment rejected successfully"));
        }

        [HttpPost("razorpay/create-order")]
        public async Task<IActionResult> CreateOrder(CreateRazorpayOrderDTO dto)
        {
            var result = await service.CreateRazorpayOrderAsync(dto);
            return Ok(ApiResponse<object>.SuccessResponse(
                 result,
                 "Razorpay payment  successfully now verify"
             ));
        }

        [HttpPost("razorpay/verify")]
        //[Authorize(Roles = "User")]
        public async Task<IActionResult> VerifyRazorpayPayment(VerifyRazorpayPaymentDTO dto)
        {
            var result = await service.VerifyRazorpayPaymentAsync(dto);

            return Ok(ApiResponse<object>.SuccessResponse(
                result,
                "Payment successful"
            ));
        }

        [HttpGet("policy/{policyId}")]
        public async Task<IActionResult> GetByPolicy(int policyId)
        {
            var result = await service.GetPaymentsByPolicyId(policyId);
            return Ok(ApiResponse<object>.SuccessResponse(
           result,
           "Payments fetched successfully"
       ));
        }
    

    [HttpGet("{paymentId}")]
        public async Task<IActionResult> GetById(int paymentId)
        {
            var result = await service.GetPaymentById(paymentId);

            if (result == null)
                return NotFound(ApiResponse<string>.ErrorResponse("Payment not found"));

            return Ok(ApiResponse<object>.SuccessResponse(
                result,
                "Payment fetched successfully"
            ));
        }

        [HttpGet("all")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var result = await service.GetAllPaymentsAsync();

            return Ok(ApiResponse<object>.SuccessResponse(
                result,
                "All payments fetched successfully"
            ));
        }

        [HttpGet("premium/{premiumScheduleId}")]
        public async Task<IActionResult> GetByPremium(int premiumScheduleId)
        {
            var result = await service.GetPaymentsByPremiumId(premiumScheduleId);

            return Ok(ApiResponse<object>.SuccessResponse(
                result,
                "Premium payments fetched successfully"
            ));
        }

        [HttpGet("cash/pending")]
        //[Authorize(Roles = "Admin")]  // optional
        public async Task<IActionResult> GetPendingCashPayments()
        {
            var result = await service.GetPendingCashPaymentsAsync();

            return Ok(ApiResponse<object>.SuccessResponse(
                result,
                "Pending cash payments fetched successfully"
            ));
        }
    }
    }