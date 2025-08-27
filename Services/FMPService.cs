using Newtonsoft.Json;
using testowy.Dtos.Stock;
using testowy.Interfaces;
using testowy.Mappers;
using testowy.Model;

namespace testowy.Services
{
    public class FMPService : IFMPService
    {   
        private HttpClient _httpClient;
        private IConfiguration _config;
        public FMPService(HttpClient httpClient, IConfiguration config) 
        { 
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<Stock?> FindStockByNameAsync(string name)
        {
            try
            {
                var result = await _httpClient.GetAsync($"https://financialmodelingprep.com/api/v3/profile/{name}?apikey={_config["FMPKey"]}");

                if (!result.IsSuccessStatusCode)
                    return null;
                
                var content = await result.Content.ReadAsStringAsync();
                var tasks = JsonConvert.DeserializeObject<FMPStock[]>(content);
                var stock = tasks?.FirstOrDefault();

                return stock?.ToEntity();
            } 
            catch (Exception e)
            {
                Console.WriteLine(e);
                return null;
            }
        }
    }
}
