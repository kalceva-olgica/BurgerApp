using BurgerApp.Dtos.Dtos;
using BurgerApp.Dtos.ViewModels;

namespace BurgerApp.Services.Interfaces
{
   public  interface IOrderService
    {
        List<OrderDto> GetAllOrders();
        void EditOrder(EditOrderVM editOrder, int orderId);
        OrderDto GetOrder(int orderId);
        BurgerDto MostPopularBurger();
        void RemoveOrder(int id);
        void AddOrder(CreateOrderVM createOrder);
        int NumberOfOrders();
        double AverageOrderPrice();
        bool OrderIsDelivered(int id);
    }
}
