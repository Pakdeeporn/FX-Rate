using FX_Data.Contexts;
using FX_Data.Models;
using FX_Dtos;
using Microsoft.EntityFrameworkCore;

namespace FX_BusinessLogic
{
    public class CurrencyRepo(DBContext context) : ICurrencyRepo
    {
        private readonly DBContext _context = context;

        public async Task<IEnumerable<CurrencyItemDto>> GetListCurrency(CurrencySearchDto search)
        {
            var query = _context.TbCurrency.Where(i => !(i.IsDelete ?? false)).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search.SearchTerm)) 
            {
                query = query.Where(i => i.CurrencyCode.ToUpper().Contains(search.SearchTerm.ToUpper()) || 
                                         (i.CurrencyName ?? "").ToUpper().Contains(search.SearchTerm.ToUpper()));
            } 
            if (search.SelectedStatus != null) 
            {
                query = query.Where(i => i.IsActive.Equals(search.SelectedStatus));
            }

            IEnumerable<CurrencyItemDto> lstCur = await query.Where(i => !(i.IsDelete ?? false)).Select(i => new CurrencyItemDto
            {
                Currency_Id = i.CurrencyId,
                Currency_Code = i.CurrencyCode,
                Currency_Name = i.CurrencyName,
                Is_Active = i.IsActive,
                Created_By = i.CreatedBy,
                Created_Date = i.CreatedDate,
            }).ToListAsync();

            return lstCur;
        }

        public async Task<bool> InsertCurrency(CurrencyItemDto data)
        {
            var exists = await _context.TbCurrency.AnyAsync(x => x.CurrencyCode == data.Currency_Code);
            if (exists)
            {
                return false;
            }

            int maxId = await _context.TbCurrency.Select(i => (int?)i.CurrencyId).MaxAsync() ?? 0;
            int nextId = maxId + 1;

            TbCurrency tbCur = new()
            {
                CurrencyId = nextId,
                CurrencyCode = data.Currency_Code,
                CurrencyName = data.Currency_Name,
                IsActive = data.Is_Active,
                CreatedBy = data.Created_By,
                CreatedDate = DateTime.Now
            };
            await _context.AddAsync(tbCur);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateCurrency(CurrencyItemDto data)
        {
            TbCurrency? tbCur = await _context.TbCurrency.FirstOrDefaultAsync(i => i.CurrencyCode.Equals(data.Currency_Code));

            if (tbCur == null)
                return false;

            tbCur.CurrencyName = data.Currency_Name;
            tbCur.IsActive = data.Is_Active;
            tbCur.UpdatedBy = data.Updated_By;
            tbCur.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCurrency(string curCode, int deletedBy)
        {
            TbCurrency tbCur = await _context.TbCurrency.FirstAsync(i => i.CurrencyCode.Equals(curCode) && !(i.IsDelete ?? false));
            tbCur.DeletedBy = deletedBy;
            tbCur.DeletedDate = DateTime.Now;
            tbCur.IsDelete = true;
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
