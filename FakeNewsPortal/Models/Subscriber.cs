using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace FakeNewsPortal.Models
{
    public partial class Subscriber
    {
        public int SubscriberId { get; set; }
        public string Email { get; set; }
        public DateTime? StartingAt { get; set; }
    }
}
