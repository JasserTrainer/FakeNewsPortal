using System.Collections.Generic;

namespace FakeNewsPortal.Models
{
    public class NewDTO
    {
        public NewsVM News { get; set; }    

        public IEnumerable<CommentsDTO> Comments { get; set; }    
    }
}
