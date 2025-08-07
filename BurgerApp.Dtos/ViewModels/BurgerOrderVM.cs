using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BurgerApp.Dtos.ViewModels
{
    public class BurgerOrderVM
    {
        public int BurgerId { get; set; }
        public string BurgerName { get; set; }
        public int Quantity { get; set; }
    }
}
