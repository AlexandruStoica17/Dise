using System;

namespace API.Entities;

public class BlogPost
{
public int Id { get; set; }

        // Autorul articolului
        public required int AuthorId { get; set; }
        public AppUser? Author { get; set; }

        // Conținut
        public required string Title { get; set; }
        public string? Summary { get; set; } // descriere scurtă
        public required string Content { get; set; } // textul complet

        // Date
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Poze atașate articolului
        public List<BlogPhoto> Photos { get; set; } = [];
}
