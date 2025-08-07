using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BurgerApp.Models;
using BurgerApp.Dtos.ViewModels;
using BurgerApp.Services.Interfaces;

namespace BurgerApp.Controllers;

public class HomeController : Controller
{
    private readonly IOrderService _orderService;
    public HomeController(IOrderService orderService)
    {
        _orderService = orderService;
    }
    public IActionResult Index()
    {
        var homeVM = new HomeVM
        {
            MostPopularBurger = _orderService.MostPopularBurger(),
            //NumberOrOrders = _orderService.NumberOfOrders(),
        };
        return View(homeVM);
    }
}
