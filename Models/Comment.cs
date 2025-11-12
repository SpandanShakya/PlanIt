using System.ComponentModel.DataAnnotations;

namespace PlanIt.Models
{
    public class Comment
    {
        [Key]
        public int CommentId { get; set; }

        [Required(ErrorMessage = "Comment content is required.")]
        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
        public string? Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "User is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Task is required.")]
        public int TaskId { get; set; }

        // Navigation properties.
        public Task? Task { get; set; }
        public User? User { get; set; }
    }
}
