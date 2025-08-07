using System.ComponentModel.DataAnnotations;

namespace BurgerApp.Dtos.ViewModels
{
    public class EditOrderVM
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public bool IsDelivered { get; set; } = false;
        [Required]
        public int LocationId { get; set; }
        public List<BurgerOrderVM> BurgerOrders { get; set; } = new List<BurgerOrderVM>();
    }
}
