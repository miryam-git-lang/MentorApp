using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers;

public class HomeController(AppDbContext appDbContext) : Controller
{
    public IActionResult Index()
    {
        var slider = appDbContext.Sliders.FirstOrDefault();
        var whyUses = appDbContext.WhyUses.FirstOrDefault();
        var feature = appDbContext.Features.FirstOrDefault();
        
        HomeVm homeVm = new HomeVm()
        {
            Slider = slider,
            WhyUses = appDbContext.WhyUses.ToList(),
            Features = appDbContext.Features.ToList(),
        };
        return View(homeVm);
    }
    
}
