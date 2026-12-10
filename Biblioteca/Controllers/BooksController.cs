using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Models;
using Biblioteca.Data;

public class BooksController : Controller
{
    private readonly LibraryContext _context;
    private readonly DocumentIndex _index;

    public BooksController(
        LibraryContext context,
        DocumentIndex index)
    {
        _context = context;
        _index = index;
    }

    // GET: Books
    public async Task<IActionResult> Index()
    {
        return View(await _context.Book.ToListAsync());
    }

    // GET: Books/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Book
            .FirstOrDefaultAsync(m => m.ID == id);

        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    // GET: Books/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Year,Price,Description,AuthorID,GenreID")]
        Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Add(book);

            await _context.SaveChangesAsync();

            // Actualizarea indexului semantic
            await _index.IndexBookAsync(_context, book.ID);

            return RedirectToAction(nameof(Index));
        }

        return View(book);
    }

    // GET: Books/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Book.FindAsync(id);

        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    // POST: Books/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("ID,Title,Year,Price,Description,AuthorID,GenreID")]
        Book book)
    {
        if (id != book.ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingBook = await _context.Book.FindAsync(id);

            if (existingBook == null)
            {
                return NotFound();
            }

            try
            {
                existingBook.Title = book.Title;
                existingBook.Year = book.Year;
                existingBook.Price = book.Price;
                existingBook.Description = book.Description;
                existingBook.AuthorID = book.AuthorID;
                existingBook.GenreID = book.GenreID;

                await _context.SaveChangesAsync();

                // Reindexarea cărții modificate
                await _index.IndexBookAsync(_context, book.ID);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(book.ID))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(book);
    }

    // GET: Books/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Book
            .FirstOrDefaultAsync(m => m.ID == id);

        if (book == null)
        {
            return NotFound();
        }

        return View(book);
    }

    // POST: Books/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var book = await _context.Book.FindAsync(id);

        if (book != null)
        {
            _context.Book.Remove(book);

            await _context.SaveChangesAsync();

            // Eliminarea cărții din index
            await _index.RemoveBookAsync(id.Value);
        }

        return RedirectToAction(nameof(Index));
    }

    private bool BookExists(int? id)
    {
        return _context.Book.Any(e => e.ID == id);
    }
}