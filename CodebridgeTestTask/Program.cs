
using DogsHouseService.Data;
using DogsHouseService.Model.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using System.Threading.RateLimiting;

namespace CodebridgeTestTask
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddValidatorsFromAssemblyContaining<DogValidator>();
            builder.Services.ConfigureServices(builder.Configuration);
            builder.Services.AddAutoMapper(typeof(Program).Assembly);
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddRateLimiter(options =>
            {
                // Get rate limit from configuration (default: 10 requests per second)
                var requestsPerSecond = builder.Configuration.GetValue<int>("RateLimiting:RequestsPerSecond", 10);

                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: partition => new FixedWindowRateLimiterOptions
                        {
                            AutoReplenishment = true,
                            PermitLimit = requestsPerSecond,
                            Window = TimeSpan.FromSeconds(1)
                        }));

                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.HttpContext.Response.ContentType = "application/json";

                    await context.HttpContext.Response.WriteAsJsonAsync(new
                    {
                        message = "Too many requests. Please try again later.",
                        retryAfter = "1 second"
                    }, cancellationToken: token);
                };
            });
            builder.Services.AddSwaggerGen();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyHeader();
                    policy.AllowAnyMethod();
                    policy.AllowAnyOrigin();
                });
            });
            var app = builder.Build();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseRateLimiter();
            app.UseAuthorization();
            // Simple ping endpoint - returns service identifier
            app.MapGet("/ping", () => "Dogshouseservice.Version1.0.1")
                .WithName("Ping")
                .WithOpenApi();

            app.UseCors("AllowAll");

            app.MapControllers();

            app.Run();
        }
    }
}
