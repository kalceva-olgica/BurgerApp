using BurgerApp.Dtos.Dtos;

namespace BurgerApp.Dtos.ViewModels
{
    public class HomeVM
    {
        public BurgerDto MostPopularBurger { get; set; }
        public int NumberOfOrders { get; set; }
        public double AveragePriceOfOrder { get; set; }
    }
}
