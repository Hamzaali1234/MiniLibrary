using Domain.Models;

namespace Domain.Interfaces;

public interface IAuthorRepository
{
    Task<Author> GetByIdAsync(int id);
    Task AddAsync(Author author);
    Task UpdateAsync(Author author);
    Task DeleteAsync(int id);
    Task<List<Author>> GetAllAsync();
}



