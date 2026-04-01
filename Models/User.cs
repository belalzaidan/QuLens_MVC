using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace Qulens.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } 
        public DateTime UserCreatedAt { get; set; }
        // Navigation properties
        public virtual List<Post>? Posts { get; set; }
        public virtual List<Like>? Likes { get; set; }
        public virtual List<Comment>? Comments { get; set; }
        public  Profile? Profile { get; set; }
        
           public void HashPassword()
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(Password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                Password = builder.ToString();
            }
        }
        public bool VerifyPassword(string inputpassword)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(inputpassword));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return Password == builder.ToString();
            }
        }
    }
}