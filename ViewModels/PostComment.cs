using Microsoft.AspNetCore.Mvc.Rendering;
using Qulens.Models;
namespace Qulens.ViewModels;
public class PostComment
{
    public Post Post { get; set; } = default!;
    public string? ImageUrl { get; set; } = string.Empty;

    public List<Comment>? Comments { get; set; } = default!;
    public bool IsOwner { get; set; }
    public PostComment(Post post, List<Comment> comments, bool isOwner)
    {
        Post = post;
        Comments = comments;
        IsOwner = isOwner;
    }

}