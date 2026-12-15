using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ContosoUnivercity.Models;

namespace ContosoUnivercity.Data
{
    public class ContosoUnivercityContext : DbContext
    {
        public ContosoUnivercityContext (DbContextOptions<ContosoUnivercityContext> options)
            : base(options)
        {
        }

        public DbSet<ContosoUnivercity.Models.Student> Students { get; set; } = default!;
        public DbSet<ContosoUnivercity.Models.Course> Courses { get; set; } = default!;
        public DbSet<ContosoUnivercity.Models.Enrollment> Enrollments { get; set; } = default!;
    }
}
