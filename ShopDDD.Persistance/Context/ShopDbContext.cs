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

        public DbSet<User> Users { get; set; }

        public DbSet<Role> Roles => Set<Role>(); //فرقی با { get; set; } ندارد 

        public DbSet<Permission> Permissions { get; set; }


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

            // User
            modelBuilder.Entity<User>(entity =>
            {      
                entity.HasIndex(x => x.Username).IsUnique();

                entity.HasMany(x => x.Roles)
                    .WithOne()
                    .HasForeignKey("UserId")
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // UserRole
            modelBuilder.Entity<UserRole>()
                .HasIndex("UserId", nameof(UserRole.RoleId)).IsUnique();

            // Role
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasIndex(x => x.Name).IsUnique();

                entity.HasMany(x => x.Permissions)
                    .WithOne()
                    .HasForeignKey("RoleId")
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // RolePermission
            modelBuilder.Entity<RolePermission>()
                .HasIndex("RoleId", nameof(RolePermission.PermissionId)).IsUnique();

            // Permission
            modelBuilder.Entity<Permission>()
                .HasIndex(x => x.Name).IsUnique();
        }
    }
}
