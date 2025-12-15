namespace WebApiWithCrudOperation.Entity
{


    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }

        // Foreign key
        public int ProductId { get; set; }

        // Navigation property: One Order -> One Product
        public Products products { get; set; }
    }
}

