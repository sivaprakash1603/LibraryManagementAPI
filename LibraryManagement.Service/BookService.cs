using LibraryManagement.Models;
using LibraryManagement.Models.DTOs;
using LibraryManagement.Repositories;
namespace LibraryManagement.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public IEnumerable<Book> GetAllBooks()
        {
            return _bookRepository.GetAllBooks();
        }

        public Book? GetBookByIdAsync(int id)
        {
            return _bookRepository.GetBookByIdAsync(id);
        }
        public IEnumerable<Book> GetBooksByTitle(string title)
        {
            return _bookRepository.GetBooksByTitle(title);
        }

        public void AddBook(AddBookRequest book)
        {
                var newBook = new Book
                {
                    BookId = generateBookId(),
                    Title = book.Title,
                    Author = book.Author,
                    ISBN = book.ISBN,
                    PublicationYear = book.PublicationYear,
                    AvailableCopies = book.AvailableCopies
                };
            _bookRepository.AddBook(newBook);
        }

        public void UpdateBook(int id, Book book)
        {
            _bookRepository.UpdateBook(id, book);
        }

        public void DeleteBook(int id)
        {
            _bookRepository.DeleteBook(id);
        }

        public int generateBookId()
        {
            var books = _bookRepository.GetAllBooks();
            if (books.Any())
            {
                return books.Max(b => b.BookId) + 1;
            }
            else
            {
                return 1; // Start with 1 if there are no books
            }
        }
    }
}