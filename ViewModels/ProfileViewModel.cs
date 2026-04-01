using Qulens.Models;
using Qulens.DAL;
using System;
using Qulens.Controllers;

namespace Qulens.ViewModels
{
    public class ProfileViewModel
    {
        public Profile? Profile { get; set; }
        public string? ProfileName { get; set; }
        public string? Bio { get; set; }
        public string? Address { get; set; }
        public string? BirthDate { get; set; }
        public string? ImageUrl { get; set; }
        public User? User { get; set; }
        public IEnumerable<Post>? Posts { get; set; }
        public bool IsOwner { get; set; }

        public ProfileViewModel(Profile profile, bool isOwner)
        {
            Profile = profile;
            ProfileName = profile.ProfileName;
            Bio = profile.Bio;
            Address = profile.Address;
            BirthDate = profile.BirthDate;
            ImageUrl = profile.ImageUrl;
            Posts = profile.User?.Posts;
            IsOwner = isOwner;
        }
    }
}