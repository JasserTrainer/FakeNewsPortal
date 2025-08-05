using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace FakeNewsPortal.Models
{
    public partial class News
    {
        public News()
        {
            Comments = new HashSet<Comments>();
        }

        public int NewsId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? PostedAt { get; set; }
        public int? CategoryId { get; set; }
        public int? ClassificationId { get; set; }
        public DateTime? ClassifiedAt { get; set; }
        public string ClassifiedBy { get; set; }
        public int? UserId { get; set; }
        public string Image { get; set; }

        public virtual Category Category { get; set; }
        public virtual Classofocation Classification { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<Comments> Comments { get; set; }
    }
}
