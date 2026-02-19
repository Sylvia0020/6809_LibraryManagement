 // LibraryBranch.cs
 public class LibraryBranch
 {
    public int LibraryBranchId { get; set; }
    public string BranchName { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
 }
