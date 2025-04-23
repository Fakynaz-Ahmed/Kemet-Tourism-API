
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet.BusinessLayer.Repository;
using Kemet.DataAccessLayer.Context;
using Kemet.DataAccessLayer.Repository;
using Kemet_Final_Project.Controllers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Kemet_Final_Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<KemetContext>(
                option => option.UseSqlServer(builder.Configuration.GetConnectionString("con"))
            );
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 5;

                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(20);
            }).AddEntityFrameworkStores<KemetContext>();

            builder.Services.AddAuthentication(option =>
            {
                //check JWT in header
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                //[Authorize]
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;//unauthorize
                option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                var issuer = builder.Configuration["JWT:Author"];
                var Audience = builder.Configuration["JWT:Audience"];
                var key = builder.Configuration["JWT:Key"];
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = Audience,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key))
                };
            });

            builder.Services.AddAuthorization(option =>
            {
                option.AddPolicy("Photographer", policy =>
                {
                    policy
                        .RequireRole("Freelancer")
                        .RequireClaim("ServiceType", "Photographer");
                });
            });

            builder.Services.AddCors(option => option.AddPolicy("myPolicy", option =>
            {
                option.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
            }));

            builder.Services.AddControllers().ConfigureApiBehaviorOptions(option =>
                option.SuppressModelStateInvalidFilter = true
            );

            //builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<IUnitofWork, UnitofWork>();

            #region Fakynaz
            builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
            #endregion

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                //app.MapOpenApi();
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseCors("myPolicy");

            app.MapControllers();

            app.Run();
        }
    }
}
