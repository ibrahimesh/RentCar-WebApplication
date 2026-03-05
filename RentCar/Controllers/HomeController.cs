using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentCar.Data;
using RentCar.Models;
using System;
using System.Diagnostics;


namespace RentCar.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContex _dbContext;

        public HomeController(AppDbContex dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _dbContext.Cars.ToListAsync();
            var categories = await _dbContext.Categories.ToListAsync();

            var carModel = new HomeViewModel
            {
                Cars = cars,
                Categories = categories,
            };

            return View(carModel);
        }
    }
}
