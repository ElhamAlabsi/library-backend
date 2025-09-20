using Library.Application.DTOs;
using Library.Domain.Entities;
using Library.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Application.Interfaces;


namespace Library.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BookService _bookService;
        private readonly IBookAdoNetRepository _bookAdoNetRepository;

        public BooksController(BookService bookService, IBookAdoNetRepository bookAdoNetRepository)
        {
            _bookService = bookService;
            _bookAdoNetRepository = bookAdoNetRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBook(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> PostBook(CreateBookDto createBookDto)
        {
            var book = new Book
            {
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                Year = createBookDto.Year
            };
            var createdBook = await _bookService.AddBookAsync(book, createBookDto.CategoryIds);
            var bookDto = await _bookService.GetBookByIdAsync(createdBook.Id);
            return CreatedAtAction(nameof(GetBook), new { id = createdBook.Id }, bookDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, UpdateBookDto updateDto)
        {
            var updatedBook = await _bookService.UpdateBookAsync(id, updateDto);
            return updatedBook == null ? NotFound() : Ok(updatedBook);
        }

        // NEW: ADO.NET + Stored Procedure endpoint
        [HttpGet("with-categories-sp")]
        public async Task<ActionResult<IEnumerable<BookWithCategoriesDto>>> GetBooksWithCategoriesStoredProcedure()
        {
            var books = await _bookAdoNetRepository.GetAllBooksWithCategoriesAsync();
            return Ok(books);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            await _bookService.DeleteBookAsync(id);
            return NoContent();
        }
    }
}