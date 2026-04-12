using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Enums;
using WpfApp1.Models;

namespace WpfApp1.Data
{
    public class AppDbContext : DbContext
    {
        // main tables
        public DbSet<User> Users { get; set; } 

        public DbSet<Book> Books { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // used by EF cli
        public AppDbContext() { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .HasOne<User>(b => b.User)
                .WithMany(b => b.Books)
                .HasForeignKey(b => b.UserID)
                .OnDelete(DeleteBehavior.Cascade);
        }

        // will be executed regardless (when we call .EnsureCreated() in a startup and first use an instance of a AppDbContext in our app)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            // if we haven't configured options yet (eg, on register in App.xaml.cs): 
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder
                .UseSqlite("Filename=main.db")
                .UseSeeding((context, _) =>
                {
                    // add users
                    context.AddRange(
                        new User(1, "eugene_k", BCrypt.Net.BCrypt.HashPassword("Pass123")),
                        new User(2, "johny_y", BCrypt.Net.BCrypt.HashPassword("Pass444"))
                    );

                    // add books
                    context.AddRange(
                        new Book(1, "The Great Gatsby", "F. Scott Fitzgerald", "Classic Fiction", StatusType.Finished, 5, "A tragic portrait of the American Dream.", "https://covers.openlibrary.org/b/id/8432472-L.jpg", 1),

                        new Book(2, "1984", "George Orwell", "Dystopian Fiction", StatusType.Finished, 5, "Chilling and still relevant.", "https://covers.openlibrary.org/b/id/8575708-L.jpg", 1),

                        new Book(3, "Dune", "Frank Herbert", "Science Fiction", StatusType.CurrentlyReading, 4, "Dense world-building, totally worth it.", "https://covers.openlibrary.org/b/id/10935196-L.jpg", 1),

                        new Book(4, "The Hitchhiker's Guide to the Galaxy", "Douglas Adams", "Comedy Sci-Fi", StatusType.WantToRead, null, null, "https://covers.openlibrary.org/b/id/8739161-L.jpg", 2),

                        new Book(5, "To Kill a Mockingbird", "Harper Lee", "Classic Fiction", StatusType.Finished, 5, "Powerful and moving.", "https://covers.openlibrary.org/b/id/8810494-L.jpg", 2),

                        new Book(6, "The Hobbit", "J.R.R. Tolkien", "Fantasy", StatusType.CurrentlyReading, 4, "A timeless adventure.", "https://covers.openlibrary.org/b/id/6979861-L.jpg", 2)
                    );

                    context.SaveChanges();
                });
            }
        }
    }
}
