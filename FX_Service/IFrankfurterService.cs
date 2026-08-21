using FX_Dtos.Services;

namespace FX_Services
{
    public interface IFrankfurterService
    {
        Task<Frankfurter.RespDto?> GetLatestPerTHBAsync();
        Task<Frankfurter.RespDto?> GetLatestPerTHBByCurrencyAsync(string symbols);
        Task<Frankfurter.RespDto?> GetAllCurrencyAsync();
        Task<Frankfurter.RespDto?> GetLatestCurrencyByDateAsync(string date, string symbol);
        Task<Frankfurter.RespBetweenDto?> GetLatestCurrencyBetweenDateAllAsync(string startDate, string endDate);
        Task<Frankfurter.RespBetweenDto?> GetLatestCurrencyBetweenDateBySymbolAsync(string startDate, string endDate, string symbol);
    }
}
