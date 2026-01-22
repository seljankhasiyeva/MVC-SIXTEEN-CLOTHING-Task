using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SIXTEEN_CLOTHING.DAL;
using SIXTEEN_CLOTHING.Models;
using SIXTEEN_CLOTHING.ViewModels;

namespace SIXTEEN_CLOTHING.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            HomeVM homeVM = new HomeVM()
            {
                Products = _context.Products.ToList(),
            };
            return View(homeVM);
        }

    }
}
