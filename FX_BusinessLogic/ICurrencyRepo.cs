using FX_Dtos;

namespace FX_BusinessLogic
{
    public interface ICurrencyRepo
    {
        Task<IEnumerable<CurrencyItemDto>> GetListCurrency(CurrencySearchDto search);
        Task<bool> InsertCurrency(CurrencyItemDto data);
        Task<bool> UpdateCurrency(CurrencyItemDto data);
        Task<bool> DeleteCurrency(string curCode, int deletedBy);
    }
}
