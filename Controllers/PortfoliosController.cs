using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using testowy.Extensions;
using testowy.Interfaces;
using testowy.Models;
using testowy.Services;

namespace testowy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortfoliosController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly IStockRepository _stockRepo;
        private readonly IPortfolioRepository _portfolioRepo;
        private readonly IFMPService _fmpService;
        public PortfoliosController(UserManager<User> userManager,
            IStockRepository stockRepo, IPortfolioRepository portfolioRepo,
            IFMPService fmpService)
        {
            _userManager = userManager;
            _stockRepo = stockRepo;
            _portfolioRepo = portfolioRepo;
            _fmpService = fmpService;
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<Portfolio>> Get()
        {
            var username = User.GetUsername();
            var user = await _userManager.FindByNameAsync(username);
            var portfolio = await _portfolioRepo.GetUserPortfolioAsync(user);

            return Ok(portfolio);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] string name)
        {
            var username = User.GetUsername();
            var user = await _userManager.FindByNameAsync(username);
            var stock = await _stockRepo.GetByNameAsync(name);

            if (stock is null)
            {
                stock = await _fmpService.FindStockByNameAsync(name);
                if (stock is null)
                    return BadRequest("Stock does not exist");
                else
                    await _stockRepo.CreateAsync(stock);
            }

            var userPortfolio = await _portfolioRepo.GetUserPortfolioAsync(user);

            if (userPortfolio.Any(p => p.Name.ToLower() == name.ToLower()))
                return BadRequest("Cannot add same stock to portfolio");

            var portfolio = new Portfolio
            {
                StockId = stock.Id,
                UserId = user.Id,
                Stock = stock,
                User = user,
            };

            await _portfolioRepo.CreateAsync(portfolio);

            return Created();
        }

        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> Delete(string name)
        {
            var username = User.GetUsername();
            var user = await _userManager.FindByNameAsync(username);

            var portfolio = await _portfolioRepo.GetUserPortfolioAsync(user);

            var stock = portfolio.Where(s => s.Name.ToLower() == name.ToLower()).FirstOrDefault();

            if (stock is null) return NotFound();

            var removed = await _portfolioRepo.DeleteAsync(user, stock);

            return (removed is null) ? NotFound() : Ok();
        }
    }
}
