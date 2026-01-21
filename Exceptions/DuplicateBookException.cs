namespace BadApiTest.Exceptions
{
    public class DuplicateBookException : Exception
    {
        public string Title { get; }
        public string Author { get; }

        public DuplicateBookException(string title, string author)
            : base($"A book with title '{title}' by author '{author}' already exists.")
        {
            Title = title;
            Author = author;
        }
    }
}
