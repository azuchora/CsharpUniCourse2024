using System.ComponentModel.DataAnnotations;

namespace testowy.Dtos.Comment
{
    public class UpdateCommentDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Title must be at least 1 character")]
        [MaxLength(280, ErrorMessage = "Title cannot be over 280 characters")]
        public required string Title { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Content must be at least 1 character")]
        [MaxLength(280, ErrorMessage = "Content cannot be over 280 characters")]
        public required string Content { get; set; }
    }
}
