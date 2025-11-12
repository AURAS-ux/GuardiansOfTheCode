using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuardiansOfTheCode.Proxies
{
    public class CardsProxy
    {
        private HttpClient _httpClient;
        private IEnumerable<Card> _cards;
        public CardsProxy() 
        {
            _httpClient = new HttpClient();
        }

        public async Task<IEnumerable<Card>> GetCards()
        {
            if(_cards == null)
            {
                await FetchCards();
                return _cards;
            }
            return _cards;
        }

        private async Task FetchCards()
        {
            var response = await _httpClient.GetAsync("https://localhost:7286/api/cards");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                _cards = Newtonsoft.Json.JsonConvert.DeserializeObject<IEnumerable<Card>>(json);
            }
        }
    }
}
