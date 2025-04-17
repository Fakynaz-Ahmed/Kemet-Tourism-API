using Kemet.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public BookingController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("AllBookings/Admin")]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _unitOfWork.BookingRepository.GetAllWithServiceAndTouristAsync();
            var bookingsDto = bookings.Select(b => new BookingReadDTO
            {
                Id = b.Id,
                BookingDate = b.BookingDate,
                ServiceName = b.Service != null ? b.Service.Name : "Unknown",
                TouristName = b.Tourist != null ? b.Tourist.FirstName : "Unknown",
                PricePerPerson = b.PricePerPerson,
                Quantity = b.Quantity,
            }).ToList();
            return Ok(bookingsDto);
        }


        [Authorize(Roles ="Tourist")]
        [HttpGet("MyBookings/Tourist")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var bookings = await _unitOfWork.BookingRepository.GetBookingsForUserAsync(userId);
            var bookingsDto = bookings.Select(b => new BookingReadDTO
            {
                Id = b.Id,
                BookingDate = b.BookingDate,
                ServiceName = b.Service?.Name,
                TouristName = b.Tourist?.FirstName,
                PricePerPerson = b.PricePerPerson,
                Quantity = b.Quantity,
            }).ToList();
            return Ok(bookingsDto);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var bookings = await _unitOfWork.BookingRepository.GetWithDetailsByIdAsync(id);
            if (bookings == null)
                return NotFound();
            var bookingsDto =  new BookingReadDTO
            {
                Id = bookings.Id,
                BookingDate = bookings.BookingDate,
                ServiceName = bookings.Service != null ? bookings.Service.Name : "Unknown",
                TouristName = bookings.Tourist != null ? bookings.Tourist.FirstName : "Unknown",
                PricePerPerson = bookings.PricePerPerson,
                Quantity = bookings.Quantity,
            };
            return Ok(bookingsDto);
        }
        [HttpPost("Create/Booking")]
        public async Task<IActionResult> CreateBooking([FromBody] BookingCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);  
            var newBooking = new Booking
            {
                BookingDate = dto.BookingDate,
                ServiceId = dto.ServiceId,
                TouristId = dto.TouristId,
                PricePerPerson = dto.PricePerPerson,
                Quantity = dto.Quantity
            };
            await _unitOfWork.BookingRepository.AddAsync(newBooking);
            await _unitOfWork.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBookingById), new {id = newBooking.Id}, newBooking);
        }

    }
}
