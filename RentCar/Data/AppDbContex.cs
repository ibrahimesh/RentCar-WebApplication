using Microsoft.EntityFrameworkCore;
using RentCar.Data.Entity;

namespace RentCar.Data
{
    public class AppDbContex : DbContext
    {


        public AppDbContex(DbContextOptions<AppDbContex> options) : base(options)
        {
        }
        public DbSet<Car> Cars { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
    }
}
