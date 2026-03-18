using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Data
{
    public static class DbSeeder
    {
        private static readonly string[] AuthorNames =
        {
            "George Orwell", "Jane Austen", "Fyodor Dostoevsky", "Leo Tolstoy",
            "Mark Twain", "Charles Dickens", "Ernest Hemingway", "Virginia Woolf",
            "Harper Lee", "J.R.R. Tolkien", "Gabriel Garcia Marquez",
            "Aldous Huxley", "Mary Shelley", "Herman Melville", "H.G. Wells",
            "Oscar Wilde", "Franz Kafka", "Emily Bronte", "Bram Stoker",
            "Jules Verne", "Arthur Conan Doyle", "Khaled Hosseini",
            "Toni Morrison", "Cormac McCarthy", "Umberto Eco"
        };

        private static readonly string[] BranchNames =
        {
            "Downtown Branch", "West End Branch", "Riverside Branch", "North Hill Branch",
            "South Park Branch", "Central Library", "Eastwood Branch", "Harbor Branch",
            "Maple Street Branch", "Lakeside Branch", "Cedar Branch", "Pinecrest Branch",
            "Elm Branch", "Oak Avenue Branch", "University Branch", "Museum Branch",
            "Garden District Branch", "City Hall Branch", "Sunset Branch", "Uptown Branch",
            "Midtown Branch", "Old Town Branch", "Station Branch", "Liberty Branch",
            "Creekside Branch"
        };

        private static readonly string[] CustomerNames =
        {
            "Liam Johnson", "Emma Williams", "Noah Brown", "Olivia Jones", "James Garcia",
            "Sophia Miller", "Benjamin Davis", "Isabella Rodriguez", "Lucas Martinez",
            "Mia Hernandez", "Mason Lopez", "Amelia Gonzalez", "Ethan Wilson",
            "Harper Anderson", "Logan Thomas", "Evelyn Taylor", "Alexander Moore",
            "Abigail Jackson", "Daniel Martin", "Charlotte Lee", "Michael Perez",
            "Scarlett Thompson", "Henry White", "Grace Harris", "Samuel Clark"
        };

        private static readonly (string Title, string Author)[] BookSeeds =
        {
            ("1984", "George Orwell"),
            ("Animal Farm", "George Orwell"),
            ("Pride and Prejudice", "Jane Austen"),
            ("Sense and Sensibility", "Jane Austen"),
            ("Crime and Punishment", "Fyodor Dostoevsky"),
            ("The Brothers Karamazov", "Fyodor Dostoevsky"),
            ("War and Peace", "Leo Tolstoy"),
            ("Anna Karenina", "Leo Tolstoy"),
            ("Adventures of Huckleberry Finn", "Mark Twain"),
            ("The Adventures of Tom Sawyer", "Mark Twain"),
            ("Great Expectations", "Charles Dickens"),
            ("A Tale of Two Cities", "Charles Dickens"),
            ("The Old Man and the Sea", "Ernest Hemingway"),
            ("A Farewell to Arms", "Ernest Hemingway"),
            ("Mrs Dalloway", "Virginia Woolf"),
            ("To the Lighthouse", "Virginia Woolf"),
            ("To Kill a Mockingbird", "Harper Lee"),
            ("The Hobbit", "J.R.R. Tolkien"),
            ("The Lord of the Rings", "J.R.R. Tolkien"),
            ("One Hundred Years of Solitude", "Gabriel Garcia Marquez"),
            ("Brave New World", "Aldous Huxley"),
            ("Frankenstein", "Mary Shelley"),
            ("Moby-Dick", "Herman Melville"),
            ("The Time Machine", "H.G. Wells"),
            ("The Picture of Dorian Gray", "Oscar Wilde"),
            ("The Trial", "Franz Kafka"),
            ("Wuthering Heights", "Emily Bronte"),
            ("Dracula", "Bram Stoker"),
            ("Journey to the Center of the Earth", "Jules Verne"),
            ("Sherlock Holmes: A Study in Scarlet", "Arthur Conan Doyle")
        };

        public static async Task SeedAsync(AppDbContext context)
        {
            await context.Database.MigrateAsync();//add

            await SeedAuthorsAsync(context);
            await SeedBranchesAsync(context);
            await SeedCustomersAsync(context);
            await SeedBooksAsync(context);
        }

        private static async Task SeedAuthorsAsync(AppDbContext context)
        {
            var existingNames = await context.Authors
                .Select(a => a.Name)
                .ToListAsync();

            var missingCount = Math.Max(0, 20 - existingNames.Count);
            if (missingCount == 0)
            {
                return;
            }

            var authorsToAdd = AuthorNames
                .Where(name => !existingNames.Contains(name))
                .Take(missingCount)
                //Select only names not found in the database
                // Maximum number of missing names to retrieve
                // Avoid duplicate insertions
                .Select(name => new Author { Name = name })
                .ToList();

            if (authorsToAdd.Count > 0)
            {
                context.Authors.AddRange(authorsToAdd);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedBranchesAsync(AppDbContext context)
        {
            var existingNames = await context.LibraryBranches
                .Select(b => b.BranchName)
                .ToListAsync();

            var missingCount = Math.Max(0, 20 - existingNames.Count);
            if (missingCount == 0)
            {
                return;
            }

            var branchesToAdd = BranchNames
                .Where(name => !existingNames.Contains(name))
                .Take(missingCount)
                .Select(name => new LibraryBranch { BranchName = name })
                .ToList();

            if (branchesToAdd.Count > 0)
            {
                context.LibraryBranches.AddRange(branchesToAdd);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedCustomersAsync(AppDbContext context)
        {
            var existingNames = await context.Customers
                .Select(c => c.Name)
                .ToListAsync();

            var missingCount = Math.Max(0, 20 - existingNames.Count);
            if (missingCount == 0)
            {
                return;
            }

            var customersToAdd = CustomerNames
                .Where(name => !existingNames.Contains(name))
                .Take(missingCount)
                .Select(name => new Customer { Name = name })
                .ToList();

            if (customersToAdd.Count > 0)
            {
                context.Customers.AddRange(customersToAdd);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedBooksAsync(AppDbContext context)
        {
            var currentBookCount = await context.Books.CountAsync();
            if (currentBookCount >= 20)//max 20 books
            {
                return;
            }

            var existingTitles = await context.Books
                .Select(b => b.Title)
                .ToListAsync();

            var authors = await context.Authors.ToListAsync();
            var branches = await context.LibraryBranches.ToListAsync();
            //If there is no author or branch library → return directly
            // Because books must rely on foreign keys
            if (authors.Count == 0 || branches.Count == 0)
            {
                return;
            }

            var authorIdByName = authors
                .GroupBy(a => a.Name)
                .ToDictionary(g => g.Key, g => g.First().AuthorId);

            var missingCount = Math.Max(0, 20 - currentBookCount);
            var index = 0;
            var booksToAdd = new List<Book>();

            foreach (var seed in BookSeeds)
            {
                if (booksToAdd.Count >= missingCount)
                {
                    break;
                }

                if (existingTitles.Contains(seed.Title))
                {
                    continue;
                }

                if (!authorIdByName.TryGetValue(seed.Author, out var authorId))
                {
                    continue;
                }

                //Distribute the books evenly among the branch libraries
                var branchId = branches[index % branches.Count].LibraryBranchId;
                booksToAdd.Add(new Book
                {
                    Title = seed.Title,
                    AuthorId = authorId,
                    LibraryBranchId = branchId
                });
                index++;
            }

            //批量插入
            if (booksToAdd.Count > 0)
            {
                context.Books.AddRange(booksToAdd);
                await context.SaveChangesAsync();
            }
        }
    }
}
