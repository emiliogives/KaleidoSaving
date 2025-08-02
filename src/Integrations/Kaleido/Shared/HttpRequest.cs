using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace KaleidoSavingPlan.Core.Integrations.Kaleido.Shared
{
    internal static class HttpRequest
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };

        private static readonly string serviceUrl = Environment.GetEnvironmentVariable("KALEIDO_URL")!;

        public static HttpRequestMessage CreateRequestMessage(string path, HttpMethod method, object? unSerializedData = null)
        {
            HttpRequestMessage request = new()
            {
                Method = method,
                RequestUri = new Uri($"{serviceUrl}{path}")
            };

            if (unSerializedData is not null)
            {
                string payload = JsonSerializer.Serialize(unSerializedData, SerializerOptions);
                request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
            }

            return request;
        }
    }
}
