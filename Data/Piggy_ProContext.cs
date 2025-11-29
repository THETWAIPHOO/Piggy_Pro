using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Piggy_Pro.Configurations.Entities;
using Piggy_Pro.Domain;

namespace Piggy_Pro.Data
{
    public class Piggy_ProContext : DbContext
    {
        public Piggy_ProContext (DbContextOptions<Piggy_ProContext> options)
            : base(options)
        {
        }

        public DbSet<Piggy_Pro.Domain.Colour> Colour { get; set; } = default!;
        public DbSet<Piggy_Pro.Domain.Booking> Booking { get; set; } = default!;
        public DbSet<Piggy_Pro.Domain.CarModel> CarModel { get; set; } = default!;
        public DbSet<Piggy_Pro.Domain.Customer> Customer { get; set; } = default!;
        public DbSet<Piggy_Pro.Domain.Make> Make { get; set; } = default!;
        public DbSet<Piggy_Pro.Domain.Vehicle> Vehicle { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ColourSeed());
            modelBuilder.ApplyConfiguration(new MakeSeed());
            modelBuilder.ApplyConfiguration(new CarModelSeed());
        }
    }
}
