using LibraryWebApp.Data;
using LibraryWebApp.Models;
using LibraryWebApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LibraryWebApp.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ApplicationDbContext _context;

        public BookService(IBookRepository bookRepository, ApplicationDbContext context)
        {
            _bookRepository = bookRepository;
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await _bookRepository.GetAllAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        public async Task<Book> CreateBookAsync(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Назва книги обов'язкова");

            if (book.PublicationYear < 1000 || book.PublicationYear > 2026)
                throw new ArgumentException("Невірний рік публікації (має бути від 1000 до 2026)");

            if (book.Pages < 0 || book.Pages > 10000)
                throw new ArgumentException("Невірна кількість сторінок (має бути від 0 до 10000)");

            if (string.IsNullOrWhiteSpace(book.ISBN))
                throw new ArgumentException("ISBN обов'язковий");

            return await _bookRepository.CreateAsync(book);
        }

        public async Task<Book> UpdateBookAsync(Book book)
        {
            var existingBook = await _bookRepository.GetByIdAsync(book.Id);
            if (existingBook == null)
                throw new KeyNotFoundException("Книгу не знайдено");

            return await _bookRepository.UpdateAsync(book);
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            return await _bookRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
        {
            return await _context.Authors.ToListAsync();
        }
    }
}