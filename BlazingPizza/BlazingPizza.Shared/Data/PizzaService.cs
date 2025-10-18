using BlazingPizza.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

namespace BlazingPizza.Shared.Data
{
    public class PizzaService
    {
        private readonly HttpClient _http;

        // Suntikkan HttpClient
        public PizzaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<Pizza[]> GetPizzasAsync()
        {
            // Ambil data dari file pizzas.json yang dilayani oleh server
            return await _http.GetFromJsonAsync<Pizza[]>("pizzas.json");
        }
    }
}
