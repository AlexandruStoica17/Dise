using System;

namespace API.Entities;

public class Order
{
    public int Id { get; set; }

    // Cine a plasat comanda
    public int BuyerId { get; set; }
    public required AppUser Buyer { get; set; }

    // Cine vinde (poate fi IngredientProvider sau CosmeticProducer)
    public int SellerId { get; set; }
    public required AppUser Seller { get; set; }

    // Detalii comandă
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    // Produsele comandate
    public List<OrderItem> Items { get; set; } = [];

    // Adresa de livrare
    public required string ShippingAddress { get; set; }

    // Recenzie lăsată după finalizare
    public Review? Review { get; set; }
}


public enum OrderStatus
{
    Pending,
    Accepted,
    Rejected,
    Shipped,
    Delivered,
    Cancelled
}

