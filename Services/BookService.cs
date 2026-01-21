using System.Text.RegularExpressions;
using BadApiTest.Exceptions;
using BadApiTest.Models;

namespace BookstoreApi.Services
{
    public class BookService : IBookService
    {
        private static readonly object _lock = new object();
        private static int _nextId = 2;
        private static readonly List<Book> _books = new List<Book>()
        {
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 10.99m },
            new Book { Id = 2, Title = "1984", Author = "George Orwell", Price = 8.99m }
        };

        private readonly ILogger<BookService> _logger;

        public BookService(ILogger<BookService> logger)
        {
            _logger = logger;
        }

        private const int MaxPageSize = 100;

        private static string NormalizeForComparison(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            var noPunctuation = Regex.Replace(input, @"[\p{P}\p{S}]", "");
            var noSpaces = Regex.Replace(noPunctuation, @"\s+", "");
            return noSpaces.ToLowerInvariant();
        }

        private bool BookExistsByTitleAndAuthor(string title, string author)
        {
            var normalizedTitle = NormalizeForComparison(title);
            var normalizedAuthor = NormalizeForComparison(author);

            return _books.Exists(b =>
                NormalizeForComparison(b.Title) == normalizedTitle &&
                NormalizeForComparison(b.Author) == normalizedAuthor);
        }

        public PagedResult<Book> GetAll(int page = 1, int pageSize = 10)
        {
            if (page < 1)
            {
                throw new InvalidPaginationException("Page must be greater than or equal to 1.");
            }

            if (pageSize < 1)
            {
                throw new InvalidPaginationException("Page size must be greater than or equal to 1.");
            }

            if (pageSize > MaxPageSize)
            {
                throw new InvalidPaginationException($"Page size cannot exceed {MaxPageSize}.");
            }

            var totalCount = _books.Count;
            var items = _books
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            _logger.LogDebug("Retrieving books. Page: {Page}, PageSize: {PageSize}, TotalCount: {TotalCount}", page, pageSize, totalCount);

            return new PagedResult<Book>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public Book? GetById(int id)
        {
            var book = _books.Find(b => b.Id == id);
            if (book == null)
            {
                _logger.LogDebug("Book with ID {BookId} not found", id);
            }
            return book;
        }

        public Book Add(Book book)
        {
            lock (_lock)
            {
                if (book.Id > 0 && _books.Exists(b => b.Id == book.Id))
                {
                    _logger.LogWarning("Attempted to add book with existing ID {BookId}", book.Id);
                    throw new BookAlreadyExistsException(book.Id);
                }

                if (BookExistsByTitleAndAuthor(book.Title, book.Author))
                {
                    _logger.LogWarning("Attempted to add duplicate book '{Title}' by '{Author}'", book.Title, book.Author);
                    throw new DuplicateBookException(book.Title, book.Author);
                }

                book.Id = Interlocked.Increment(ref _nextId);
                _books.Add(book);
            }
            _logger.LogInformation("Added book '{Title}' by {Author} with ID {BookId}", book.Title, book.Author, book.Id);
            return book;
        }

        public void Delete(int id)
        {
            lock (_lock)
            {
                var book = _books.Find(b => b.Id == id);
                if (book == null)
                {
                    _logger.LogWarning("Attempted to delete non-existent book with ID {BookId}", id);
                    throw new BookNotFoundException(id);
                }
                _books.Remove(book);
                _logger.LogInformation("Deleted book '{Title}' with ID {BookId}", book.Title, id);
            }
        }
    }
}
