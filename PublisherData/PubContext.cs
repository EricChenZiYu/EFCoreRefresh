using Microsoft.EntityFrameworkCore;
using PublisherDomain;

namespace PublisherData
{
    // DbContext provides EF Core;s Database connectivity and tracks changes to Objects
    public class PubContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source = (localdb)\ProjectModels; Initial Catalog = PubDatabase");
        }

    }
}
