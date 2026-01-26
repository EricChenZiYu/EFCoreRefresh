using System;
using System.Collections.Generic;

namespace ReverseEngineer.Models;

public partial class Author
{
    public int Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; } = null!;

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
