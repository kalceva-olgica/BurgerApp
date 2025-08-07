using BurgerApp.Dtos.ViewModels;
using BurgerApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BurgerApp.Controllers
{
    [Route("burgers")]
    public class BurgerController : Controller
    {
        private readonly IBurgerService _burgerService;

        public BurgerController(IBurgerService burgerService)
        {
            _burgerService = burgerService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var burgers = _burgerService.GetAllBurgers();
            return View(burgers);
        }

        [HttpPost("remove")] // burgers/remove
        public IActionResult Remove(int id)
        {
            _burgerService.RemoveBurger(id);
            return RedirectToAction("Index");
        }

        [HttpGet("add")] // burgers/add 
        public IActionResult AddBurger()
        {
            return View("AddBurger");
        }

        [HttpPost("add")] // burgers/add 
        public IActionResult AddBurger(CreateBurgerVM createBurgerVM)
        {
            _burgerService.AddBurger(createBurgerVM);
            return RedirectToAction("Index");
        }

        [HttpGet("edit/{id}")] // burgers/edit/{id}
        public IActionResult EditBurger(int id)
        {
            var burger = _burgerService.GetBurger(id);
            if (burger == null)
            {
                return NotFound();
            }

            var editBurgerVM = new EditBurgerVM
            {
                Id = burger.Id,
                Name = burger.Name,
                Price = burger.Price,
                IsVegan = burger.IsVegan,
                IsVegetarian = burger.IsVegetarian,
                HasFries = burger.HasFries

            };

            return View(editBurgerVM);
        }

        [HttpPost("edit/{id}")]
        public IActionResult EditBurger(EditBurgerVM editBurgerVM)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _burgerService.EditBurger(editBurgerVM, editBurgerVM.Id);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {

                    ModelState.AddModelError("", "An error has occur");
                }
            }

            return View("EditBurger", editBurgerVM);
        }
    }
}
