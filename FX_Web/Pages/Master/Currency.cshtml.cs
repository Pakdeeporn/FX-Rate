using FX_BusinessLogic;
using FX_Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FX_Web.Pages.Master
{
    public class CurrencyModel(ICurrencyRepo currencyRepo) : PageModel
    {
        private readonly ICurrencyRepo _currencyRepo = currencyRepo;

        [BindProperty(SupportsGet = true)]
        public CurrencySearchDto Search { get; set; } = new();
        public List<CurrencyItemDto> Currencies { get; set; } = new();


        public async Task OnGetAsync()
        {
            Currencies = [.. await _currencyRepo.GetListCurrency(Search)];
        }

    }
}
