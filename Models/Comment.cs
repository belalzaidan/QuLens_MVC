using System.ComponentModel.DataAnnotations;

namespace Qulens.Models
{
    public class Comment
    {
        public int CommentId { get; set; }
        [Required]
        public string Content { get; set; } = string.Empty;
        public int PostId { get; set; }
        public virtual Post? Post { get; set; }
        public int UserId { get; set; }
        public virtual User? User { get; set; }
    }
}