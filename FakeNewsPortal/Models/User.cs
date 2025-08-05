using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace FakeNewsPortal.Models
{
    public partial class User
    {
        public User()
        {
            Comments = new HashSet<Comments>();
            News = new HashSet<News>();
        }

        public int UserId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ProfileImage { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public DateTime? LastLogin { get; set; }
        public DateTime? LastLogout { get; set; }

        public virtual ICollection<Comments> Comments { get; set; }
        public virtual ICollection<News> News { get; set; }
    }
}
