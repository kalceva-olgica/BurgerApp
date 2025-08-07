using BurgerApp.Domain;
using Microsoft.EntityFrameworkCore;
using System;

namespace BurgerApp.DataAccess
{
    public class DataSeed
    {
        public static void SeedDataIntoDatabase(ModelBuilder modelBuilder)
        {
            // Seeding data for burger table

            modelBuilder.Entity<Burger>()
                .HasData(new Burger
                {
                    Id = 1,
                    Name = "Hamburger",
                    Price = 4.00,
                    IsVegetarian = false,
                    IsVegan = false,
                    HasFries = true
                });

            modelBuilder.Entity<Burger>()
               .HasData(new Burger
               {
                   Id = 2,
                   Name = "ChickenBurger",
                   Price = 2.30,
                   IsVegetarian = false,
                   IsVegan = false,
                   HasFries = true
               });

            modelBuilder.Entity<Burger>()
                   .HasData(new Burger
                   {
                       Id = 3,
                       Name = "Cheeseburger",
                       Price = 3.30,
                       IsVegetarian = false,
                       IsVegan = false,
                       HasFries = true
                   });

            modelBuilder.Entity<Burger>()
               .HasData(new Burger
               {
                   Id = 4,
                   Name = "Vegeterianburger",
                   Price = 2.70,
                   IsVegetarian = true,
                   IsVegan = false,
                   HasFries = false

               });

            modelBuilder.Entity<Burger>()
               .HasData(new Burger
               {
                   Id = 5,
                   Name = "Veganburger",
                   Price = 1.75,
                   IsVegetarian = true,
                   IsVegan = true,
                   HasFries = false

               });

            //Seeding data for orders

            modelBuilder.Entity<Order>()
                .HasData(new Order
                {
                    Id = 1,
                    FullName = "Olgica Kalceva",
                    Address = "Partizanski Odredi",
                    IsDelivered = false,
                    LocationId = 1,

                });

            modelBuilder.Entity<Order>()
                .HasData(new Order
                {
                    Id = 2,
                    FullName = "Ilina Jovanovska",
                    Address = "Vladimir Komarov 6",
                    IsDelivered = true,
                    LocationId = 1,
                });

            modelBuilder.Entity<Order>()
                .HasData(new Order
                {
                    Id = 3,
                    FullName = "Stefan Shapkarov",
                    Address = "Dragisa Misovik 5",
                    IsDelivered = false,
                    LocationId = 1,
                });

            modelBuilder.Entity<Order>()
                .HasData(new Order
                {
                    Id = 4,
                    FullName = "Sofija Milosevik",
                    Address = "Jordan Mijalkov 2",
                    IsDelivered = true,
                    LocationId = 2,
                });

            // Seeding order burgers 
            modelBuilder.Entity<OrderBurger>().HasData(
                new OrderBurger
                {
                    Id = 100,
                    OrderId = 1,
                    BurgerId = 3,
                    Quantity = 2
                },
                new OrderBurger
                {
                    Id = 101,
                    OrderId = 1,
                    BurgerId = 4,
                    Quantity = 4
                },
                new OrderBurger
                {
                    Id = 102,
                    OrderId = 2,
                    BurgerId = 1,
                    Quantity = 3
                },
                new OrderBurger
                {
                    Id = 103,
                    OrderId = 3,
                    BurgerId = 2,
                    Quantity = 3,
                },
                new OrderBurger
                {
                    Id = 104,
                    OrderId = 3,
                    BurgerId = 3,
                    Quantity = 6
                },
            new OrderBurger
            {
                Id = 105,
                OrderId = 4,
                BurgerId = 5,
                Quantity = 1,
            });



            //Seeding Locations

            modelBuilder.Entity<Location>()
                .HasData(new Location
                {
                    Id = 1,
                    Name = "Skopje",
                    Address = "Vladimir Komarov 6",
                    OpensAt = DateTime.Today.AddHours(7),
                    ClosesAt = DateTime.Today.AddHours(20)
                });

            modelBuilder.Entity<Location>()
               .HasData(new Location
               {
                   Id = 2,
                   Name = "Bogdanci",
                   Address = "Brand Petrusev 40",
                   OpensAt = DateTime.Today.AddHours(4),
                   ClosesAt = DateTime.Today.AddHours(18)
               });


            //base.OnModelCreating(modelBuilder);
        }

    }
}
