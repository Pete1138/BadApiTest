namespace BadApiTest.Exceptions
{
    public class BookAlreadyExistsException : Exception
    {
        public int BookId { get; }

        public BookAlreadyExistsException(int bookId)
            : base($"A book with ID {bookId} already exists.")
        {
            BookId = bookId;
        }
    }
}
