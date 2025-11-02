using System;

namespace API.Entities;

public class Review
{
public int Id { get; set; }

        // Cine a scris review-ul
        public int AuthorId { get; set; }
        public required AppUser Author { get; set; }

        // Tipul produsului recenzat
        public string ProductType { get; set; } = "Ingredient"; // sau "CosmeticProduct"

        // Id-ul produsului recenzat
        public int ProductId { get; set; }

        // Conținutul review-ului
        public int Rating { get; set; } // 1-5 stele
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Poze atașate review-ului
        public List<ReviewPhoto> Photos { get; set; } = [];
}
