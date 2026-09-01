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
    }
}
