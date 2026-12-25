using Microsoft.EntityFrameworkCore;
using ShopDDD.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopDDD.Persistance.Context
{
    public class ShopDbContext : DbContext
    {
        public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
        {

        }
        public DbSet<Customer> Customers => Set<Customer>();
        //با پایینی یکی هست
        //public DbSet<Customer> Customers
        //{
        //    get
        //    {
        //        return Set<Customer>();
        //    }
        //}

        public DbSet<Order> Orders => Set<Order>();

        public DbSet<Product> Products => Set<Product>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //این زیر واسه موقعی بود که Address را یک ValueObject گرقته بودیم
            //modelBuilder.Entity<Customer>()
            //    .OwnsMany(c => c.Addresses, address =>
            //    {
            //        address.ToTable("CustomerAddresses");

            //        address.WithOwner()
            //               .HasForeignKey("CustomerId");

            //        address.Property<int>("Id");

            //        address.HasKey("Id");
            //    });

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Addresses)
                .WithOne()
                .HasForeignKey("CustomerId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .OwnsOne(o => o.ShippingAddress);

            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey("OrderId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
