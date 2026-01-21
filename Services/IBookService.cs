using BadApiTest;
using BadApiTest.Models;

namespace BookstoreApi.Services
{
    public interface IBookService
    {
        PagedResult<Book> GetAll(int page = 1, int pageSize = 10);
        Book? GetById(int id);
        Book Add(Book book);
        void Delete(int id);
    }
}
