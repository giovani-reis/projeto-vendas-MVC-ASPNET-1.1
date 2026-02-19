using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesWebMvc_v8.Models;

namespace SalesWebMvc_v8.Data
{
    public class SalesWebMvc_v8Context : DbContext
    {
        public SalesWebMvc_v8Context (DbContextOptions<SalesWebMvc_v8Context> options)
            : base(options)
        {
        }

        public DbSet<SalesWebMvc_v8.Models.Department> Department { get; set; } = default!;
    }
}
