using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using yt.models;

namespace yt.context
{
    public class AppDbContext: DbContext
    {
      public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        
        // DbSet para o EF Core mapear a tabela de vídeos
        public DbSet<Videos> Videos { get; set; }   
    }

    public class DbSet<T>
    {
    }

    public class DbContextOptions<T>
    {
    }

    public class DbContext
    {
        public DbContext(DbContextOptions<AppDbContext> options)
        {
        }
    }
}