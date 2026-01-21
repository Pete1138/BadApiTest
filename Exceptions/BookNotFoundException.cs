namespace BadApiTest.Exceptions
{
    public class BookNotFoundException : Exception
    {
        public int BookId { get; }

        public BookNotFoundException(int bookId)
            : base($"A book with ID {bookId} was not found.")
        {
            BookId = bookId;
        }
    }
}
