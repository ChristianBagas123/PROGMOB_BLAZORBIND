using BlazingPizza.Backend.Models;

namespace BlazingPizza.Backend.Data
{
    public interface ISpecials
    {
        Task<IEnumerable<PizzaSpecial>> GetSpecials();
    }
}
