using System;

namespace API.Entities;

public class OrderItem
{

        public int Id { get; set; }

        // Legătura cu Order
        public int OrderId { get; set; }
        public required Order Order { get; set; }

        // Tipul produsului (Ingredient sau CosmeticProduct)
        public string ProductType { get; set; } = "Ingredient"; // sau "CosmeticProduct"

        // Id-ul produsului din tabelul specific
        public int ProductId { get; set; }

        // Date despre produs
        public required string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        // Poză produs
         public string? ImageUrl { get; set; }
}
