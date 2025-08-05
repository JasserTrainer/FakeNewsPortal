using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace FakeNewsPortal.Models
{
    public partial class Classofocation
    {
        public Classofocation()
        {
            News = new HashSet<News>();
        }

        public int ClassificationId { get; set; }
        public string Name { get; set; }

        public virtual ICollection<News> News { get; set; }
    }
}
