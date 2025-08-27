using testowy.Dtos.Stock;
using testowy.Model;

namespace testowy.Mappers
{
    public static class StockMapper
    {
        public static StockDto ToDto(this Stock stock)
        {
            return new StockDto
            {
                Id = stock.Id,
                Name = stock.Name,
                CompanyName = stock.CompanyName,
                Industry = stock.Industry,
                MarketCap = stock.MarketCap,
                LastDiv = stock.LastDiv,
                Purchase = stock.Purchase,
                Comments = stock.Comments.Select(c => c.ToDto()).ToList(),
            };
        }

        public static Stock ToEntity(this StockDto stockDto)
        {
            return new Stock
            {
                Id = stockDto.Id,
                Name = stockDto.Name,
                CompanyName = stockDto.CompanyName,
                Industry = stockDto.Industry,
                MarketCap = stockDto.MarketCap,
                LastDiv = stockDto.LastDiv,
                Purchase = stockDto.Purchase,
            };
        }

        public static Stock ToEntity(this CreateStockDto createStockDto)
        {
            return new Stock
            {
                Name = createStockDto.Name,
                CompanyName = createStockDto.CompanyName,
                Industry = createStockDto.Industry,
                MarketCap = createStockDto.MarketCap,
                LastDiv = createStockDto.LastDiv,
                Purchase = createStockDto.Purchase,
            };
        }

        public static Stock ToEntity(this UpdateStockDto updateStockDto)
        {
            return new Stock
            {
                Name = updateStockDto.Name,
                CompanyName = updateStockDto.CompanyName,
                Industry = updateStockDto.Industry,
                MarketCap = updateStockDto.MarketCap,
                LastDiv = updateStockDto.LastDiv,
                Purchase = updateStockDto.Purchase,
            };
        }

        public static Stock ToEntity(this FMPStock fmpStock)
        {
            return new Stock
            {
                Name = fmpStock.symbol,
                CompanyName = fmpStock.companyName,
                Industry = fmpStock.industry,
                MarketCap = fmpStock.mktCap,
                LastDiv = (decimal)fmpStock.lastDiv,
                Purchase = (decimal)fmpStock.price,
            };
        }
    }
}
