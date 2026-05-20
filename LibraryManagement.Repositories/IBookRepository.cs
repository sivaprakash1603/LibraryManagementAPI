using LibraryManagement.Models;
namespace LibraryManagement.Repositories
{
    public interface IBookRepository
    {
        public IEnumerable<Book> GetAllBooks();
        public Book? GetBookByIdAsync(int id);
        public IEnumerable<Book> GetBooksByTitle(string title);
        public void AddBook(Book book);
        public void UpdateBook(int id, Book book);
        public void DeleteBook(int id);
    }
    
}