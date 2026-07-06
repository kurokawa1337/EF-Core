using Microsoft.EntityFrameworkCore;

namespace WizardWandsView;

public class WizardContext : DbContext
{
    public DbSet<Wizard> Wizards => Set<Wizard>();
    public DbSet<Wand> Wands => Set<Wand>();
    public DbSet<WizardWand> WizardWands => Set<WizardWand>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=wizards.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WizardWand>()
            .ToView("vw_WizardWands");
    }
}
