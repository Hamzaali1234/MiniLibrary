using Npgsql;

namespace Infrastructure.Data;

public static class Database
{
    private static readonly string ConnectionString =
        "Host=localhost;Port=5432;Database=MiniLibrary;Username=postgres;Password=2009";

    public static NpgsqlConnection connection()
    {
        return new NpgsqlConnection(ConnectionString);
    }
}