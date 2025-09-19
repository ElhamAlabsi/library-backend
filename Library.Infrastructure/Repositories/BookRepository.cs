using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Domain.Entities;
using Library.Infrastructure.Data;
using Library.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        public BookRepository(LibraryDbContext context) => _context = context;

        public async Task<Book> AddAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books
                .Include(b => b.BookCategories)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.BookCategories)
                .ThenInclude(bc => bc.Category)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.BookCategories)
                .ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Book> UpdateAsync(Book book, List<int> categoryIds)
        {
            // Update book properties
            _context.Entry(book).State = EntityState.Modified;

            // Handle categories - remove old, add new
            await _context.BookCategories
                .Where(bc => bc.BookId == book.Id)
                .ExecuteDeleteAsync(); // EF 7+ feature

            if (categoryIds?.Any() == true)
            {
                var bookCategories = categoryIds.Select(cId => new BookCategory
                {
                    BookId = book.Id,
                    CategoryId = cId
                });

                await _context.BookCategories.AddRangeAsync(bookCategories);
            }

            await _context.SaveChangesAsync();
            return await GetByIdAsync(book.Id); // Return with categories loaded
        }

        public Task<Book> UpdateAsync(Book book)
        {
            throw new NotImplementedException();
        }
    }
}
