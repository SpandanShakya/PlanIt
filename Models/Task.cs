using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlanIt.Models
{
    public class Task
    {
        [Key]
        public int TaskId { get; set; }

        [Required(ErrorMessage = "Task title is required.")]
        [StringLength(150, ErrorMessage = "Task title cannot exceed 150 characters.")]
        public string? Title { get; set; }

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }

        [ForeignKey("Project")]
        [Required(ErrorMessage = "Project selection is required.")]
        public int ProjectId { get; set; }

        [ForeignKey("AssignedUser")]
        public int? AssignedTo { get; set; }

        [Required(ErrorMessage = "Priority is required.")]
        [StringLength(20, ErrorMessage = "Priority cannot exceed 20 characters.")]
        public string Priority { get; set; } = "Medium";

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        public string Status { get; set; } = "Pending";

        [Required(ErrorMessage = "Due date is required.")]
        public DateTime DueDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties.
        public Project? Project { get; set; }
        public User? AssignedUser { get; set; }

        // Attachments & Comments collections.
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
