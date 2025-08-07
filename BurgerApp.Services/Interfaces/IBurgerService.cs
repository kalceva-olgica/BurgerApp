using BurgerApp.Dtos.Dtos;
using BurgerApp.Dtos.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BurgerApp.Services.Interfaces
{
   public interface IBurgerService
    {
        List<BurgerDto> GetAllBurgers();
        void EditBurger(EditBurgerVM editBurger, int burgerId);
        BurgerDto GetBurger(int id);
        void RemoveBurger(int id);
        void AddBurger(CreateBurgerVM createBurger);
    }
}
