using Microsoft.AspNetCore.Mvc;
using LibraryWebApp.Models;
using LibraryWebApp.Services;

namespace LibraryWebApp.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var books = await _bookService.GetAllBooksAsync();
                return View(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка при отриманні списку книг");
                TempData["Error"] = "Помилка в опрацюванні запиту";
                return View(new List<Book>());
            }
        }

        public async Task<IActionResult> CreateOrEdit(int? id)
        {
            try
            {
                ViewBag.Authors = await _bookService.GetAllAuthorsAsync();

                if (id == null)
                {
                    return View(new Book());
                }

                var book = await _bookService.GetBookByIdAsync(id.Value);
                if (book == null)
                {
                    return NotFound();
                }
                return View(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка при відкритті сторінки");
                TempData["Error"] = "Помилка в опрацюванні запиту";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveBook(Book book)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Authors = await _bookService.GetAllAuthorsAsync();
                    return View("CreateOrEdit", book);
                }

                if (book.Id == 0)
                {
                    await _bookService.CreateBookAsync(book);
                    TempData["Success"] = "Книгу успішно додано";
                }
                else
                {

                    await _bookService.UpdateBookAsync(book);
                    TempData["Success"] = "Книгу успішно оновлено";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                ViewBag.Authors = await _bookService.GetAllAuthorsAsync();
                return View("CreateOrEdit", book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка при збереженні книги");
                TempData["Error"] = "Помилка в опрацюванні запиту";
                ViewBag.Authors = await _bookService.GetAllAuthorsAsync();
                return View("CreateOrEdit", book);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _bookService.DeleteBookAsync(id);
                if (result)
                {
                    TempData["Success"] = "Книгу успішно видалено";
                }
                else
                {
                    TempData["Error"] = "Книгу не знайдено";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка при видаленні книги");
                TempData["Error"] = "Помилка в опрацюванні запиту";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}