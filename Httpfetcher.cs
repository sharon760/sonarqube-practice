using System.Net.Http;
using System.Threading.Tasks;

namespace App
{
    public class HttpFetcher
    {
        private readonly HttpClient _http = new HttpClient();

        public async Task<string> GetTextAsync(string url)
        {
            // No timeout set (bad practice)
            return await _http.GetStringAsync(url);
        }
    }
}
