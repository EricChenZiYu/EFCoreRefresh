using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using PublisherData;
using PublisherDomain;
using static System.Reflection.Metadata.BlobBuilder;

using (PubContext context = new PubContext())
{
    context.Database.EnsureCreated();
}

ExecuteUpdate();


void ExecuteUpdate()
{
    using var context = new PubContext();
    var tenYearsAgo = DateOnly.FromDateTime(DateTime.Now).AddYears(-10);
    var oldBookPrice = 1.50m;
    context.Books.Where(b => b.PublishDate < tenYearsAgo)
        .ExecuteUpdate(setters => setters.SetProperty(b => b.BasePrice, oldBookPrice));
    context.Authors.ExecuteUpdate(setters => setters.SetProperty(a => a.LastName, a=>a.LastName.ToLower()));

    context.Authors.ExecuteUpdate(setters => setters.SetProperty(a=>a.LastName, a => a.LastName.Substring(0,1) + a.LastName.Substring(1).ToLower()));
}
//ExecuteDelete();
void ExecuteDelete()
{
    using var context = new PubContext();
    var deleteId = 22;
    context.Authors.Where(a => a.Id == deleteId).ExecuteDelete();
    var startsWithA = "A";
    context.Authors.Where(a => a.LastName.StartsWith(startsWithA)).ExecuteDelete();
}

//InserMultipleAuthors();
void InserMultipleAuthors()
{
    var authors = new List<Author>
    {
        new Author { FirstName = "Author1First", LastName = "Author1Last" },
        new Author { FirstName = "Author2First", LastName = "Author2Last" },
        new Author { FirstName = "Author3First", LastName = "Author3Last" }
    };
    //using var context = new PubContext();
    //context.Authors.AddRange(authors);
    //context.SaveChanges();

    InsertMultipleAuthorsPassedIn(authors);
}
void InsertMultipleAuthorsPassedIn(List<Author> authors)
{
    using var context = new PubContext();
    context.Authors.AddRange(authors);
    context.SaveChanges();
}


//DeleteAnAuthor();
void DeleteAnAuthor() { 
using var context = new PubContext();
    var author = context.Authors.Find(23);
    if (author != null)
    {
        context.Authors.Remove(author);
        context.SaveChanges();
    }

}

//CoordinatedRetrieveAndUpdateAuthor();
void CoordinatedRetrieveAndUpdateAuthor()
{
    var author = FindThatAuthor(9);
    if (author != null)
    {
        Console.WriteLine($"Before Update: {author.FirstName} {author.LastName}");
        author.FirstName = "PapaYoo";
        SaveThatAuthor(author);
        Console.WriteLine($"After Update: {author.FirstName} {author.LastName}");
    }
}

Author FindThatAuthor(int authorId)
{
    using var context = new PubContext();
    return context.Authors.Find(authorId);
}

void SaveThatAuthor(Author author)
{
    using var context = new PubContext();
    //context.Entry(author).State = EntityState.Modified;
    context.Authors.Update(author);
    context.SaveChanges();

}

//VariousOperations();
void VariousOperations()
{
    using PubContext context = new PubContext();


    var author = context.Authors.Find(9);
    if (author != null)
    {
        Console.WriteLine($"Before Update: {author.FirstName} {author.LastName}");
        author.FirstName = "Papali";
        context.Entry(author).State = EntityState.Modified;
        var newAuthor = new Author
        {
            FirstName = "New1",
            LastName = "Author1"
        };
        context.Authors.Add(newAuthor);
        context.SaveChanges();
        Console.WriteLine($"After Update: {author.FirstName} {author.LastName}");
    }
}




//RetrieveAndUpdateMultipleAuthors();

void RetrieveAndUpdateMultipleAuthors()
{
    using PubContext context = new PubContext();
    var authors = context.Authors.AsTracking().Where(a => a.LastName == "Herbert").ToList();
    foreach (var author in authors)
    {
        Console.WriteLine($"Before Update: {author.FirstName} {author.LastName}");
        author.FirstName = "Franklin";
    }
    Console.WriteLine($"Before: /r/n{context.ChangeTracker.DebugView.ShortView}");
    context.ChangeTracker.DetectChanges();
    Console.WriteLine($"After: /r/n{context.ChangeTracker.DebugView.ShortView}");
    context.SaveChanges();
    foreach (var author in authors)
    {
        Console.WriteLine($"After Update: {author.FirstName} {author.LastName}");
    }
}


//RetrieveAndUpdateAuthor();

void RetrieveAndUpdateAuthor()
{
    using PubContext context = new PubContext();
    var author = context.Authors.AsTracking().FirstOrDefault(a => a.LastName == "Herbert");
    if (author != null)
    {
        Console.WriteLine($"Before Update: {author.FirstName} {author.LastName}");
        author.FirstName = "Franklin";
        context.SaveChanges();
        Console.WriteLine($"After Update: {author.FirstName} {author.LastName}");
    }
}



//InsertAuthor();

void InsertAuthor()
{
    var author = new Author
    {
        FirstName = "Frank",
        LastName = "Herbert"
    };
    using PubContext context = new PubContext();
    context.Authors.Add(author);
    context.SaveChanges();

    author = new Author
    {
        FirstName = "Frank2",
        LastName = "Herbert2"
    };
    context.Add(author);
    context.SaveChanges();
}


//NoTracking();
void NoTracking()
{
    using PubContext context = new PubContext();
    // AsNoTracking() returns a query, not DBSet
    // we can make no tracking default for the context
    // use DBSet.AsTracking() for specific queries that need to be tracked
    var authors = context.Authors.AsNoTracking().ToList();
}

//QueryAggregate();
void QueryAggregate()
{
    using PubContext context = new PubContext();
    var author = context.Authors
        .Where(a => a.LastName.StartsWith("M"))
        .OrderBy(a => a.FirstName)
        .FirstOrDefault();
    author = context.Authors.OrderBy(a => a.FirstName).FirstOrDefault(author => author.LastName.StartsWith("M"));

    // this one must be using order by 
    author = context.Authors.OrderBy(a => a.FirstName).LastOrDefault(author => author.LastName.StartsWith("M"));
}


//SortAuthors();
void SortAuthors()
{
    using PubContext context = new PubContext();
    var authors = context.Authors
        .OrderBy(a => a.LastName)
        .ThenBy(a => a.FirstName)
        .ToList();
    foreach (var author in authors)
    {
        Console.WriteLine(author.LastName + ", " + author.FirstName);
    }
    authors = context.Authors
        .OrderByDescending(a => a.LastName)
        .ThenByDescending(a => a.FirstName)
        .ToList();

    foreach (var author in authors)
    {
        Console.WriteLine(author.LastName + ", " + author.FirstName);
    }
}


//FindIt();

void FindIt()
{
    using PubContext context = new PubContext();
    var authorIdTen = context.Authors.Find(10);
}



//SkipAndTakeAuthors();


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