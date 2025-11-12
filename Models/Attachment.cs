using System.ComponentModel.DataAnnotations;

namespace PlanIt.Models
{
    public class Attachment
    {
        [Key]
        public int AttachmentId { get; set; }

        [Required(ErrorMessage = "Task is required.")]
        public int TaskId { get; set; }

        [Required(ErrorMessage = "File name is required.")]
        [StringLength(255, ErrorMessage = "File name cannot exceed 255 characters.")]
        public string? FileName { get; set; }

        [Required(ErrorMessage = "File path is required.")]
        public string? FilePath { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        // Navigation property.
        public Task? Task { get; set; }

    }
}
