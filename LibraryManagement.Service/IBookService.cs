using LibraryManagement.Models;
using LibraryManagement.Models.DTOs;
namespace LibraryManagement.Services
{
    public interface IBookService
    {
        public IEnumerable<Book> GetAllBooks();
        public Book? GetBookByIdAsync(int id);
        public IEnumerable<Book> GetBooksByTitle(string title);
        public void AddBook(AddBookRequest book);
        public void UpdateBook(int id, Book book);
        public void DeleteBook(int id);
    }
}