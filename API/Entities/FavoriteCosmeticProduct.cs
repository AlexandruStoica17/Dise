using System;

namespace API.Entities;

public class FavoriteCosmeticProduct
{
    public int UserId { get; set; }
    public required AppUser User { get; set; }

    public int CosmeticProductId { get; set; }
    public required CosmeticProduct CosmeticProduct { get; set; }
}