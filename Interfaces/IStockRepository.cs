using StockApp.Dtos.Stock;
using StockApp.Helpers;
using StockApp.Models;

namespace StockApp.Interfaces
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync(QueryObject query);
        Task<Stock?> GetByIdAsync(int id);
        Task<Stock?> GetBySymbolAsync(string symbol);
        /*Task AddAsync(Stock stock);
        Task SaveChangesAsync();*/

        Task<Stock> CreateAsync(Stock stock);

        Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto updateDto);
        Task<Stock?> DeleteByIdAsync(int id);

        Task<bool> StockExists(int id);
    }
}
