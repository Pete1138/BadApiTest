# BadApiTest - A Simple Api Controller and Tests

# Project Improvements

This document summarizes all the improvements made to the Bookstore API project.

## 1. Thread-Safe ID Generation

**File:** `Services/BookService.cs`

Replaced the simple increment operator with `Interlocked.Increment` for thread-safe ID generation when adding new books.

```csharp
// Before
book.Id = _nextId++;

// After
book.Id = Interlocked.Increment(ref _nextId);
```

## 2. Global Exception Handling Middleware

**Files:**
- `Middleware/ExceptionHandlingMiddleware.cs` (new)
- `Program.cs` (updated)

Added a centralized exception handling middleware that:
- Catches all unhandled exceptions
- Logs errors using `ILogger`
- Returns consistent JSON error responses
- Maps specific exceptions to appropriate HTTP status codes:

| Exception | HTTP Status Code |
|-----------|------------------|
| `BookNotFoundException` | 404 Not Found |
| `BookAlreadyExistsException` | 409 Conflict |
| `DuplicateBookException` | 409 Conflict |
| `InvalidPaginationException` | 400 Bad Request |
| Other exceptions | 500 Internal Server Error |

## 3. Custom Exception Types

**Files:** `Exceptions/` directory

Created domain-specific exceptions for better error handling:

- **`BookNotFoundException`** - Thrown when attempting to delete a non-existent book
- **`BookAlreadyExistsException`** - Thrown when adding a book with an existing ID
- **`InvalidPaginationException`** - Thrown for invalid pagination parameters
- **`DuplicateBookException`** - Thrown when adding a book with duplicate title/author

Each exception includes relevant context (e.g., `BookId`, `Title`, `Author`) for debugging.

## 4. Service Layer Logging

**File:** `Services/BookService.cs`

Added structured logging throughout the BookService:

| Method | Log Level | Description |
|--------|-----------|-------------|
| `GetAll` | Debug | Page, page size, and total count |
| `GetById` | Debug | When book is not found |
| `Add` | Warning | Duplicate ID or title/author attempts |
| `Add` | Information | Successful book additions |
| `Delete` | Warning | Non-existent book deletion attempts |
| `Delete` | Information | Successful deletions |

## 5. Comprehensive Unit Tests

**File:** `BadApiTest.Tests/BookingServiceTests.cs`

Added extensive test coverage for BookService including:

### GetAll Tests
- Returns all books
- Returns correct type (`PagedResult<Book>`)

### GetById Tests
- Returns book when found
- Returns null for non-existing, zero, and negative IDs

### Add Tests
- Successfully adds books with auto-assigned IDs
- Validates duplicate ID detection
- Validates duplicate title/author detection (case-insensitive, ignores spaces/punctuation)
- Handles edge cases (null price, empty title, zero ID)

### Delete Tests
- Successfully removes existing books
- Throws appropriate exceptions for invalid IDs
- Prevents double-deletion

### Exception Tests
- Validates exception messages contain relevant information

## 6. Pagination Support

**Files:**
- `Models/PagedResult.cs` (new)
- `Services/IBookService.cs` (updated)
- `Services/BookService.cs` (updated)
- `BooksController.cs` (updated)

Implemented pagination for the `GetAll` endpoint:

- **Default values:** Page 1, 10 results per page
- **Maximum page size:** 100 results
- **Query parameters:** `?page=1&pageSize=10`

**Response format:**
```json
{
  "items": [...],
  "page": 1,
  "pageSize": 10,
  "totalCount": 50,
  "totalPages": 5
}
```

**Validation:**
- Page must be >= 1
- Page size must be >= 1 and <= 100

## 7. Duplicate Book Detection

**File:** `Services/BookService.cs`

Added validation to prevent adding books with duplicate title and author combinations:

- **Case-insensitive comparison**
- **Ignores whitespace differences**
- **Ignores punctuation**

Examples that would be considered duplicates:
- "The Great Gatsby" vs "THE GREAT GATSBY"
- "F. Scott Fitzgerald" vs "F Scott Fitzgerald"
- "The  Great   Gatsby" vs "The Great Gatsby"

## 8. Model Validation with DataAnnotations

**File:** `Models/Book.cs`

Implemented declarative validation using `System.ComponentModel.DataAnnotations` attributes on the Book model. This provides automatic request validation when used with the `[ApiController]` attribute.

### Title Validation
```csharp
[Required(ErrorMessage = "Title is required")]
[MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
[MinLength(1)]
[RegularExpression(@"^[a-zA-Z0-9\s\-\.\,\'\""]+$", ErrorMessage = "Title contains invalid characters")]
public string Title { get; set; }
```

### Author Validation
```csharp
[Required(ErrorMessage = "Author is required")]
[MaxLength(100, ErrorMessage = "Author cannot exceed 100 characters")]
[MinLength(3)]
[RegularExpression(@"^[a-zA-Z\s\-\.\,\']+$", ErrorMessage = "Author contains invalid characters")]
public string Author { get; set; }
```

