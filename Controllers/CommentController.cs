using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.DTOs.Comment;
using WebApplication1.Interfaces;
using WebApplication1.Mappers;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : Controller
    {
        private readonly AppDBContext _context;
        private readonly ICommentRepository _commentRepository;
        private readonly IStockRepository _stockRepository;
        public CommentController(AppDBContext context, ICommentRepository commentRepository, IStockRepository stockRepository)
        {
            _context = context;
            _commentRepository = commentRepository;
            _stockRepository = stockRepository;
        }


        [HttpGet]
        public async Task<IActionResult> getAllComments()
        {
            var comments = await _commentRepository.GetAllCommentsAsync();
            var commentDto = comments.Select(c => c.ToCommentDto());
            return Ok(commentDto);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> getCommentById([FromRoute] int id)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(id);
            if (comment == null)
            {
                return NotFound();
            }
            return Ok(comment.ToCommentDto());
        }

        [HttpPost("{stockId}")]
        public async Task<IActionResult> createComment([FromRoute] int stockId,[FromBody] CreateCommentRequestDto commentDto)
        {
            if (!await _stockRepository.StockExists(stockId))
            {
                return BadRequest("Stock not found");
            }
            var createdComment = await _commentRepository.CreateCommentAsync(commentDto, stockId);
            return CreatedAtAction(nameof(getCommentById), new { id = createdComment.Id }, createdComment.ToCommentDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> updateComment([FromRoute] int id, [FromBody] UpdateCommentRequestDto commentDto)
        { 
            var updatedComment = await _commentRepository.UpdateCommentAsync(commentDto.ToCommentFromUpdateDTO(), id);
            if (updatedComment == null)
            {
                return NotFound();
            }
            return Ok(updatedComment.ToCommentDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteComment([FromRoute] int id)
        {
            var deletedComment = await _commentRepository.DeleteCommentAsync(id);
            if (deletedComment == null)
            {
                return NotFound();
            }
            return Ok(deletedComment.ToCommentDto());
        }
    }
}
