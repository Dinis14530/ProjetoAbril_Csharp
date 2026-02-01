using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProjetoAbril.Models;
using System.Text.Json;

namespace ProjetoAbril.Pages
{
    public class PaisesModel : PageModel
    {
            private readonly IHttpClientFactory _httpClientFactory;


            public PaisesModel(IHttpClientFactory httpClientFactory)

            {

                _httpClientFactory = httpClientFactory;

            }


            public List<Pais> Paises { get; set; } = new();


            public async Task OnGetAsync()

            {

                //var client = _httpClientFactory.CreateClient();

                //var response = await client.GetAsync("https://restcountries.com/v3.1/all");

                var client = _httpClientFactory.CreateClient("RestCountries");

                var response = await client.GetAsync("v3.1/all");



                if (response.IsSuccessStatusCode)

                {

                    var json = await response.Content.ReadAsStringAsync();

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                    var dados = JsonSerializer.Deserialize<List<CountryApiResponse>>(json, options);


                    Paises = dados.Select(d => new Pais

                    {

                        OfficialName = d.name?.official,

                        Cca2 = d.cca2,

                        FlagUrl = d.flags?.png

                    }).ToList();

                }

            }
        }
    }
}
