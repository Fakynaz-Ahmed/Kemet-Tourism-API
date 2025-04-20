using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        #region ctor
        private readonly IUnitofWork _unitofWork;

        public ServiceController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }
        #endregion

        #region GetAllService
        //{api/ServiceController}
        [HttpGet]
        //[Authorize]
        //controller -> unitofwork -> repository-> dbcontext 
        public async Task<IActionResult> GetAllService()
        {
            IEnumerable<Service> services = new List<Service>();
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            if (userRole == "Tourist")
            {
                services = _unitofWork.Services.GetAllServices().Where(s => s.Status == (Status)1); // (1)-> pending (not completing yet)
            }
            else if (userRole == "Provider")
            {
                services = _unitofWork.Services.GetAllServices().Where(s => s.ProviderId == userId);
            }
            else //if (userRole == "Admin")
            {
                services = _unitofWork.Services.GetAllServices();

            }

            var servicesDTO = services.Select(s => new ServiceDTO()
            {
                Name= s.Name,
                ServiceType = s.ServiceType,
                Title = s.Title,
                Description = s.Description,
                Price = s.Price,
                Discount = s.Discount,
                Images = s.Images,
            });
            return Ok(servicesDTO);

        }
        #endregion

        #region Detials of service
        [HttpGet("{id}")]
        public async Task<IActionResult> ServiceDetails(int id)
        {
            var service = _unitofWork.Services.GetServiceById(id);
            if (service == null)
                return NotFound($"Service with ID {id} not found.");
            ServiceDetialsDTO serviceDto = new ServiceDetialsDTO()
            {
                Name = service.Name,
                Title = service.Title,
                Description = service.Description,
                Price = service.Price,
                Discount = service.Discount,
                Images = service.Images,
                MinAge = service.MinAge,
                Amount = service.Amount,
                Status = service.Status.ToString(),
                ServiceType = service.ServiceType.ToString(),
                StartDate = service.StartDate,
                EndDate = service.EndDate,
                ProviderId = service.ProviderId,
                Places = service.PlaceTrips.Select(s => s.PlaceLocation).ToList(),
                //AverageRating=service.Bookings.Where(b=>b.Review != null).Average(b=> b.)
                TotalReviews = service.Bookings.Count(b => b.Review != null),
            };

            return Ok(serviceDto);
        }
        #endregion


        //id form token , add service type  // authorize
        #region Add new service to database 
        [HttpPost]
        public async Task<IActionResult> AddNewServiceAsync(NewServiceDTO newServiceDTO)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                   .SelectMany(v => v.Errors)
                   .Select(e => e.ErrorMessage);

                return BadRequest(errors);
            }
            Service newService = new Service()
            {
                Title = newServiceDTO.Title,
                Description = newServiceDTO.Description,
                Price = newServiceDTO.Price,
                Discount = newServiceDTO.Discount,
                MinAge = newServiceDTO.MinAge,
                Amount = newServiceDTO.Amount,
                StartDate = newServiceDTO.StartDate,
                EndDate = newServiceDTO.EndDate,
                ProviderId = newServiceDTO.ProviderId,
                Images = newServiceDTO.Images,
                PlaceTrips= newServiceDTO.PlaceTrips
            };
            _unitofWork.Services.AddNewService(newService);
            int result = await _unitofWork.SaveAsync();
            return Ok(result > 0 ? "Save Successfully" : "Do Not Save");
        }
        #endregion

        #region Approved Service
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApprovedService(int id, ServiceStatus serviceStatus)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                   .SelectMany(v => v.Errors)
                   .Select(e => e.ErrorMessage);

                return BadRequest(errors);
            }
            var serviceById = _unitofWork.Services.GetServiceById(id);
            if (serviceById is null) return BadRequest();
            serviceById.Status = (Status)serviceStatus.StatusType;
            serviceById.RejectReason = serviceStatus.RejectReason;
            await _unitofWork.SaveAsync();
            //int result = await _unitofWork.SaveAsync();
            //return Ok(result > 0 ? "Now the service is Approved successfully" : "Sorry Not Saved");
            return NoContent();
        }
        #endregion

        #region Search
        [HttpGet("Search/{Keyword}")]

        public async Task<IActionResult> SearchService(string? Keyword)
        {
            var services = _unitofWork.Services.GetAllServices();
            if (!string.IsNullOrWhiteSpace(Keyword))
            {
                Keyword = Keyword.ToLower();
                services = services.Where(s => ((!string.IsNullOrEmpty(s.Name) && s.Name.ToLower().Contains(Keyword)) || 
                                                (!string.IsNullOrEmpty(s.Title) && s.Title.ToLower().Contains(Keyword)) ||
                                                (s.PlaceTrips is not null&& s.PlaceTrips.Any(p => p.PlaceLocation.ToLower().Contains(Keyword))))).ToList();

            }
           
            //add places or not???
            var servicesDTO = services.Select(s => new ServiceDTO()
            {
                Name = s.Name,
                Title= s.Title,
                Price= s.Price,
                Discount= s.Discount,
                Description= s.Description,
                Images = s.Images,
                ServiceType=s.ServiceType
            });

            return Ok(servicesDTO);
        }














        //public IActionResult ServiceSearch(string? ServiceSearchByName)
        //{
        //    IEnumerable<Service> services;
        //    if (string.IsNullOrWhiteSpace(ServiceSearchByName))
        //    {
        //        services = _unitofWork.Services.GetAllServices();
        //    }
        //    else
        //    {
        //        services = _unitofWork.Services.GetAllServices();

        //    }

        //    var servicesDTO = services.Select(s => new ServiceDTO()
        //    {
        //        ServiceType = s.ServiceType.ToString(),
        //        Title = s.Title,
        //        Description = s.Description,
        //        Price = s.Price,
        //        Discount = s.Discount,
        //        Images = s.Images,
        //    });
        //    return Ok(servicesDTO);

        //} 
        #endregion

        #region TopRated Services Home Page
        [HttpGet("TopRated")]
        //one srvice -> many booking
        //one booking -> one review
        //one review -> one rating
        public async Task<IActionResult> TopRatedServices()
        {
            var services = _unitofWork.Services.GetAllServices(true);
            var topRatedServices = services.Where(s => s.Bookings.Any(b => b.Review != null))
                                          .Select(s => new
                                          {
                                              service = s,
                                              AverageRating = s.Bookings.Where(b => b.Review is not null)
                                                                        .Average(b => b.Review.Rating)
                                          })
                                          .OrderByDescending(x => x.AverageRating) // Top rated first
                                          .Take(5)
                                          .Select(x => new ServiceTopRatedDTO
                                          {
                                              Name = x.service.Name,
                                              Title = x.service.Title,
                                              Price = x.service.Price,
                                              Discount = x.service.Discount,
                                              Description = x.service.Description,
                                              Images = x.service.Images,
                                              ServiceType = x.service.ServiceType.ToString(),
                                              AverageRating = x.AverageRating
                                          })
                                         .ToList();
            return Ok(topRatedServices);
        }
        #endregion

    }
}
