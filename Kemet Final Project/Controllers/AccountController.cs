using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;

        public AccountController(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            this.userManager = userManager;
            this.configuration = configuration;
        }

        [HttpPost("Auth/Tourist")]
        public async Task<ActionResult<GeneralResponse<RegisterDTO>>> RegisterTourist(RegisterDTO userDTO)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(new GeneralResponse<RegisterDTO>
                {
                    Success = false,
                    Message = "Validation Failed",
                    Data = userDTO,
                    Errors = errors
                });
            }

            var user = new ApplicationUser
            {
                FirstName = userDTO.FirstName,
                LastName = userDTO.LastName,
                Email = userDTO.Email,
                UserName = userDTO.UserName,
                PhoneNumber = userDTO.PhoneNumber,
                Country = userDTO.Country,
                SSN = userDTO.SSN
            };

            var result = await userManager.CreateAsync(user, userDTO.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "Tourist");
                var Claims = new List<Claim>();
                Claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
                Claims.Add(new Claim(ClaimTypes.Email, user.Email));
                Claims.Add(new Claim(ClaimTypes.Role, "Tourist"));

                await userManager.AddClaimsAsync(user, Claims);
                return CreatedAtAction(nameof(Login), new GeneralResponse<RegisterDTO>
                {
                    Success = true,
                    Message = "Account Created Successfully"
                });
            }

            var identityErrors = result.Errors.Select(e => e.Description);

            return BadRequest(new GeneralResponse<RegisterDTO>
            {
                Success = false,
                Message = "Unable to Create Account",
                Data = userDTO,
                Errors = identityErrors
            });
        }

        [HttpPost("Auth/Profider")]
        public async Task<ActionResult<GeneralResponse<RegisterProviderDTO>>> RegisterProvider(RegisterProviderDTO userDTO)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(new GeneralResponse<RegisterProviderDTO>
                {
                    Success = false,
                    Message = "Validation Failed",
                    Data = userDTO,
                    Errors = errors
                });
            }

            var user = new ApplicationUser
            {
                FirstName = userDTO.FirstName,
                LastName = userDTO.LastName,
                Email = userDTO.Email,
                UserName = userDTO.UserName,
                PhoneNumber = userDTO.PhoneNumber,
                Country = userDTO.Country,
                SSN = userDTO.SSN,
                CertificateTitle = userDTO.CertificateTitle,
                CertificateImage = userDTO.CertificateImage,
                ExperienceYears = userDTO.ExperienceYears,
                WorkingStart = userDTO.WorkingStart,
                WorkingEnd = userDTO.WorkingEnd,
                WorkingDays = string.Join("|", userDTO.WorkingDays),
                Documents = userDTO.Documents,
                ServiceProvider = userDTO.ServiceProvider
            };

            var result = await userManager.CreateAsync(user, userDTO.Password);

            if (result.Succeeded)
            {
                var userClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Email, user.Email)
                };

                string claim = userDTO.ServiceProvider == Kemet.BusinessLayer.Models.ServiceProvider.Freelancer
                    ? "Freelancer"
                    : userDTO.ServiceProvider == Kemet.BusinessLayer.Models.ServiceProvider.TravelAgency
                    ? "TravelAgency"
                    : "Unknown";

                await userManager.AddToRoleAsync(user, "Provider");
                userClaims.Add(new Claim(ClaimTypes.Role, "Provider"));
                userClaims.Add(new Claim("ServiceProvider", claim));

                await userManager.AddClaimsAsync(user, userClaims);

                return CreatedAtAction(nameof(Login), new GeneralResponse<RegisterProviderDTO>
                {
                    Success = true,
                    Message = "Account Created Successfully"
                });
            }

            var identityErrors = result.Errors.Select(e => e.Description);

            return BadRequest(new GeneralResponse<RegisterProviderDTO>
            {
                Success = false,
                Message = "Unable to Create Account",
                Data = userDTO,
                Errors = identityErrors
            });
        }

        [HttpPost("Login")]
        public async Task<ActionResult<GeneralResponse<string>>> Login(LoginDTO userDTO)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser? user = await userManager.FindByNameAsync(userDTO.Username);
                if (!(user is null))
                {
                    if (await userManager.IsLockedOutAsync(user))
                    {
                        return Unauthorized(new GeneralResponse<string>
                        {
                            Success = false,
                            Message = "Account is locked"
                        });
                    }
                    bool isAuthanticated = await userManager.CheckPasswordAsync(user, userDTO.Password);
                    if (isAuthanticated)
                    {
                        await userManager.ResetAccessFailedCountAsync(user);

                        #region Token
                        //Token 
                        var userClaims = await userManager.GetClaimsAsync(user);
                        userClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                        userClaims.Add(new Claim(JwtRegisteredClaimNames.Sub, user.Id));  
                        userClaims.Add(new Claim(JwtRegisteredClaimNames.Aud, configuration["JWT:Audience"]));   
                        userClaims.Add(new Claim(JwtRegisteredClaimNames.Iss, configuration["JWT:Author"]));
                        var Configurekey = configuration["JWT:Key"];

                        var keyInByte = Encoding.ASCII.GetBytes(Configurekey);
                        SymmetricSecurityKey key = new SymmetricSecurityKey(keyInByte);
                        SigningCredentials signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                        var jwt = new JwtSecurityToken(
                            claims: userClaims,
                            signingCredentials: signingCredentials,
                            notBefore: DateTime.Now,
                            expires: DateTime.Now.AddMinutes(30));

                        JwtSecurityTokenHandler jwtHandler = new JwtSecurityTokenHandler();
                        string token = jwtHandler.WriteToken(jwt);

                        #endregion

                        return Ok(new TokenDTO
                        {
                            Token = token,
                            ExpiryDate = jwt.ValidTo
                        });
                    }
                    await userManager.AccessFailedAsync(user);
                }
                return Unauthorized(new GeneralResponse<string>
                {
                    Success = false,
                    Message = "Username or Password is incorrect"
                });
            }

            return BadRequest(new GeneralResponse<string>
            {
                Success = false,
                Message = "Invalid Login",
                Errors = ModelState.Values.SelectMany(s => s.Errors).Select(s => s.ErrorMessage)
            });
        }
    }
}
