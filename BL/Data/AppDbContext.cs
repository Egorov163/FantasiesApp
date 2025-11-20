using BL.Data.DbModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<UserDbModel> Users => Set<UserDbModel>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(
                    "Host=localhost;Port=5432;Database=FantasiesDb;Username=postgres;Password=admin");
            }
        }
    }
}
