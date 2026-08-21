using FX_BusinessLogic;
using FX_Dtos;
using FX_Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace FX_Web.Pages.Rate
{
    public class MonitorModel(ICurrencyRepo currencyRepo, IFrankfurterService frankfurterService) : PageModel
    {
        private readonly ICurrencyRepo _currencyRepo = currencyRepo;
        private readonly IFrankfurterService _frankfurterService = frankfurterService;

        [BindProperty(SupportsGet = true)]
        public List<CurrencyItemDto> Currencies { get; set; } = new();
        public string? ErrorCurrencyCode { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            var search = new CurrencySearchDto { };
            Currencies = [.. await _currencyRepo.GetListCurrency(search)];

            if (Currencies.Count != 0)
            {
                var latestRates = await _frankfurterService.GetLatestPerTHBAsync();
                foreach (var currency in Currencies)
                {
                    var key = currency.Currency_Code.ToUpper();
                    if (latestRates!.Rates.TryGetValue(key, out var rate))
                    {
                        currency.Rate = rate;
                    }
                    currency.Rate_Date = latestRates!.Date;
                }
            }
            //Stored value
            TempData["RefreshList"] = JsonSerializer.Serialize(Currencies);
        }

        public async Task<IActionResult> OnPostRefreshAllAsync()
        {
            string strNow = DateTime.Now.ToString("yyyy-MM-dd");
            string strNowDiff7 = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");

            string strDateCompare = GetPreviousBusinessDate();

            var search = new CurrencySearchDto { };
            Currencies = [.. await _currencyRepo.GetListCurrency(search)];

            try
            {
                if (Currencies.Count != 0)
                {
                    var betweenRates = (await _frankfurterService.GetLatestCurrencyBetweenDateAllAsync(strNowDiff7, strNow))?.Rates.
                                  FirstOrDefault(i => i.Key.Equals(strDateCompare)).Value;
                    var latestRates = await _frankfurterService.GetLatestPerTHBAsync();

                    foreach (var currency in Currencies)
                    {
                        var key = currency.Currency_Code.ToUpper();
                        if (latestRates!.Rates.TryGetValue(key, out var rateLatest))
                        {
                            currency.Rate = rateLatest;
                        }
                        currency.Rate_Date = latestRates!.Date;

                        if (betweenRates!.TryGetValue(key, out var rate))
                        {
                            //update flag
                            var diffPercent = Math.Abs((currency.Rate ?? 0) - rate) / rate * 100;
                            currency.Is_Refresh_Rate = diffPercent >= 1;
                        }
                    }

                    //Stored value
                    TempData["RefreshList"] = JsonSerializer.Serialize(Currencies);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostRefreshRateBySymbolAsync(string currencyCode)
        {
            string strNow = DateTime.Now.ToString("yyyy-MM-dd");
            string strNowDiff7 = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");

            string strDateCompare = GetPreviousBusinessDate();

            var search = new CurrencySearchDto { };
            List<CurrencyItemDto> refreshList = new();
            if (TempData["RefreshList"] == null)
            {
                refreshList = [.. await _currencyRepo.GetListCurrency(search)];
            }
            else
            {
                string json = TempData.Peek("RefreshList")?.ToString() ?? "";
                refreshList = JsonSerializer.Deserialize<List<CurrencyItemDto>>(json) ?? [];
            }

            try
            {
                if (refreshList.Count != 0)
                {
                    var betweenRates = (await _frankfurterService.GetLatestCurrencyBetweenDateBySymbolAsync(strNowDiff7, strNow, currencyCode))?.Rates.
                                  FirstOrDefault(i => i.Key.Equals(strDateCompare)).Value;
                    var latestRates = await _frankfurterService.GetLatestPerTHBAsync();

                    foreach (var currency in refreshList)
                    {
                        if (currency.Currency_Code.Equals(currencyCode) && betweenRates!.TryGetValue(currencyCode, out var rate))
                        {
                            //update flag
                            var diffPercent = Math.Abs((currency.Rate ?? 0) - rate) / rate * 100;
                            currency.Is_Refresh_Rate = diffPercent >= 1;
                        }
                    }

                    //Stored value
                    TempData["RefreshList"] = JsonSerializer.Serialize(refreshList);
                }
            }
            catch (Exception ex)
            {
                ErrorCurrencyCode = currencyCode;
                ErrorMessage = ex.Message;
            }

            Currencies = refreshList;

            return Page();
        }

        private static string GetPreviousBusinessDate()
        {
            for (int i = 7; i >= 1; i--)
            {
                var date = DateTime.Now.AddDays(-i);

                if (date.DayOfWeek != DayOfWeek.Saturday &&
                    date.DayOfWeek != DayOfWeek.Sunday)
                {
                    return date.ToString("yyyy-MM-dd");
                }
            }

            return DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
        }
    }
}
