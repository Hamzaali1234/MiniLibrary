using Domain.Models;

namespace Domain.Interfaces;

public interface IBookRepository
{
   Task <Book> GetByIdAsync(int id);
    Task AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(int id);
    Task <List<Book>> GetAllAsync();
}
