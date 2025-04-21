using System.Security.Claims;
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IUnitofWork _unitofwork;
        public PaymentController(IUnitofWork unitofwork)
        {
            _unitofwork = unitofwork;
        }

        [Authorize(Roles = "Admin,Tourist,Provider")]
        [HttpGet("Payments")]
        public async Task<IActionResult> GetAllPayments()
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IEnumerable<Payment> payments;
            if (role == "Admin")
            {
                payments = await _unitofwork.Payments.GetAllWithDetailsAsync();

            }
            else if (role == "Tourist")
            {
                payments = await _unitofwork.Payments.GetPaymentsByTouristIdAsync(UserId);
            }
            else if (role == "Provider")
            {
                payments = await _unitofwork.Payments.GetPaymentsByProviderIdAsync(UserId);
            }
            else
            {
                return Forbid("Unauthorized Role");
            }
            var result = payments.Select(p => new PaymentReadDTO
            {
                Id = p.Id,
                TouristName = p.Tourist?.FirstName,
                ServiceName = p.Booking?.Service?.Name,
                TotalPrice = p.Booking?.PricePerPerson * p.Booking?.Quantity ?? 0,
                PaymentMethod = p.PaymentMethod,
                PaymentDate = p.PaymentDate,
                Status = p.Status
            }).ToList();
            return Ok(result);

        }
        [Authorize(Roles = "Tourist,Tourist,Provider")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPaymentById(int id)
        {
            var payment = await _unitofwork.Payments.GetPaymentWithDetailsByIdAsync(id);
            if (payment == null)
                return NotFound("Payment Not Found");
            var dto = new PaymentReadDTO
            {
                Id = payment.Id,
                TouristName = payment.Tourist?.FirstName + payment.Tourist?.LastName,
                ServiceName = payment.Booking?.Service?.Name,
                TotalPrice = payment.Booking?.PricePerPerson * payment.Booking?.Quantity ?? 0,
                PaymentMethod = payment.PaymentMethod,
                PaymentDate = payment.PaymentDate,
                Status = payment.Status
            };
            return Ok(dto);
        }
        [Authorize(Roles = "Tourist")]
        [HttpPost("Create/Payment")]
        public async Task<IActionResult> CreatePayment ([FromBody] PaymentCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var booking = await _unitofwork.Bookings.GetByIdAsync(dto.BookingId);
            if (booking == null)
                return NotFound("Booking Not Found");
            var totalPrice = booking.PricePerPerson * booking.Quantity;
            var payment = new Payment
            {
                BookingId = dto.BookingId,
                TouristId = userId,
                PaymentMethod = dto.PaymentMethod,
                TotalPrice = totalPrice,
                PaymentDate = DateTime.Now,
                Status = Status.Pending
            };
            await _unitofwork.Payments.AddAsync(payment);
            await _unitofwork.SaveAsync();
            return CreatedAtAction(nameof(GetPaymentById), new {id = payment.Id }, payment);

        }
    }
}