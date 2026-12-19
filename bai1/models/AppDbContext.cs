using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC.models
{
    public class AppDbContext : DbContext
    {
        public DbSet<student> Students { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder
        optionsBuilder)
        {
            
            optionsBuilder.UseSqlServer(
            "Server=localhost;" +
            "Database=QuanLySinhVien;" +
            "Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
