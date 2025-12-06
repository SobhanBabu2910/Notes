using CSCNoteAppDomain.Enum;
using System.ComponentModel.DataAnnotations;

namespace CSCNoteAppDomain.Models
{
    public class Note
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Priority Priority { get; set; } = Priority.Low;
    }
}
