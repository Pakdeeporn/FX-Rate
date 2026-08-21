using System.Text.Json.Serialization;

namespace FX_Dtos.Services
{
    public class Frankfurter
    {
        public class RespDto: DataDto
        {
            [JsonPropertyName("rates")]
            public Dictionary<string, decimal> Rates { get; set; } = new();
        }

        public class RespBetweenDto : DataDto
        {
            [JsonPropertyName("rates")]
            public Dictionary<string, Dictionary<string, decimal>> Rates { get; set; } = new();
        }

        public class DataDto
        {
            [JsonPropertyName("amount")]
            public decimal Amount { get; set; } = 0;

            [JsonPropertyName("base")]
            public string BaseRate { get; set; } = "THB";

            [JsonPropertyName("date")]
            public string Date { get; set; } = string.Empty;
        }
    }
}
