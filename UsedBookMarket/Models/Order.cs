using System.ComponentModel.DataAnnotations;

namespace UsedBookMarket.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string BuyerUserId { get; set; } = "";

        [Required, MaxLength(300)]
        public string DeliveryAddress { get; set; } = "";

        [Required, MaxLength(40)]
        public string PaymentMethod { get; set; } = "CashOnDelivery"; // placeholder

        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<OrderItem> Items { get; set; } = new();
    }
}
