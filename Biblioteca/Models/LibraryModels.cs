using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca.Models;

public class Book
{
    public int ID { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public string? Description { get; set; }

    public int? AuthorID { get; set; }
    public Author? Author { get; set; }

    public int? GenreID { get; set; }
    public Genre? Genre { get; set; }

    public ICollection<Publisher> Publishers { get; set; }
        = new List<Publisher>();

    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}

public class Author
{
    public int ID { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
}

public class Genre
{
    public int ID { get; set; }
    public string Name { get; set; } = "";
}

public class Publisher
{
    public int ID { get; set; }
    public string Name { get; set; } = "";
}

public class Customer
{
    public int ID { get; set; }
    public string Name { get; set; } = "";
    public string Adress { get; set; } = "";
    public DateTime BirthDate { get; set; }
}

public class Order
{
    public int ID { get; set; }

    public int CustomerID { get; set; }
    public Customer Customer { get; set; } = null!;

    public int BookID { get; set; }
    public Book Book { get; set; } = null!;

    public DateTime OrderDate { get; set; }
}

public class Rating
{
    public int ID { get; set; }
    public int ReaderId { get; set; }
    public int BookID { get; set; }
    public float Stars { get; set; }
}