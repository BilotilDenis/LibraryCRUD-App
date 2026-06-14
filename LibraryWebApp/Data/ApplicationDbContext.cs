using Microsoft.EntityFrameworkCore;
using LibraryWebApp.Models;

namespace LibraryWebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "Джордж", LastName = "Оруелл", BirthDate = new DateTime(1903, 6, 25) },
                new Author { Id = 2, FirstName = "Джейн", LastName = "Остін", BirthDate = new DateTime(1775, 12, 16) },
                new Author { Id = 3, FirstName = "Ернест", LastName = "Хемінгуей", BirthDate = new DateTime(1899, 7, 21) },
                new Author { Id = 4, FirstName = "Іван", LastName = "Франко", BirthDate = new DateTime(1828, 9, 9) },
                new Author { Id = 5, FirstName = "Тарас", LastName = "Шевченко", BirthDate = new DateTime(1821, 11, 11) }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "1984", ISBN = "9780451524935", PublicationYear = 1949, Pages = 328, AuthorId = 1 },
                new Book { Id = 2, Title = "Гордість і упередження", ISBN = "9780141439518", PublicationYear = 1813, Pages = 432, AuthorId = 2 },
                new Book { Id = 3, Title = "Старий і море", ISBN = "9780684801223", PublicationYear = 1952, Pages = 127, AuthorId = 3 },
                new Book { Id = 4, Title = "Місія. Чума. Казки і сатири", ISBN = "9780199232765", PublicationYear = 1869, Pages = 210, AuthorId = 4 },
                new Book { Id = 5, Title = "Кобзар", ISBN = "9780679734505", PublicationYear = 1866, Pages = 254, AuthorId = 5 }
            );
        }
    }
}