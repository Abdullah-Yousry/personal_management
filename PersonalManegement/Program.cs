
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PersonalManegement.Models;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

namespace PersonalManegement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // DB 
            builder.Services.AddDbContext<AppDbContext>(bld =>
            {
                string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
                bld.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            });

            // Policy Autorization
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminsOnly", builder =>
                {
                    builder.RequireRole(UserRole.Admin.ToString());
                });
            });

            // Authentication Jwt Bearer

            var jwtOption = builder.Configuration.GetSection("Jwt").Get<JwtOptions>();
            builder.Services.AddSingleton(jwtOption); // When any controller need object from JwtOptions send jwtOption
            builder.Services.AddAuthentication()
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, cnfgOpt =>
                {
                    cnfgOpt.SaveToken = true; // For access the token string via a request (httpContext)
                    cnfgOpt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOption.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtOption.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOption.SigningKey)),
                    };

                });

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    // This line converts Enums to Strings in Swagger and API responses
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}