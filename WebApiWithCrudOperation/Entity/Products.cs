using System.ComponentModel.DataAnnotations;

namespace WebApiWithCrudOperation.Entity
{
    public class Products
    {
        [Key]
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }

        // One Product -> Many Orders
        public List<Order> order { get; set; }
    }
}
