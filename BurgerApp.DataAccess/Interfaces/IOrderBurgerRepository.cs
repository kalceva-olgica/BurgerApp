using BurgerApp.Domain;

namespace BurgerApp.DataAccess.Interfaces
{
    public interface IOrderBurgerRepository
    {
        void UpdateOrderBurgers(int orderId, List<(int BurgerId, int Quantity)> burgerQuantities);
    }
}
