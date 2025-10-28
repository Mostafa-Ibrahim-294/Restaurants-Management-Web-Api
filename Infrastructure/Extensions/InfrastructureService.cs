using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Contracts.Repositories;
using Domain.Constants;
using Domain.Entites;
using Infrastructure.Authorization;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Seeders;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Infrastructure.Extensions
{
    public static class InfrastructureService
    {
        public static void AddInfrastructureServices(this WebApplicationBuilder builder , IConfiguration configuration)
        {
            builder.Services.AddDbContextPool<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                .EnableSensitiveDataLogging();
            });
          //  builder.Services.Configure<IdentityOptions>(options =>
            //{
              //  options.SignIn.RequireConfirmedEmail = true;
            //});
            builder.Services.AddIdentityApiEndpoints<User>()
                .AddRoles<IdentityRole>()
                .AddClaimsPrincipalFactory<RestaurantsUserClaimsPrincipalFactory>()
                .AddEntityFrameworkStores<AppDbContext>();
            builder.Services.AddScoped<IRestaurantSeeder, RestaurantSeeder>();
            builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
            builder.Services.AddScoped<IDishRepository, DishRepository>();
            builder.Services.AddAuthorizationBuilder()
                .AddPolicy(PolicyConstants.HasNationality, policy => policy.RequireClaim(AppClaimsTypes.Nationality));
        }
    }
}
