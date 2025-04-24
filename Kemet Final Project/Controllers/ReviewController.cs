using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        #region ctor
        private readonly IUnitofWork _unitofWork;

        public ReviewController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }
        #endregion

        #region GetAllReviews
        [HttpGet]
        [Authorize(Roles ="Admin")]
        public IActionResult GetAllReviews()
        {
            var Reviews = _unitofWork.Reviews.GetAllReview();
            IEnumerable<ReviewDTO> reviewsDTO = Reviews.Select(r => new ReviewDTO()
            {
                Rating = r.Rating,
                Comment = r.Comment,
                TouristName = r.Tourist.UserName,
                ServiceName=r.Booking.Service.Name
            });
            return Ok(reviewsDTO);

        }
        #endregion

        #region Add New Review (Only Toutists Can Add Review)
        [HttpPost("{bookingId}")]
        [Authorize(Roles = "Tourist")]
        public async Task<IActionResult> AddNewReviewAsync(int bookingId ,NewReviewDTO newReviewDTO)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                   .SelectMany(v => v.Errors)
                   .Select(e => e.ErrorMessage);

                return BadRequest(errors);
            }
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId is null) return BadRequest();
            var tourist = _unitofWork.Users.GetById(userId);
            if (tourist is null) return BadRequest();
            var booking = _unitofWork.Bookings.GetByIdAsync(bookingId).Result;
            if (booking is null) return BadRequest();
            Review review = new Review()
            {
                Rating = newReviewDTO.Rating,
                Comment = newReviewDTO.Comment,
                TouristId = userId,
                Tourist= tourist,
                BookingId=bookingId,
                Booking=booking               
            };
            _unitofWork.Reviews.AddnewReview(review);
            await _unitofWork.SaveAsync();
            return Ok("Review was added successfully");
        }
        #endregion

        #region Delete Review
        [HttpDelete]
        [Authorize(Roles = "Tourist , Admin")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = _unitofWork.Reviews.GetReviewById(id);
            if (review is null) return NotFound();
            _unitofWork.Reviews.DeleteReview(review);
            await _unitofWork.SaveAsync();
            return Ok("Review was Deleted successfully");
        } 
        #endregion
    }
}
