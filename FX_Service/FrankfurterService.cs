using FX_Dtos.Helpers;
using FX_Dtos.Services;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Net.Http.Json;

namespace FX_Services
{
    public class FrankfurterService : IFrankfurterService
    {
        private readonly HttpClient _httpClient;
        private readonly FrankfurterConfig _config;

        public FrankfurterService(HttpClient httpClient, IOptions<ServiceConfig> config)
        {
            _httpClient = httpClient;
            _config = config.Value.Frankfurter;

            if (_httpClient.BaseAddress == null && !string.IsNullOrEmpty(_config.Endpoint))
            {
                _httpClient.BaseAddress = new Uri(_config.Endpoint);
            }
        }

        public async Task<Frankfurter.RespDto?> GetLatestPerTHBAsync()
        {
            string? relativeUrl = _config.Method.GetLatestPerTHB;
            return await _httpClient.GetFromJsonAsync<Frankfurter.RespDto?>(relativeUrl);
        }

        public async Task<Frankfurter.RespDto?> GetLatestPerTHBByCurrencyAsync(string symbols)
        {
            string? relativeUrl = string.Format(_config.Method.GetLatestPerTHBByCurrency, symbols);
            return await _httpClient.GetFromJsonAsync<Frankfurter.RespDto?>(relativeUrl);
        }

        public async Task<Frankfurter.RespDto?> GetAllCurrencyAsync()
        {
            string? relativeUrl = _config.Method.GetAllCurrency;
            return await _httpClient.GetFromJsonAsync<Frankfurter.RespDto?>(relativeUrl);
        }

        public async Task<Frankfurter.RespDto?> GetLatestCurrencyByDateAsync(string date, string symbol)
        {
            var relativeUrl = string.Format(_config.Method.GetLatestCurrencyByDate, date, symbol);
            return await _httpClient.GetFromJsonAsync<Frankfurter.RespDto?>(relativeUrl);
        }

        public async Task<Frankfurter.RespBetweenDto?> GetLatestCurrencyBetweenDateAllAsync(string startDate, string endDate)
        {
            string? relativeUrl = string.Format(_config.Method.GetLatestCurrencyBetweenDateAll, startDate, endDate);
            return await _httpClient.GetFromJsonAsync<Frankfurter.RespBetweenDto?>(relativeUrl);
        }

        public async Task<Frankfurter.RespBetweenDto?> GetLatestCurrencyBetweenDateBySymbolAsync(string startDate, string endDate, string symbol)
        {
            string? relativeUrl = string.Format(_config.Method.GetLatestCurrencyBetweenDateBySymbol, startDate, endDate, symbol);
            return await _httpClient.GetFromJsonAsync<Frankfurter.RespBetweenDto?>(relativeUrl);
        }
    }
}
