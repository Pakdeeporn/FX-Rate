using FX_BusinessLogic;
using FX_Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace FX_Web.Pages.Master
{
    public class CurrencyModalModel(ICurrencyRepo currencyRepo) : PageModel
    {
        private readonly ICurrencyRepo _currencyRepo = currencyRepo;

        [BindProperty]
        public CurrencyInputModel Input { get; set; } = new();

        public void OnGet(int id = 0, string code = "", string name = "", bool isActive = true)
        {
            if (id > 0)
            {
                Input = new CurrencyInputModel
                {
                    Id = id,
                    Code = code,
                    Name = name,
                    IsActive = isActive
                };
            }
            else
            {
                Input = new CurrencyInputModel
                {
                    Id = 0,
                    IsActive = true
                };
            }
        }

        public async Task<IActionResult> OnPostSave()
        {
            if (!ModelState.IsValid)
            {
                return RedirectToPage("/Error");
            }

            var data = new CurrencyItemDto
            {
                Currency_Code = Input.Code.ToUpper(),
                Currency_Name = Input.Name,
                Is_Active = Input.IsActive,
                Created_By = 1,
                Created_Date = DateTime.Now
            };


            bool isResult;
            if (Input.Id > 0)
            {
                //update
                isResult = await _currencyRepo.UpdateCurrency(data);
            }
            else
            {
                //create
                isResult = await _currencyRepo.InsertCurrency(data);
            }

            if (isResult)
            {
                return RedirectToPage("/Master/Currency");
            }
            else 
            {
                return RedirectToPage("/Error");
            }
        }
    }

    public class CurrencyInputModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter currency code")]
        [StringLength(3, ErrorMessage = "Code cannot exceed 3 characters")]
        [RegularExpression(@"^[A-Z]{3}$", ErrorMessage = "Currency code must contain 3 uppercase English letters")]
        public string Code { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string? Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

}
