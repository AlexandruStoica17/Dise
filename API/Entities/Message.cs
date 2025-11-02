using System;

namespace API.Entities;

public class Message
{
    public int Id { get; set; }

    // ID și referință către expeditor
    public int SenderId { get; set; }
    public required AppUser Sender { get; set; }

    // ID și referință către destinatar
    public int RecipientId { get; set; }
    public required AppUser Recipient { get; set; }

    // Conținutul mesajului
    public required string Content { get; set; }
    public DateTime? DateRead { get; set; }
    public DateTime MessageSent { get; set; } = DateTime.UtcNow;

    // Soft delete (pentru a ascunde mesajul doar pentru o parte)
    public bool SenderDeleted { get; set; } = false;
    public bool RecipientDeleted { get; set; } = false;
}
