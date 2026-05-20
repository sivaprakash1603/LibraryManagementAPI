namespace LibraryManagement.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public int AvailableCopies { get; set; }
        public override string ToString()
        {
            return $"{Title} by {Author} (ISBN: {ISBN}, Published: {PublicationYear}) - Available Copies: {AvailableCopies}";
        }
    }
}