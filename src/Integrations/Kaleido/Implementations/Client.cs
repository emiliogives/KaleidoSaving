using System.Text.Json.Serialization;
using System.Text.Json;
using System.Text;


namespace KaleidoSavingPlan.Core.Integrations.Kaleido.Implementations
{
    public class Client() : IClient
    {
        private readonly HttpClient _httpClient = new();

        private readonly string serviceApiKey = Environment.GetEnvironmentVariable("CUSTOMCONNSTR_KALEIDO_KEY")!;

        public async Task<HttpResponseMessage?> SendRequestAsync(HttpRequestMessage request)
        {
            request.Headers.Authorization = new("Bearer", serviceApiKey);

            HttpResponseMessage response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                string message = await response.Content.ReadAsStringAsync();
                throw new Exception(message);
            }

            return response;
        }
    }
}
