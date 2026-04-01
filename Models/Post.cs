using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Qulens.Models
{
    public class Post
    {
        public int PostId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public virtual User? User { get; set; } 
      //  public int? CommentId { get; set; }
        // navigation property
        public virtual List<Comment>? Comments { get; set; }
    //    public int? LikeId { get; set; }
        // navigation property
        public virtual List<Like>? Likes { get; set; }

    }
}