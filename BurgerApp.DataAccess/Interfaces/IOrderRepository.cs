using BurgerApp.Domain;
using BurgerApp.Dtos.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BurgerApp.DataAccess.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        BurgerDto GetMostPopularBurger();
        int GetTotalOrderCount();
        double GetAverageOrderPrice();
        bool DeliveredOrder(int id);
    }
}
