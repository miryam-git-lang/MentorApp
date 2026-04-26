using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class HomeVm
{
    public Slider Slider { get; set; }
    public List<WhyUs> WhyUses { get; set; }
    public List<Feature> Features { get; set; }
}