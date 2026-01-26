using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PublisherDomain;
using System.Diagnostics;

namespace PublisherData
{
    // DbContext provides EF Core;s Database connectivity and tracks changes to Objects
    public class PubContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        private StreamWriter _logStream = new StreamWriter("EFCoreLog.txt", append: true);

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source = (localdb)\ProjectModels; Initial Catalog = PubDatabaseEF")
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking) // default tracking behavior for the context
                                                                            // SQL 
                                                                            // ChangeTracker Activity
                                                                            // Interaction with database
                                                                            // database transactions

                // console  
                // file via streamwriter
                // debug window
                // external logger apis
                .LogTo(Console.WriteLine, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information).EnableSensitiveDataLogging();
            //.LogTo(_logStream.WriteLine).LogTo(log => Debug.WriteLine(log));
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasData(
                new Author
                {
                    Id = 1,
                    FirstName = "Rhoda",
                    LastName = "Lerman"

                });
            var authorList = new Author[] {                 new Author
                {
                    Id = 2,
                    FirstName = "Mary",
                    LastName = "Shelley"
                },
                new Author
                {
                    Id = 3,
                    FirstName = "Charlotte",
                    LastName = "Bronte"
                },
                new Author
                {
                    Id = 4,
                    FirstName = "Emily",
                    LastName = "Bronte"
                },
                new Author
                {
                    Id = 5,
                    FirstName = "Ann",
                    LastName = "Rice"
                },
                new Author
                {
                    Id = 6,
                    FirstName = "Stephen",
                    LastName = "King"
                }
        };
        modelBuilder.Entity<Author>().HasData(authorList);
            //modelBuilder.Entity<Author>()
            //    .HasMany(a => a.Books)
            //    .WithOne(b => b.Author!)
            //    .HasForeignKey(b => b.AuthorId);
            //modelBuilder.Entity<Book>()
            //    .Property(b => b.Price)
            //    .HasColumnType("decimal(8, 2)");
        }

        public override void Dispose()
        {
            _logStream?.Dispose();
            base.Dispose();
        }
    }
}
