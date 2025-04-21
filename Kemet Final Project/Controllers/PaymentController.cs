using System.Security.Claims;
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IUnitofWork _unitofwork;
        private readonly UserManager<ApplicationUser> _userManager;
        public PaymentController(IUnitofWork unitofwork, UserManager<ApplicationUser> userManager)
        {
            _unitofwork = unitofwork;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin,Tourist,Provider")]
        [HttpGet("Payments")]
        public async Task<IActionResult> GetAllPayments(int pageNumber = 1, int pageSize = 10, DateTime? startDate = null, DateTime? endDate = null)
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

            //Filter by date
            if (startDate.HasValue)
                payments = payments.Where(p => p.PaymentDate.Date >= startDate.Value.Date);
            if (endDate.HasValue)
                payments = payments.Where(p => p.PaymentDate <= endDate.Value.Date);
            var totalCount = payments.Count();

            //Pagination
            payments = payments
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);
            
            var result = payments.Select(p => new PaymentReadDTO
            {
                Id = p.Id,
                TouristName = p.Tourist?.FirstName,
                ServiceName = p.Booking?.Service?.Name,
                TotalPrice = p.Booking?.PricePerPerson * p.Booking?.Quantity ?? 0,
                PaymentMethod = p.PaymentMethod.ToString(),
                PaymentDate = p.PaymentDate,
                Status = p.Status.ToString()
            }).ToList();
            return Ok(new
            {
                totalCount,
                pageNumber,
                pageSize,
                date = result
            });

        }
        [Authorize(Roles = "Admin,Tourist,Provider")]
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
                ServiceName = payment.Booking?.Service?.Name ?? "Unknown",
                TotalPrice = payment.Booking?.PricePerPerson * payment.Booking?.Quantity ?? 0,
                PaymentMethod = payment.PaymentMethod.ToString(),
                PaymentDate = payment.PaymentDate,
                Status = payment.Status.ToString()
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
            var tourist = await _userManager.FindByIdAsync(userId);
            var booking = await _unitofwork.Bookings.GetByIdAsync(dto.BookingId);
            if (booking == null)
                return NotFound("Booking Not Found");
            var service = await _unitofwork.Services.GetByIdAsync(booking.ServiceId);
            var totalPrice = booking.PricePerPerson * booking.Quantity;
            var payment = new Payment
            {
                BookingId = booking.Id,
                TouristId = userId,
                PaymentMethod = dto.PaymentMethod,
                TotalPrice = booking.PricePerPerson * booking.Quantity,
                PaymentDate = DateTime.Now,
                Status = Status.Pending
            };
            await _unitofwork.Payments.AddAsync(payment);
            await _unitofwork.SaveAsync();
            var result = new PaymentReadDTO
            {
                Id = payment.Id,
                TouristName = tourist != null ? $"{tourist.FirstName}  {tourist.LastName}" : "Unknown",
                ServiceName = service?.Name ?? "Unknown",
                TotalPrice = payment.TotalPrice,
                PaymentMethod = payment.PaymentMethod.ToString(),
                PaymentDate = payment.PaymentDate,
                Status = payment.Status.ToString()

            };
            return CreatedAtAction(nameof(GetPaymentById), new {id = payment.Id }, new
            {
                message = "Successful payment, Please wait admin approval",
                data = result
            });

        }
    }
}