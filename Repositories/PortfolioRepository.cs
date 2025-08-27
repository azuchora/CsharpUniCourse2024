using Microsoft.EntityFrameworkCore;
using testowy.Data;
using testowy.Interfaces;
using testowy.Mappers;
using testowy.Model;
using testowy.Models;

namespace testowy.Repositories
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationDBContext _context;
        public PortfolioRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Portfolio> CreateAsync(Portfolio portfolio)
        {
            await _context.Portfolios.AddAsync(portfolio);
            await _context.SaveChangesAsync();

            return portfolio;
        }

        public async Task<Portfolio?> DeleteAsync(User user, Stock stock)
        {
            var portfolio = await _context.Portfolios
                .FirstOrDefaultAsync(p => p.UserId == user.Id && p.StockId == stock.Id);

            if (portfolio is null) return null;

            _context.Portfolios.Remove(portfolio);
            await _context.SaveChangesAsync();
            return portfolio;
        }

        public async Task<List<Stock>> GetUserPortfolioAsync(User user)
        {
            return await _context.Portfolios
                .Where(p => p.UserId == user.Id)
                .Select(portfolio => portfolio.Stock).ToListAsync();
        }
    }
}
