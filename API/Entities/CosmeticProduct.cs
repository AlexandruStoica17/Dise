using System;

namespace API.Entities;

public class CosmeticProduct
{
public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int QuantityAvailable { get; set; }

        // Relația cu producătorul de cosmetice
        public int CosmeticProducerId { get; set; }
        public AppUser? CosmeticProducer { get; set; }

        // Lista de ingrediente folosite în produs
        public List<Ingredient> Ingredients { get; set; } = [];

        public List<Photo> Photos { get; set; } = [];
}
