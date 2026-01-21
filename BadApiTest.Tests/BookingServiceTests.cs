using BadApiTest.Exceptions;
using BadApiTest.Models;
using BookstoreApi.Services;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;

namespace BadApiTest.Tests
{
    [TestFixture]
    public class BookServiceTests
    {
        private BookService _bookService = null!;

        [SetUp]
        public void TestSetup()
        {
            _bookService = new BookService(NullLogger<BookService>.Instance);
        }

        #region GetAll Tests

        [Test]
        public void GetAll_ReturnsAllBooks()
        {
            var books = _bookService.GetAll();

            Assert.That(books, Is.Not.Null);
            Assert.That(books.Items.Count, Is.GreaterThanOrEqualTo(2));
        }

        [Test]
        public void GetAll_ReturnsEnumerableOfBooks()
        {
            var books = _bookService.GetAll();

            Assert.That(books, Is.InstanceOf<PagedResult<Book>>());
        }

        #endregion

        #region GetById Tests

        [Test]
        public void GetById_WithExistingId_ReturnsBook()
        {
            var book = _bookService.GetById(1);

            Assert.That(book, Is.Not.Null);
            Assert.That(book!.Id, Is.EqualTo(1));
        }

        [Test]
        public void GetById_WithNonExistingId_ReturnsNull()
        {
            var book = _bookService.GetById(99999);

            Assert.That(book, Is.Null);
        }

        [Test]
        public void GetById_WithZeroId_ReturnsNull()
        {
            var book = _bookService.GetById(0);

            Assert.That(book, Is.Null);
        }

        [Test]
        public void GetById_WithNegativeId_ReturnsNull()
        {
            var book = _bookService.GetById(-1);

            Assert.That(book, Is.Null);
        }

        #endregion

        #region Add Tests

        [Test]
        public void Add_WithValidBook_ReturnsBookWithAssignedId()
        {
            var newBook = new Book
            {
                Title = "Test Book",
                Author = "Test Author",
                Price = 19.99m
            };

            var addedBook = _bookService.Add(newBook);

            Assert.That(addedBook, Is.Not.Null);
            Assert.That(addedBook.Id, Is.GreaterThan(0));
            Assert.That(addedBook.Title, Is.EqualTo("Test Book"));
            Assert.That(addedBook.Author, Is.EqualTo("Test Author"));
        }

        [Test]
        public void Add_WithValidBook_BookCanBeRetrieved()
        {
            var newBook = new Book
            {
                Title = "Retrievable Book",
                Author = "Some Author",
                Price = 15.00m
            };

            var addedBook = _bookService.Add(newBook);
            var retrievedBook = _bookService.GetById(addedBook.Id);

            Assert.That(retrievedBook, Is.Not.Null);
            Assert.That(retrievedBook!.Title, Is.EqualTo("Retrievable Book"));
        }

        [Test]
        public void Add_WithExistingId_ThrowsBookAlreadyExistsException()
        {
            var bookWithExistingId = new Book
            {
                Id = 1,
                Title = "Duplicate Book",
                Author = "Some Author",
                Price = 10.00m
            };

            Assert.Throws<BookAlreadyExistsException>(() => _bookService.Add(bookWithExistingId));
        }

        [Test]
        public void Add_WithZeroId_AssignsNewId()
        {
            var book = new Book
            {
                Id = 0,
                Title = "Zero ID Book",
                Author = "Author",
                Price = 5.00m
            };

            var addedBook = _bookService.Add(book);

            Assert.That(addedBook.Id, Is.GreaterThan(0));
        }

        [Test]
        public void Add_WithNullPrice_AddsBookSuccessfully()
        {
            var book = new Book
            {
                Title = "No Price Book",
                Author = "Author",
                Price = null
            };

            var addedBook = _bookService.Add(book);

            Assert.That(addedBook, Is.Not.Null);
            Assert.That(addedBook.Price, Is.Null);
        }

        [Test]
        public void Add_MultipleBooks_AssignsUniqueIds()
        {
            var book1 = new Book { Title = "Book One", Author = "Author 1" };
            var book2 = new Book { Title = "Book Two", Author = "Author 2" };

            var added1 = _bookService.Add(book1);
            var added2 = _bookService.Add(book2);

            Assert.That(added1.Id, Is.Not.EqualTo(added2.Id));
        }

        [Test]
        public void Add_WithEmptyTitle_AddsBookSuccessfully()
        {
            var book = new Book
            {
                Title = string.Empty,
                Author = "Author",
                Price = 10.00m
            };

            var addedBook = _bookService.Add(book);

            Assert.That(addedBook, Is.Not.Null);
            Assert.That(addedBook.Title, Is.EqualTo(string.Empty));
        }

        [Test]
        public void Add_WithDuplicateTitleAndAuthor_ThrowsDuplicateBookException()
        {
            var book = new Book
            {
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                Price = 15.00m
            };

            Assert.Throws<DuplicateBookException>(() => _bookService.Add(book));
        }

