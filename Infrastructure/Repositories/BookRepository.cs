
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    public async Task AddAsync(Book book)
    {
        using var connection = Database.connection();
        connection.Open();

        var sql = "insert into books (name, authorid, publicationyear) values (@Name, @AuthorId, @PublicationYear)";

        await connection.ExecuteAsync(sql, book);
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = Database.connection();
        connection.Open();

        var sql = "delete from books where id = @id";

        await connection.ExecuteAsync(sql, new { id });
    }

    public async Task<List<Book>> GetAllAsync()
    {
        using var connection = Database.connection();
        connection.Open();

        var sql = "select * from books";

        var books = await connection.QueryAsync<Book>(sql);

        return books.ToList();
    }

    public async Task<Book> GetByIdAsync(int id)
    {
        using var connection = Database.connection();
        connection.Open();

        var sql = "select * from books where id = @id";

        var book = await connection.QueryFirstOrDefaultAsync<Book>(sql, new { id });

        return book!;
    }

    public async Task UpdateAsync(Book book)
    {
        using var connection = Database.connection();
        connection.Open();

        var sql = "update books set name = @Name, authorid = @AuthorId, publicationyear = @PublicationYear where id = @Id";

        await connection.ExecuteAsync(sql, book);
    }
}
