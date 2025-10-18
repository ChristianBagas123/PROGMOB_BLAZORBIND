using BlazingPizza.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazingPizza.Backend.Data
{
    public class PizzaStoreContext : DbContext
    {
        public PizzaStoreContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<PizzaSpecial> Specials { get; set; } = null!;
    }
}
