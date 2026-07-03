using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using экзамен.Новая_папка;

namespace экзамен.Новая_папка1
{
    internal class ContextDB : DbContext
    {
        public DbSet<Employee> employees {  get; set; }

        public DbSet<Position> positions { get; set; }

        public DbSet<User> users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-O44JPRI\SQLEXPRESS; Database=ex1; Trusted_Connection=True; TrustServerCertificate=True;");
        }
    }
}
