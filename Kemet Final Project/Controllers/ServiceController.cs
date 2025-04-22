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

        
        #region GetAllServices
        [HttpGet]
        [Authorize]
        //controller -> unitofwork -> repository-> dbcontext 
        public async Task<IActionResult> GetAllService(int PageNumber =1 , int PageSize =3)
        {
            IEnumerable<Service> services = new List<Service>();
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            IEnumerable<ServiceDTO> servicesDTO = new List<ServiceDTO>();
            if (userRole == "Tourist")
            {
                services = _unitofWork.Services.GetAllServices().Where(s => s.Status == (Status)2); // (1)-> pending (not completing yet)
                servicesDTO = services.Select(s => new ServiceDTO()
                {
                    Name = s.Name,
                    ServiceType = s.ServiceType,
                    Description = s.Description,
                    Price = s.Price,
                    Discount = s.Discount,
                    Images = s.Images,
                });
                return Ok(servicesDTO); 
            }
            else if (userRole == "Provider")
            {
                services = _unitofWork.Services.GetAllServices().Where(s => s.ProviderId == userId);
            }
            else //if (userRole == "Admin")
            {
                services = _unitofWork.Services.GetAllServices();
               
            }
            servicesDTO = services.Select(s => new ServiceDTO()
            {
                Name = s.Name,
                ServiceType = s.ServiceType,
                Description = s.Description,
                Price = s.Price,
                Discount = s.Discount,
                Images = s.Images,
                Status = s.Status,
            });

            servicesDTO= servicesDTO.Skip((PageNumber - 1)*PageSize)
                                    .Take(PageSize)
                                    .ToList();

            return Ok(servicesDTO);


        }
        #endregion


        #region Detials of service
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> ServiceDetails(int id)
        {
            var service = _unitofWork.Services.GetServiceById(id);
            if (service == null)
                return NotFound($"Service with ID {id} not found.");
            ServiceDetialsDTO serviceDto = new ServiceDetialsDTO()
            {
                Name = service.Name,
                Description = service.Description,
                Price = service.Price,
                Discount = service.Discount,
                Images = service.Images,
                MinAge = service.MinAge,
                Amount = service.Amount,
                ServiceType = service.ServiceType,
                StartDate = service.StartDate,
                EndDate = service.EndDate,
                ProviderName=service.Provider.UserName??"No Name",
                //Places = service.Places.Select(s => s.Location).ToList(),
                //AverageRating = service.Bookings.Where(b => b.Review != null).Average(b => b.),
                TotalReviews = service.Bookings.Count(b => b.Review != null),
            };
            //service -> places{
            //                  location
             //                   order
               //                 id
               //                  service
            //                 }
            //serviceDTO -> places{
            //                    location
            //                     order
            //                     }
            foreach(var place in service.Places)
            {
                serviceDto.Places.Add(new PlaceDTO()
                {
                     Location=place.Location,
                      Order=place.Order
                });
            }
            return Ok(serviceDto);
        }
        #endregion

        //Done
        #region Add new service to database 
        [HttpPost]
        [Authorize(Roles ="Provider")]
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
                ProviderId = User.FindFirst(s => s.Type == ClaimTypes.NameIdentifier).Value,
                Name = newServiceDTO.Name,
                Description = newServiceDTO.Description,
                Price = newServiceDTO.Price,
                Discount = newServiceDTO.Discount,
                MinAge = newServiceDTO.MinAge,
                Amount = newServiceDTO.Amount,
                StartDate = newServiceDTO.StartDate,
                EndDate = newServiceDTO.EndDate,
                Images = newServiceDTO.Images,
                ServiceType=newServiceDTO.ServiceType,              
                Places = newServiceDTO.Places.Select(p => new Place()
                {
                    Location = p.Location,
                    Order = p.Order,
                }).ToList()
            };
            foreach (var place in newService.Places)
            {
                place.Service = newService;
            }

            _unitofWork.Services.AddNewService(newService);
            int result = await _unitofWork.SaveAsync();
            return Ok(result > 0 ? "Save Successfully" : "Do Not Save");
        }
        #endregion

        //Done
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
                                                (s.Places is not null&& s.Places.Any(p => p.Location.ToLower().Contains(Keyword))))).ToList();

            }
           
            var servicesDTO = services.Select(s => new ServiceDTO()
            {
                Name = s.Name,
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
