using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Obyvv2123.Model;

namespace Obyvv2123.Classes
{
    public class AppDbContext: DbContext
    {
        public DbSet<Tovar> Tovars { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Provider> Providers { get; set; }
        public DbSet<Users> User { get; set; }
        public AppDbContext()
        {
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = $"Server=DESKTOP-VJHT493;Trusted_Connection=true;Database=zxc3;User=dreamgonewithout;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
