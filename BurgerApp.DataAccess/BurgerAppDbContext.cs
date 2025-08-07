using BurgerApp.DataAccess.Relations;
using BurgerApp.Domain;
using Microsoft.EntityFrameworkCore;
using System;

namespace BurgerApp.DataAccess
{
   public class BurgerAppDbContext : DbContext
    {
        public DbSet<Burger> Burger { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<Location> Location { get; set; }
        public DbSet<OrderBurger> OrderBurgers { get; set; }

        public BurgerAppDbContext() { }
        public BurgerAppDbContext(DbContextOptions<BurgerAppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            TablesRelations.AddBurgerOrderRelations(modelBuilder);
            DataSeed.SeedDataIntoDatabase(modelBuilder);


            base.OnModelCreating(modelBuilder);
        }


    }
}
