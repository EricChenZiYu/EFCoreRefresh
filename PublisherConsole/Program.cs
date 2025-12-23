using Microsoft.EntityFrameworkCore;
using PublisherData;
using PublisherDomain;
using static System.Reflection.Metadata.BlobBuilder;

using (PubContext context = new PubContext())
{
    context.Database.EnsureCreated();
}

//GetAuthors();
//AddAuthor();
//GetAuthors();

AddAuthorWithBook();
AddAuthorWithBook1();
GetAuthorsWithBooks();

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