using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Models;

namespace RevisionFinDeSession.Data
{
    public class RevisionFinDeSessionContext : DbContext
    {
        public RevisionFinDeSessionContext (DbContextOptions<RevisionFinDeSessionContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; } = default!;
        public DbSet<MyTask> MyTasks { get; set; } = default!; 
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Project>().HasData(
                new Project { Id = 1, Name = "Projet Web" },
                new Project { Id = 2, Name = "Projet CSharp" },
                new Project { Id = 3, Name = "Projet SQL" },
                new Project { Id = 4, Name = "Projet MVC" }
            );
        }
    }



  
    }
