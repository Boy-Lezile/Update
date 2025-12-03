using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LcSolutions.Models;

namespace LcSolutions.Data
{
    public class LcSolutionsContext : DbContext
    {
        public LcSolutionsContext (DbContextOptions<LcSolutionsContext> options)
            : base(options)
        {
        }

        public DbSet<LcSolutions.Models.Department> Department { get; set; } = default!;
    }
}
