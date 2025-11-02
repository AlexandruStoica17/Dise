using System;

namespace API.Entities;

public class BlogComment
{
        public int Id { get; set; }
        public required string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        // Autorul comentariului
        public int AuthorId { get; set; }
        public required AppUser Author { get; set; }

        // BlogPost la care se referă
        public int BlogPostId { get; set; }
        public required BlogPost BlogPost { get; set; }
      
}
