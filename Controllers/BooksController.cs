using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using E_book2.Models;
using E_book2.Data;

namespace E_book2.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Details(int id)
        {
            var book = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Book
            {
                PublishedAt = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            [Bind("Title,ISBN,Description,Price,StockQuantity,IsEBook,FileFormat,PublishedAt")]
            Book book,
            string authorName,
            string categoryName)
        {
            ModelState.Remove("Author");
            ModelState.Remove("Category");

            if (string.IsNullOrWhiteSpace(authorName))
            {
                ModelState.AddModelError("authorName",
                    "Въведете автор.");
            }

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                ModelState.AddModelError("categoryName",
                    "Въведете категория.");
            }

            if (book.Price < 0 || book.StockQuantity < 0)
            {
                ModelState.AddModelError("",
                    "Цената и наличността не могат да бъдат отрицателни.");
            }

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            authorName = authorName.Trim();
            categoryName = categoryName.Trim();

            var author = _context.Authors
                .FirstOrDefault(a => a.Name == authorName);

            if (author == null)
            {
                author = new Author
                {
                    Name = authorName
                };

                _context.Authors.Add(author);
            }

            var category = _context.Categories
                .FirstOrDefault(c => c.Name == categoryName);

            if (category == null)
            {
                category = new Category
                {
                    Name = categoryName
                };

                _context.Categories.Add(category);
            }

            book.Author = author;
            book.Category = category;

            _context.Books.Add(book);
            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}