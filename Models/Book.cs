using Microsoft.EntityFrameworkCore;

// Book.cs
public class Book
 {
     public int BookId { get; set; }
     public string Title { get; set; }
     public int AuthorId { get; set; }
     public int LibraryBranchId { get; set; }

     [DeleteBehavior(DeleteBehavior.Restrict)]
     public Author? Author { get; set; }

     [DeleteBehavior(DeleteBehavior.Restrict)]
     public LibraryBranch? LibraryBranch { get; set; }
 }
