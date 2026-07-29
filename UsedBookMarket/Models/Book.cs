using System.ComponentModel.DataAnnotations;

namespace UsedBookMarket.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, MaxLength(180)]
        public string Title { get; set; } = "";

        [Required, MaxLength(120)]
        public string Author { get; set; } = "";

        [Required, MaxLength(2000)]
        public string Description { get; set; } = "";

        [Range(0, 999999)]
        public decimal Price { get; set; }

        public bool IsNegotiable { get; set; }

        // stored in wwwroot/uploads/...
        public string ImagePath { get; set; } = "/img/no-book.png";

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Seller
        public string SellerUserId { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsSold { get; set; }
        public bool IsApproved { get; set; } = false;   // admin approval
        public DateTime? ApprovedAt { get; set; }       

    }
}
