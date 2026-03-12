using Microsoft.EntityFrameworkCore;
using AgenciaWeb.Models; 
namespace AgenciaWeb.Data; 
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Vehiculo> Vehiculos { get; set; }
}