using Microsoft.EntityFrameworkCore;
using testowy.Data;
using testowy.Dtos.Stock;
using testowy.Extensions;
using testowy.Helpers;
using testowy.Interfaces;
using testowy.Model;

namespace testowy.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDBContext _context;
        public StockRepository(ApplicationDBContext context)
        { 
            _context = context;
        }

        public async Task<Stock> CreateAsync(Stock stock)
        {
            await _context.Stocks.AddAsync(stock);
            await _context.SaveChangesAsync();
            return stock;
        }

        public async Task<Stock?> DeleteAsync(int id)
        {
            var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.Id == id);

            if (stock is null) return null;

            _context.Stocks.Remove(stock);
            await _context.SaveChangesAsync();
            return stock;
        }
        
        public async Task<List<Stock>> GetAllAsync(QueryObject query)
        {
            var stocks = _context.Stocks.Include(s => s.Comments).ThenInclude(a => a.User).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.CompanyName))
                stocks = stocks.Where(s => s.CompanyName.Contains(query.CompanyName));

            if (!string.IsNullOrWhiteSpace(query.Name))
                stocks = stocks.Where(s => s.Name.Contains(query.Name));

            if (!string.IsNullOrWhiteSpace(query.SortBy))
                stocks = stocks.OrderByPropertyName(query.SortBy, query.SortDirection);
            
            var skipNumber = (query.PageNumber - 1) * query.PageSize;

            return await stocks.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        }

        public async Task<Stock?> GetByIdAsync(int id)
        {
            return await _context.Stocks.Include(s => s.Comments).FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Stock?> GetByNameAsync(string name)
        {
            return await _context.Stocks.FirstOrDefaultAsync(s => s.Name == name);
        }

        public async Task<bool> StockExists(int id)
        {
            return await _context.Stocks.AnyAsync(s => s.Id == id);
        }

        public async Task<Stock?> UpdateAsync(int id, UpdateStockDto request)
        {
            var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.Id == id);
            if (stock is null) return null;

            _context.Entry(stock).CurrentValues.SetValues(request);
            await _context.SaveChangesAsync();

            return stock;
        }
    }
}
