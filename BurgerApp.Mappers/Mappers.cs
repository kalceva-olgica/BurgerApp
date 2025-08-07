using BurgerApp.Domain;
using BurgerApp.Dtos.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BurgerApp.Mappers
{
    public static class MapperExtensions
    {
        public static BurgerDto Map(this Burger burger)
        {
            return new BurgerDto
            {
                Id = burger.Id,
                Name = burger.Name,
                Price = burger.Price,
                IsVegetarian = burger.IsVegetarian,
                IsVegan = burger.IsVegan,
                HasFries = burger.HasFries,
            };
        }
        public static OrderDto Map(this Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                FullName = order.FullName,
                Address = order.Address,
                IsDelivered = order.IsDelivered,
                Location = order.Location,
                LocationId = order.LocationId,
                OrderBurgers = order.OrderBurgers.Select(ob => new OrderBurgerDto
                {
                    BurgerId = ob.BurgerId,
                    Quantity = ob.Quantity,
                    Burger = ob.Burger
                }).ToList()
            };
        }

        public static LocationDto Map(this Location location)
        {
            return new LocationDto
            {
                Id = location.Id,
                Name = location.Name,
                Address = location.Address,
                OpensAt = location.OpensAt,
                ClosesAt = location.ClosesAt
            };
        }
    }
}
