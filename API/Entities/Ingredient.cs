using System;

namespace API.Entities;

public class Ingredient
{
 public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? Unit { get; set; } // ex: kg, g, l
        public int QuantityAvailable { get; set; }

        // Relația cu furnizorul de ingrediente
        public required int IngredientProviderId { get; set; }
        public AppUser? IngredientProvider { get; set; }

        public List<Photo> Photos { get; set; } = [];
}
