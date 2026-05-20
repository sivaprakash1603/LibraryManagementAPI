using LibraryManagement.Models;
using LibraryManagement.Models.DTOs;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            try{
                var books = _bookService.GetAllBooks();
                if (books == null || !books.Any())
                    return NotFound(new { message = "No books found" });
                return Ok(books);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            try{
                 var book = _bookService.GetBookByIdAsync(id);
                if (book == null)
                    return NotFound(new { message = "Book not found" });
                return Ok(book);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet("search")]
        public IActionResult GetBooksByTitle([FromQuery] string title)
        {
            try{
                 var books = _bookService.GetBooksByTitle(title);
                if (books == null || !books.Any())
                    return NotFound(new { message = "No books found with the given title" });
                return Ok(books);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPost]
        public IActionResult AddBook(AddBookRequest book)
        {
            try{
                if (book == null)
                    return BadRequest(new { message = "Book is null" });
                _bookService.AddBook(book);
                return Created("", new { message = "Book added successfully" });
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book book)
        {
            try{
            var existingBook = _bookService.GetBookByIdAsync(id);
            if (existingBook == null)
                return NotFound(new { message = "Book not found" });

            _bookService.UpdateBook(id, book);
            return NoContent();
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            try{
            var existingBook = _bookService.GetBookByIdAsync(id);
            if (existingBook == null)
                return NotFound(new { message = "Book not found" });

            _bookService.DeleteBook(id);
            return NoContent();
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}