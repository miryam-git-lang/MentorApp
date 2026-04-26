using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class AppDbContext :DbContext
{
    public DbSet<Slider>  Sliders { get; set; }
    public DbSet<WhyUs> WhyUses { get; set; }
    public DbSet<Feature> Features { get; set; }
    public DbSet<Pricing> Pricings { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<PricingService> PricingServices { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<PricingService>().HasKey(cs => new { cs.ServiceId, cs.PricingId });
    }
}