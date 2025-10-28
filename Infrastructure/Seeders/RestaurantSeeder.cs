using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Constants;
using Domain.Entites;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Seeders
{
    internal class RestaurantSeeder : IRestaurantSeeder
    {
        private readonly AppDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        public RestaurantSeeder(AppDbContext context, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _roleManager = roleManager;
        }
        public async Task SeedAsync()
        {
            if (await _context.Database.CanConnectAsync() == false)
            {
                return;
            }
            if (!await _context.Restaurants.AnyAsync())
            {
                var restaurants = GetRestaurants();
                _context.Restaurants.AddRange(restaurants);
                await _context.SaveChangesAsync();
            }
            if (!await _context.Roles.AnyAsync())
            {
                var roles = GetRoles();
                foreach (var role in roles)
                {
                    await _roleManager.CreateAsync(role);
                }
            }
        }
        private IEnumerable<Restaurant> GetRestaurants()
        {
            var restaurants = new List<Restaurant>()
            {
                new Restaurant()
                {
                    Name = "The Gourmet Kitchen",
                    Description = "A fine dining experience with a variety of international cuisines.",
                    Category = "Fine Dining",
                    ContactEmail = "info@gourmetkitchen.com"
                }
            };
            return restaurants;
        }
        private IEnumerable<IdentityRole> GetRoles()
        {
            var roles = new List<IdentityRole>()
            {
                new IdentityRole()
                {
                    Name = Roles.Admin
                },
                new IdentityRole()
                {
                    Name = Roles.User
                },
                new IdentityRole()
                {
                    Name = Roles.Owner
                }
            };
            return roles;
        }
    }
}
