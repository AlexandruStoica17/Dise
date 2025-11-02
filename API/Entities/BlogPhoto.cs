using System;

namespace API.Entities;

public class BlogPhoto
{
 public int Id { get; set; }
        public required string Url { get; set; }
        public bool IsMain { get; set; } = false;

        // Legătura cu articolul
        public int BlogPostId { get; set; }
        public required BlogPost BlogPost { get; set; }
}
