using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Application.DTOs;
using Library.Application.Interfaces;
using Library.Domain.Entities;

namespace Library.Application.Services
{
    public class BookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ICategoryRepository _categoryRepository;

        public BookService(IBookRepository bookRepository, ICategoryRepository categoryRepository)
        {
            _bookRepository = bookRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Year = b.Year,
                CategoryIds = b.BookCategories?.Select(bc => bc.CategoryId).ToList() ?? new List<int>(),
                Categories = b.BookCategories?
                                .Where(bc => bc.Category != null)
                                .Select(bc => new CategoryDto
                                {
                                    Id = bc.CategoryId,
                                    Name = bc.Category.Name
                                }).ToList() ?? new List<CategoryDto>()
            });
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return null;

            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Year = book.Year,
                CategoryIds = book.BookCategories?.Select(bc => bc.CategoryId).ToList() ?? new List<int>(),
                Categories = book.BookCategories?
                    .Where(bc => bc.Category != null)
                    .Select(bc => new CategoryDto
                    {
                        Id = bc.CategoryId,
                        Name = bc.Category.Name
                    }).ToList() ?? new List<CategoryDto>()
            };
        }

        public async Task<Book> AddBookAsync(Book book, List<int> categoryIds)
        {
            var categories = await _categoryRepository.GetByIdsAsync(categoryIds);

            book.BookCategories = categories.Select(c => new BookCategory
            {
                Book = book,
                CategoryId = c.Id
            }).ToList();

            return await _bookRepository.AddAsync(book);
        }

        public async Task<BookDto> UpdateBookAsync(int id, UpdateBookDto updateDto)
        {
            var existingBook = await _bookRepository.GetByIdAsync(id);
            if (existingBook == null) return null;

            existingBook.Title = updateDto.Title;
            existingBook.Author = updateDto.Author;
            existingBook.Year = updateDto.Year;

            await _bookRepository.UpdateAsync(existingBook, updateDto.CategoryIds);
            return await GetBookByIdAsync(id);
        }


        public async Task DeleteBookAsync(int id)
        {
            await _bookRepository.DeleteAsync(id);
        }
    }
}

