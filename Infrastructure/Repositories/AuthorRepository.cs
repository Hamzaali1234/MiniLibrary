using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Dapper;

namespace Infrastructure.Repositories;

public class AuthorRepository : IAuthorRepository
{
    public async Task AddAsync(Author author)
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "insert into authors (name) values (@name)";
       await connection.ExecuteAsync(sql, author);
    }

    public async Task DeleteAsync(int id)
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "delete from authors where id = @id";
        connection.Execute(sql, new {id});
    }

    public async Task<List<Author>> GetAllAsync()
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "select * from authors";
        var authors = await connection.QueryAsync<Author>(sql);
        return authors.ToList();
    }

    public async Task <Author> GetByIdAsync(int id)
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "select * from authors where Id=@id";
        var author = await connection.QueryFirstOrDefaultAsync<Author>(sql,new {id});
        return author!;
    }

    public async Task UpdateAsync(Author author)
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "UPDATE Authors SET name = @Name, country = @Country WHERE Id = @id";  
        await connection.ExecuteAsync(sql, author);
    }


}
