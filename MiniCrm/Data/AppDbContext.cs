using MiniCrm.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MiniCrm.Data
{
    public class AppDbContext : DbContext
    {  
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }

            public DbSet<Lead> Leads { get; set; }

        internal object FirstOrDefault(Func<object, bool> value)
        {
            throw new NotImplementedException();
        }
    }
    }

