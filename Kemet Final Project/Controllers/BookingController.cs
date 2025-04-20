using Kemet.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IUnitofWork _unitOfWork;
        public BookingController(IUnitofWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [Authorize(Roles = "Admin,Tourist,Provider")]
        [HttpGet("Bookings")]
        public async Task<IActionResult> GetBookings(int pageNumber = 1, int pageSize = 10, DateTime? bookingDate = null)
        {
            var userRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var bookings = await _unitOfWork.Bookings.GetAllAsync();
            if (userRole == "Tourist")
            {
                bookings = bookings.Where(b => b.TouristId == userId);
            }
            else if (userRole == "Provider")
            {
                bookings = bookings.Where(b => b.Service != null && b.Service.ProviderId == userId);
            }
            if (bookingDate.HasValue)
            {
                bookings = bookings.Where(b => b.BookingDate.Date == bookingDate.Value.Date);
            }
            var totalRecords = bookings.Count();
            var bookingsDto = bookings
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookingReadDTO
                {
                    Id = b.Id,
                    BookingDate = b.BookingDate,
                    ServiceName = b.Service?.Name ?? "Unknown",
                    TouristName = b.Tourist?.FirstName ?? "Unknown",
                    PricePerPerson = b.PricePerPerson,
                    Quantity = b.Quantity,
                    Total = b.PricePerPerson * b.Quantity
                }).ToList();
            return Ok(new
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Data = bookingsDto
            });
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var bookings = await _unitOfWork.Bookings.GetWithDetailsByIdAsync(id);
            if (bookings == null)
                return NotFound();
            var bookingsDto = new BookingReadDTO
            {
                Id = bookings.Id,
                BookingDate = bookings.BookingDate,
                ServiceName = bookings.Service != null ? bookings.Service.Name : "Unknown",
                TouristName = bookings.Tourist != null ? bookings.Tourist.FirstName : "Unknown",
                PricePerPerson = bookings.PricePerPerson,
                Quantity = bookings.Quantity,
                Total = bookings.PricePerPerson * bookings.Quantity
            };
            return Ok(bookingsDto);
        }
        [Authorize(Roles = "Tourist")]
        [HttpPost("Create/Booking")]
        public async Task<IActionResult> CreateBooking([FromBody] BookingCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var serviceRepo = _unitOfWork.Services;
            var service = await serviceRepo.GetByIdAsync(dto.ServiceId);
            if (service == null)
                return NotFound("Service Not Found");

            var newBooking = new Booking
            {
                BookingDate = dto.BookingDate,
                ServiceId = dto.ServiceId,
                TouristId = userId,
                PricePerPerson = service.Price,
                Quantity = dto.Quantity
            };
            await _unitOfWork.Bookings.AddAsync(newBooking);
            await _unitOfWork.SaveAsync();
            return CreatedAtAction(nameof(GetBookingById), new { id = newBooking.Id }, newBooking);
        }

    }
}
