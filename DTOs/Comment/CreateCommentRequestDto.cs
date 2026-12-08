using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs.Comment
{
    public class CreateCommentRequestDto
    {
        [Required, MaxLength(100), MinLength(2)]
        public string Title { get; set; } = string.Empty;
        [Required, MaxLength(200), MinLength(10)]
        public string Content { get; set; } = string.Empty;
    }
}
