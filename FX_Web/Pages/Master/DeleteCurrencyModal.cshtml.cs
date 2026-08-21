using FX_BusinessLogic;
using FX_Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FX_Web.Pages.Master
{
    public class DeleteCurrencyModalModel(ICurrencyRepo currencyRepo) : PageModel
    {
        [BindProperty]
        public DeleteCurrencyInputModel Input { get; set; } = new();
        public void OnGet(int id = 0, string code = "", string name = "")
        {
            Input = new DeleteCurrencyInputModel
            {
                Id = id,
                Code = code,
                Name = name
            };
        }

        public async Task<IActionResult> OnPostDelete()
        {
            if (!ModelState.IsValid)
            {
                return RedirectToPage("/Error");
            }

            bool isResult = await currencyRepo.DeleteCurrency(Input.Code, 1);

            if (isResult)
            {
                return RedirectToPage("/Master/Currency");
            }
            else
            {
                return RedirectToPage("/Error");
            }
        }

        public class DeleteCurrencyInputModel
        {
            public int Id { get; set; }
            public string Code { get; set; } = string.Empty;
            public string? Name { get; set; } = string.Empty;
        }

    }
}
