using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

// Define an entity class representing a Book
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public double Price { get; set; }
}

// Define a DbContext class for the database
public class BookDbContext : DbContext
{
    public DbSet<Book> Books { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Configure the SQLite database connection
        optionsBuilder.UseSqlite("Data Source=books.db");
    }
}

class Program
{
    static void Main()
    {
        // Create the database and table (if they don't exist)
        using (var context = new BookDbContext())
        {
            context.Database.EnsureCreated();
        }

        // Insert a new book
        using (var context = new BookDbContext())
        {
            var newBook = new Book
            {
                Title = "Sample Book",
                Author = "John Doe",
                Price = 19.99
            };

            context.Books.Add(newBook);
            context.SaveChanges();
        }

        // Retrieve and display all books
        using (var context = new BookDbContext())
        {
            var allBooks = context.Books.ToList();

            Console.WriteLine("All Books:");
            foreach (var book in allBooks)
            {
                Console.WriteLine($"ID: {book.Id}, Title: {book.Title}, Author: {book.Author}, Price: {book.Price}");
            }
        }

        // Query using LINQ
        using (var context = new BookDbContext())
        {
            var expensiveBooks = context.Books.Where(b => b.Price > 15.00).ToList();

            Console.WriteLine("\nExpensive Books:");
            foreach (var book in expensiveBooks)
            {
                Console.WriteLine($"ID: {book.Id}, Title: {book.Title}, Author: {book.Author}, Price: {book.Price}");
            }
        }
    }
}
