using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class PricingVm
{
    public List<PricingService> PricingServices { get; set; }
     public List<Pricing> Pricings { get; set; }
     public List<Service> Services { get; set; }
}