using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BurgerApp.Dtos.ViewModels
{
    public class CreateOrderVM
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Address { get; set; }
        public bool IsDelivered { get; set; } = false;
        [Required]
        public int LocationId { get; set; }
        public List<BurgerOrderVM> BurgerOrders { get; set; } = new List<BurgerOrderVM>();
    }
}
