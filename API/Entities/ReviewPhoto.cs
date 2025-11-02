using System;

namespace API.Entities;

public class ReviewPhoto
{
 public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public bool IsMain { get; set; }

        // Legătura cu review-ul
        public int ReviewId { get; set; }
        public required Review Review { get; set; }
}
