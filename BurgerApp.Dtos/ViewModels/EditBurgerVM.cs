using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BurgerApp.Dtos.ViewModels
{
    public class EditBurgerVM
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public double Price { get; set; }
        [Required]
        public bool IsVegan { get; set; }
        [Required]
        public bool IsVegetarian { get; set; }
        [Required]
        public bool HasFries { get; set; }
    }
}
