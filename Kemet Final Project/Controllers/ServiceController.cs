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
        public IActionResult GetAllService()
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
            else if (userRole == "Admin")
            {
                services = _unitofWork.Services.GetAllServices().Where(s => s.ApprovedById == userId);

            }

            var servicesDTO = services.Select(s => new ServiceDTO()
            {
                ServiceType = s.ServiceType.ToString(),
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
        public IActionResult ServiceDetails(int id)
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



        #region Add new service to database 
        [HttpPost]
        public async Task<IActionResult> AddNewServiceAsync(NewServiceDTO newServiceDTO)
        {
            Service newService = new Service()
            {
                Name = newServiceDTO.Name,
                Title = newServiceDTO.Title,
                Description = newServiceDTO.Description,
                Price = newServiceDTO.Price,
                Discount = newServiceDTO.Discount,
                MinAge = newServiceDTO.MinAge,
                Amount = newServiceDTO.Amount,
                StartDate = newServiceDTO.StartDate,
                EndDate = newServiceDTO.EndDate,
                ProviderId = newServiceDTO.ProviderId,
                Images = newServiceDTO.Images

            };
            _unitofWork.Services.AddNewService(newService);
            int result = await _unitofWork.SaveAsync();
            return Ok(result > 0 ? "Save Successfully" : "Do Not Save");
        }
        #endregion

        [HttpPut("{id}")]
        //[Authorize(Roles ="Admin")]
        public async Task<IActionResult> ApprovedService(int id ,[FromBody] UpdateApprovedService updateApprovedService)
        {
            //var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            //var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var serviceById = _unitofWork.Services.GetServiceById(id);
            if (serviceById is null) return BadRequest();
            Service service = new Service()
            {
                Name = serviceById.Name,
                Title = serviceById.Title,
                Description = serviceById.Description,
                Price = serviceById.Price,
                Discount = serviceById.Discount,
                MinAge = serviceById.MinAge,
                Amount = serviceById.Amount,
                StartDate = serviceById.StartDate,
                EndDate = serviceById.EndDate,
                ProviderId = serviceById.ProviderId,
                Images = serviceById.Images,
                ApprovedById = serviceById.ApprovedById,
            };
            _unitofWork.Services.UpdateService(service);
            int result=await _unitofWork.SaveAsync();

            return Ok(result > 0 ? "Now the service is Approved successfully":"Sorry Not Saved");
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




    }
}
