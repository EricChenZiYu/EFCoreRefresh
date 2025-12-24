using Microsoft.EntityFrameworkCore;
using PublisherData;
using PublisherDomain;
using static System.Reflection.Metadata.BlobBuilder;

using (PubContext context = new PubContext())
{
    context.Database.EnsureCreated();
}

SkipAndTakeAuthors();


//AddSomeMoreAuthors();


void AddSomeMoreAuthors()
{
    var authors = new List<Author>
    {
        new Author { FirstName = "Emily", LastName = "Bronte" },
        new Author { FirstName = "Charles", LastName = "Dickens" },
        new Author { FirstName = "Leo", LastName = "Tolstoy" },
        new Author { FirstName = "Fyodor", LastName = "Dostoevsky" },
        new Author { FirstName = "Virginia", LastName = "Woolf" },
        new Author { FirstName = "George", LastName = "Orwell" },
        new Author { FirstName = "Harper", LastName = "Lee" },
        new Author { FirstName = "J.K.", LastName = "Rowling" },
        new Author { FirstName = "J.R.R.", LastName = "Tolkien" },
        new Author { FirstName = "Agatha", LastName = "Christie" },
        new Author { FirstName = "Masrk", LastName = "Twaind" },
        new Author { FirstName = "Janes", LastName = "Austens" }
    };
    using PubContext context = new PubContext();
    context.Authors.AddRange(authors);
    context.SaveChanges();
}



void SkipAndTakeAuthors()
{
    using var context = new PubContext();
    var groupSize = 2;
    for (int pageIndex = 0; pageIndex < 5; pageIndex++)
    {
        Console.WriteLine($"Page {pageIndex + 1}:");
        var authors = context.Authors
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .Skip(pageIndex * groupSize)
            .Take(groupSize)
            .ToList();
        foreach (var author in authors)
        {
            Console.WriteLine($"{author.Id}: {author.FirstName} {author.LastName}");
        }
        Console.WriteLine();
    }
}












//QueryFilters();

void QueryFilters()
{
    // default securely

    var firstName = "Jane";
    using var context = new PubContext();
    var authors = context.Authors.Where(a => a.FirstName == "Jane").ToList();
    authors = context.Authors.Where(a => a.FirstName == firstName).ToList();
    authors = context.Authors.Where(a => EF.Functions.Like(a.LastName, "M%")).ToList();
    var filter = "M%";
    authors = context.Authors.Where(a => EF.Functions.Like(a.LastName, filter)).ToList();
    filter = "M";
    authors = context.Authors.Where(a => a.LastName.Contains(filter)).ToList();

}









//GetAuthors();
//AddAuthor();
//GetAuthors();

//AddAuthorWithBook();
//AddAuthorWithBook1();
//GetAuthorsWithBooks();

void GetAuthorsWithBooks()
{
    using PubContext context = new PubContext();
    var authors = context.Authors.Include(a => a.Books).ToList();
    foreach (var author in authors)
    {
        Console.WriteLine($"{author.Id}: {author.FirstName} {author.LastName}");
        foreach (var book in author.Books)
        {
            Console.WriteLine($"\t{book.Title} - Published on {book.PublishDate} - Price: {book.BasePrice:C}");
        }
    }
}

void AddAuthorWithBook()
{
    var author = new Author
    {
        FirstName = "Jane",
        LastName = "Austen",
        Books =
        {
            new Book
            {
                Title = "Pride and Prejudice",
                PublishDate = new DateOnly(1813, 1, 28),
                BasePrice = 9.99m
            },
            new Book
            {
                Title = "Sense and Sensibility",
                PublishDate = new DateOnly(1811, 10, 30),
                BasePrice = 12.99m
            }
        }
    };
    using PubContext context = new PubContext();
    context.Authors.Add(author);
    context.SaveChanges();
}
void AddAuthorWithBook1()
{
    var author = new Author
    {
        FirstName = "Mark",
        LastName = "Twain",
    };
    author.Books.Add(new Book
    {
        Title = "The Adventures of Tom Sawyer",
        PublishDate = new DateOnly(1876, 6, 1),
        BasePrice = 8.99m
    });
    author.Books.Add(new Book()
    {
        Title = "Adventures of Huckleberry Finn",
        PublishDate = new DateOnly(1884, 12, 10),
        BasePrice = 11.99m

    });

    using PubContext context = new PubContext();
    context.Authors.Add(author);
    context.SaveChanges();
}

void AddAuthor()
{
    var author = new Author
    {
        FirstName = "John",
        LastName = "Doe"
    };
    using PubContext context = new PubContext();
    context.Authors.Add(author);
    context.SaveChanges();
}
void GetAuthors()
{
    using PubContext context = new PubContext();

    var authors = context.Authors.ToList();
    foreach (var author in authors)
    {
        Console.WriteLine($"{author.Id}: {author.FirstName} {author.LastName}");
    }

}