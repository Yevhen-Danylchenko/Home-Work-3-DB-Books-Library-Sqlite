using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Home_Work_3_DB.Models
{
    internal class ApplicationContext: DbContext
    {
        public DbSet<Library> Books => Set<Library>();
        public ApplicationContext() => Database.EnsureCreated();
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=library.db");
        }
    }
}
