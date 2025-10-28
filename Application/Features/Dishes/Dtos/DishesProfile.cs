using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Features.Dishes.Commands.CreateDish;
using AutoMapper;
using Domain.Entites;

namespace Application.Features.Dishes.Dtos
{
    public class DishesProfile : Profile
    {
        public DishesProfile()
        { 
            CreateMap<Dish, DishDto>();
            CreateMap<CreateDishCommand , Dish>();
        }
    }
}
