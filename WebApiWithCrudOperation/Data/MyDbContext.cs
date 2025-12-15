using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using WebApiWithCrudOperation.Entity;

namespace WebApiWithCrudOperation.Data
{
    public class MyDbContext :DbContext
    {
        public DbSet<Order> order {  get; set; }
        public DbSet<Products> products { get; set; }
        public DbSet<Blog> blog { get; set; }
        public MyDbContext(DbContextOptions<MyDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
       .HasOne(o => o.products)
       .WithMany(p => p.order)
       .HasForeignKey(o => o.ProductId);     // Use lowercase 'order' as per your Products.cs
            
            
            modelBuilder.Entity<Products>()
        .HasKey(p => p.ProductId); // <-- Add this line

            base.OnModelCreating(modelBuilder);

        }
    }
}
