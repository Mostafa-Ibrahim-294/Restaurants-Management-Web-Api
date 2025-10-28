using System.IdentityModel.Tokens.Jwt;
using Api.Controllers;
using Api.Extensions;
using Application.Extensions;
using Domain.Entites;
using Infrastructure.Extensions;
using Infrastructure.Persistence;
using Infrastructure.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyModel;
using Microsoft.OpenApi.Models;
using Restaurants.Middlewares;
using Serilog;
using Serilog.Events;
namespace ToDoList
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.AddPresentationServices();
            builder.AddInfrastructureServices(builder.Configuration);
            builder.AddApplicationServices();
            var app = builder.Build();
            app.UseMiddleware<ErrorHandlingMiddleWare>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            // seed data here 
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var seeder = services.GetRequiredService<IRestaurantSeeder>();
                await seeder.SeedAsync();
            }
            app.UseSerilogRequestLogging();

            app.UseHttpsRedirection();
            app.MapGroup("api/identity").MapIdentityApi<User>();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();


            app.Run();
        }
    }
}
