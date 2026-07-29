using System.ComponentModel.DataAnnotations;

namespace UsedBookMarket.Models
{
    public class CartItem
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = "";

        public int BookId { get; set; }
        public Book? Book { get; set; }

        [Range(1, 50)]
        public int Quantity { get; set; } = 1;
    }
}
