using AngularDotnetCore.Entities;
using Microsoft.EntityFrameworkCore;

namespace AngularDotnetCore.Data
{
    public class DataCollection : DbContext
    {
        public DataCollection(DbContextOptions<DataCollection> options) : base(options)
        {
        }

        public DbSet<UserDetails> Users { get; set; }
    }


}

 
