using Kemet.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IUnitofWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        public BookingController(IUnitofWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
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
                    TouristName = b.Tourist?.FirstName + b.Tourist?.LastName ?? "Unknown",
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
                return NotFound("Booking not found");
            var bookingsDto = new BookingReadDTO
            {
                Id = bookings.Id,
                BookingDate = bookings.BookingDate,
                ServiceName = bookings.Service != null ? bookings.Service.Name : "Unknown",
                TouristName = bookings.Tourist != null ? bookings.Tourist.FirstName + bookings.Tourist.LastName : "Unknown",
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

            var service = await _unitOfWork.Services.GetByIdAsync(dto.ServiceId);
            if (service == null)
                return NotFound("Service Not Found");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not logged in");

            var tourist = await _userManager.FindByIdAsync(userId);
            if (tourist == null)
                return NotFound("Tourist not found");

            var newBooking = new Booking
            {
                BookingDate = DateTime.Now,
                ServiceId = dto.ServiceId,
                TouristId = userId,
                PricePerPerson = service.Price,
                Quantity = dto.Quantity
            };
            await _unitOfWork.Bookings.AddAsync(newBooking);
            await _unitOfWork.SaveAsync();
       
            var result = new BookingReadDTO
            {
                Id = newBooking.Id,
                BookingDate = newBooking.BookingDate,
                ServiceName = service?.Name ?? "Unknown",
                TouristName = $"{tourist.FirstName} {tourist.LastName}",
                PricePerPerson = newBooking.PricePerPerson,
                Quantity = newBooking.Quantity,
                Total = newBooking.PricePerPerson * newBooking.Quantity
            };
            return CreatedAtAction(nameof(GetBookingById), new { id = newBooking.Id }, result);
        }

    }
}
