using Asp.Versioning;
using BadApiTest.Models;
using BookstoreApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreApi.Controllers
{
  [ApiController]
  [ApiVersion(1.0)]
  [Route("api/v{version:apiVersion}/books")]
  public class BooksController : ControllerBase
  {
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
      _bookService = bookService;
    }

    [HttpGet("{id}")]
    public IActionResult GetBookById(int id)
    {
      var book = _bookService.GetById(id);
      if (book is null)
      {
        return NotFound();
      }
      return Ok(book);
    }

    [HttpGet]
    public IActionResult GetAllBooks([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
      return Ok(_bookService.GetAll(page, pageSize));
    }

    [HttpPost]
    public IActionResult AddBook(Book newBook)
    {
      if (newBook == null)
      {
        return BadRequest();
      }

      var added = _bookService.Add(newBook);
      return CreatedAtAction(nameof(GetBookById), new { id = added.Id }, added);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteBook(int id)
    {
      _bookService.Delete(id);
      return NoContent();
    }
  }

}
