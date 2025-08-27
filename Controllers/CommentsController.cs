using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using testowy.Dtos.Comment;
using testowy.Extensions;
using testowy.Helpers;
using testowy.Interfaces;
using testowy.Mappers;
using testowy.Models;

namespace testowy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IStockRepository _stockRepo;
        private readonly UserManager<User> _userManager;
        private readonly IFMPService _fmpService;
        public CommentsController(ICommentRepository commentRepo, IStockRepository stockRepo, 
            UserManager<User> userManager, IFMPService fmpService)
        {
            _commentRepo = commentRepo;
            _stockRepo = stockRepo;
            _userManager = userManager;
            _fmpService = fmpService;
        } 

        [HttpGet]
        public async Task<ActionResult<List<CommentDto>>> GetAll([FromQuery] CommentQuery query)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);
            var comments = await _commentRepo.GetAllAsync(query);

            return Ok(comments.Select(c => c.ToDto()));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CommentDto>> GetById([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comment = await _commentRepo.GetByIdAsync(id);

            return (comment is null) ? NotFound() : Ok(comment.ToDto());
        }

        [HttpPost("${name:alpha}")]
        [Authorize]
        public async Task<ActionResult<CommentDto>> Create([FromRoute] string name, CreateCommentDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var stock = await _stockRepo.GetByNameAsync(name);
            if (stock is null)
            {
                stock = await _fmpService.FindStockByNameAsync(name);
                if (stock is null)
                    return BadRequest("Stock does not exist");
                
                await _stockRepo.CreateAsync(stock); 
            }
                

            var username = User.GetUsername();
            var user = await _userManager.FindByNameAsync(username);

            if (user is null)
                return BadRequest("Could not find user by given name");

            var comment = request.ToEntity(stock.Id);
            comment.UserId = user.Id;

            await _commentRepo.CreateAsync(comment);

            return CreatedAtAction(nameof(GetById), new { id = comment.StockId }, comment.ToDto());
        }

        [HttpPut("${id:int}")]
        [Authorize]
        public async Task<ActionResult<CommentDto>> Update([FromRoute] int id, [FromBody] UpdateCommentDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comment = await _commentRepo.UpdateAsync(id, request.ToEntity());

            return (comment is null) ? NotFound() : Ok(comment.ToDto());
        }

        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comment = await _commentRepo.DeleteAsync(id);

            return (comment is null) ? NotFound() : NoContent();
        }
    }
}
