using System;

namespace API.Entities;

public class FavoriteIngredient
{
    public int UserId { get; set; }
    public required AppUser User { get; set; }

    public int IngredientId { get; set; }
    public required Ingredient Ingredient { get; set; }
}