using BurgerApp.Domain;
using Microsoft.EntityFrameworkCore;
using System;

namespace BurgerApp.DataAccess.Relations
{
    public class TablesRelations
    {
        public static void AddBurgerOrderRelations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderBurger>()
         .HasKey(ob => new { ob.OrderId, ob.BurgerId });

            modelBuilder.Entity<OrderBurger>()
                .Property(ob => ob.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderBurgers)
                .WithOne(ob => ob.Order)
                .HasForeignKey(ob => ob.OrderId);

            modelBuilder.Entity<Burger>()
                .HasMany(b => b.OrderBurgers)
                .WithOne(ob => ob.Burger)
                .HasForeignKey(ob => ob.BurgerId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Location)
                .WithMany(l => l.Orders)
                .HasForeignKey(o => o.LocationId);
        }

    }
}
