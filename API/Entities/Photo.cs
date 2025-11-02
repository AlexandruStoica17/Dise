using System;

namespace API.Entities;

public class Photo
{
public int Id { get; set; }
    public required string Url { get; set; }
    public string? PublicId { get; set; }
    public bool IsMain { get; set; } = false;

    // Optional owner references (folosește FK în entitățile care au poze, dacă vrei)
    public int? AppUserId { get; set; }
    public AppUser? AppUser { get; set; }

    public int? IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }

    public int? CosmeticProductId { get; set; }
    public CosmeticProduct? CosmeticProduct { get; set; }
        public bool IsApproved { get; set; } = false;

    public int? BlogPostId { get; set; }
    public BlogPost? BlogPost { get; set; }

    public int? ReviewId { get; set; }
    public Review? Review { get; set; }
}
