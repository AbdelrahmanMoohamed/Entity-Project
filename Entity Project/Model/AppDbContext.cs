using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Project
{
     class AppDbContext : DbContext
    {
        public DbSet<Category> Category { get; set; }

        public DbSet<TaskItem> TaskItems { get; set; }

        public DbSet<User> Users { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder
                .UseSqlServer("Server=.;Database=TaskManagementDB;Trusted_Connection=True;Encrypt=False");

        }
    }
}