        [Test]
        public void Add_WithDuplicateTitleAndAuthor_CaseInsensitive_ThrowsDuplicateBookException()
        {
            var book = new Book
            {
                Title = "THE GREAT GATSBY",
                Author = "f. scott fitzgerald",
                Price = 15.00m
            };

            Assert.Throws<DuplicateBookException>(() => _bookService.Add(book));
        }

        [Test]
        public void Add_WithDuplicateTitleAndAuthor_DifferentSpacing_ThrowsDuplicateBookException()
        {
            var book = new Book
            {
                Title = "The  Great   Gatsby",
                Author = "F.   Scott   Fitzgerald",
                Price = 15.00m
            };

            Assert.Throws<DuplicateBookException>(() => _bookService.Add(book));
        }

        [Test]
        public void Add_WithDuplicateTitleAndAuthor_DifferentPunctuation_ThrowsDuplicateBookException()
        {
            var book = new Book
            {
                Title = "The Great Gatsby!",
                Author = "F Scott Fitzgerald",
                Price = 15.00m
            };

            Assert.Throws<DuplicateBookException>(() => _bookService.Add(book));
        }

        [Test]
        public void Add_WithSameTitleDifferentAuthor_AddsSuccessfully()
        {
            var book = new Book
            {
                Title = "The Great Gatsby",
                Author = "Different Author",
                Price = 15.00m
            };

            var addedBook = _bookService.Add(book);

            Assert.That(addedBook, Is.Not.Null);
            Assert.That(addedBook.Id, Is.GreaterThan(0));
        }

        [Test]
        public void Add_WithSameAuthorDifferentTitle_AddsSuccessfully()
        {
            var book = new Book
            {
                Title = "Different Title",
                Author = "F. Scott Fitzgerald",
                Price = 15.00m
            };

            var addedBook = _bookService.Add(book);

            Assert.That(addedBook, Is.Not.Null);
            Assert.That(addedBook.Id, Is.GreaterThan(0));
        }

        [Test]
        public void DuplicateBookException_ContainsTitleAndAuthor()
        {
            var book = new Book
            {
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                Price = 15.00m
            };

            var exception = Assert.Throws<DuplicateBookException>(() => _bookService.Add(book));

            Assert.That(exception!.Title, Is.EqualTo("The Great Gatsby"));
            Assert.That(exception.Author, Is.EqualTo("F. Scott Fitzgerald"));
            Assert.That(exception.Message, Does.Contain("The Great Gatsby"));
            Assert.That(exception.Message, Does.Contain("F. Scott Fitzgerald"));
        }

        #endregion

        #region Delete Tests

        [Test]
        public void Delete_WithNonExistingId_ThrowsBookNotFoundException()
        {
            Assert.Throws<BookNotFoundException>(() => _bookService.Delete(99999));
        }

        [Test]
        public void Delete_WithNegativeId_ThrowsBookNotFoundException()
        {
            Assert.Throws<BookNotFoundException>(() => _bookService.Delete(-1));
        }

        [Test]
        public void Delete_WithZeroId_ThrowsBookNotFoundException()
        {
            Assert.Throws<BookNotFoundException>(() => _bookService.Delete(0));
        }

        [Test]
        public void Delete_WithExistingBook_RemovesBook()
        {
            var newBook = new Book
            {
                Title = "Book To Delete",
                Author = "Author",
                Price = 10.00m
            };
            var addedBook = _bookService.Add(newBook);
            var bookId = addedBook.Id;

            _bookService.Delete(bookId);

            var deletedBook = _bookService.GetById(bookId);
            Assert.That(deletedBook, Is.Null);
        }

        [Test]
        public void Delete_SameBookTwice_ThrowsBookNotFoundExceptionOnSecondDelete()
        {
            var newBook = new Book
            {
                Title = "Double Delete Book",
                Author = "Author",
                Price = 10.00m
            };
            var addedBook = _bookService.Add(newBook);
            var bookId = addedBook.Id;

            _bookService.Delete(bookId);

            Assert.Throws<BookNotFoundException>(() => _bookService.Delete(bookId));
        }

        #endregion

        #region Exception Message Tests

        [Test]
        public void BookNotFoundException_ContainsBookId()
        {
            var exception = Assert.Throws<BookNotFoundException>(() => _bookService.Delete(12345));

            Assert.That(exception!.BookId, Is.EqualTo(12345));
            Assert.That(exception.Message, Does.Contain("12345"));
        }

        [Test]
        public void BookAlreadyExistsException_ContainsBookId()
        {
            var book = new Book { Id = 1, Title = "Test", Author = "Test" };

            var exception = Assert.Throws<BookAlreadyExistsException>(() => _bookService.Add(book));

            Assert.That(exception!.BookId, Is.EqualTo(1));
            Assert.That(exception.Message, Does.Contain("1"));
        }

        #endregion
    }
}
