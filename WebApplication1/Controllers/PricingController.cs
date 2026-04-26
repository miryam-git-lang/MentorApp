using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers;

public class PricingController(AppDbContext appDbContext) : Controller
{
    public IActionResult Index()
    {
        var pricing = appDbContext.Pricings.ToList();

        var services = appDbContext.Services.ToList(); // 👈 ВАЖНО

        var pricingServices = appDbContext.PricingServices.ToList();

        PricingVm pricingVm = new PricingVm()
        {
            Pricings = pricing,
            Services = services,                 
            PricingServices = pricingServices    
        };

        return View(pricingVm);
    }
}