### Price Validation
```csharp
[Range(0, 100, ErrorMessage = "Price must be non-negative")]
public decimal? Price { get; set; }
```

**Benefits:**
- Automatic 400 Bad Request responses for invalid data
- Consistent error messages
- Self-documenting model constraints
- Validation logic centralized in the model

## 9. API Versioning

**Files:**
- `Program.cs`
- `BooksController.cs`

Implemented API versioning using the `Asp.Versioning` package to support backward compatibility and API evolution.

### Configuration
```csharp
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});
```

### Controller Setup
```csharp
[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/books")]
public class BooksController : ControllerBase
```

**Features:**
- **URL-based versioning:** `/api/v1/books`, `/api/v2/books`
- **Default version:** 1.0 when not specified
- **Version reporting:** API versions included in response headers
- **Future-proof:** Easy to add v2, v3, etc. without breaking existing clients

## 10. SOLID Principles - Single Responsibility

**Files:**
- `BooksController.cs`
- `Services/BookService.cs`
- `Services/IBookService.cs`

Applied the Single Responsibility Principle (SRP) by separating concerns between the controller and service layers.

### Controller Responsibilities (HTTP/API concerns only)
```csharp
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    [HttpGet]
    public IActionResult GetAllBooks([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        return Ok(_bookService.GetAll(page, pageSize));
    }

    [HttpPost]
    public IActionResult AddBook(Book newBook)
    {
        var added = _bookService.Add(newBook);
        return CreatedAtAction(nameof(GetBookById), new { id = added.Id }, added);
    }
}
```

The controller is responsible for:
- HTTP request/response handling
- Route definitions
- Parameter binding (`[FromQuery]`, `[FromBody]`)
- HTTP status code responses
- Content negotiation

### Service Responsibilities (Business logic only)
```csharp
public class BookService : IBookService
{
    public PagedResult<Book> GetAll(int page, int pageSize)
    {
        // Pagination validation
        // Data retrieval
        // Logging
    }

    public Book Add(Book book)
    {
        // Duplicate ID check
        // Duplicate title/author check
        // ID generation
        // Persistence
        // Logging
    }
}
```

The service is responsible for:
- Business rule validation
- Data manipulation
- Domain logic (duplicate detection, ID generation)
- Logging business events
- Throwing domain-specific exceptions

### Interface Abstraction
```csharp
public interface IBookService
{
    PagedResult<Book> GetAll(int page = 1, int pageSize = 10);
    Book? GetById(int id);
    Book Add(Book book);
    void Delete(int id);
}
```

**Benefits:**
- **Testability:** Services can be unit tested without HTTP concerns
- **Maintainability:** Changes to business logic don't affect controllers
- **Dependency Injection:** Easy to swap implementations
- **Separation of Concerns:** Each class has one reason to change
- **Reusability:** Service can be used by other controllers or background jobs

## 11. Project Infrastructure

### Git Repository
- Initialized git repository
- Added comprehensive `.gitignore` for .NET projects
- Pushed to GitHub: https://github.com/Pete1138/BadApiTest

### Test Project Dependencies
- Added `Microsoft.Extensions.Logging.Abstractions` for `NullLogger<T>` in tests

## Project Structure

```
BadApiTest/
├── BooksController.cs
├── Program.cs
├── Exceptions/
│   ├── BookAlreadyExistsException.cs
│   ├── BookNotFoundException.cs
│   ├── DuplicateBookException.cs
│   └── InvalidPaginationException.cs
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── Models/
│   ├── Book.cs
│   └── PagedResult.cs
├── Services/
│   ├── BookService.cs
│   └── IBookService.cs
└── BadApiTest.Tests/
    └── BookingServiceTests.cs
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/books?page=1&pageSize=10` | Get paginated list of books |
| GET | `/api/v1/books/{id}` | Get book by ID |
| POST | `/api/v1/books` | Add a new book |
| DELETE | `/api/v1/books/{id}` | Delete a book |

# Other Improvements
- Validation in service layer. Currently not tested because dataannotations are on book.
- Only locking in Add and Delete -reads could be unpredictable if add/delete happen at the same time. Add lock (_lock) { ... } around GetAll and GetById
- Async/Await if using blocking external resources (e.g. db)
- DTOs if app complexity increases
- Authentication & Authorization (on CRUD methods especially) - [Authorize]
- HTTPS redirection, XSS etc
- Integration tests for controller (e.g., with WebApplicationFactory, mock service) to verify HTTP responses. Test that deleting a missing book returns 404 for example.
- Fix Id generation gaps (if needed/desired?)
- Swagger docs integration
- Change List to a ConcurrentDictionary to improve Find performance and thread safety, or switch to a database - EF core
- Initialisation of _nextId. Seed data can change, which may break the initial value. Instead: private static int _nextId = _books.Count == 0 ? 0 : _books.Max(b => b.Id);
- options.ApiVersionReader = new UrlSegmentApiVersionReader();
- Pagination validation tests - page <1, pageSize < 1, pageSize > 100
- Concurrency tests, e.g. run 50 tasks calling Add and assert

