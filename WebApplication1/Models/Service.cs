namespace WebApplication1.Models;

public class Service
{
    public int Id { get; set; }
    public string Title { get; set; }
    public List<PricingService> PricingServices { get; set; }
}