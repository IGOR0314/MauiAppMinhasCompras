using MauiAppMinhasCompras.Models;
using SQLite;

namespace MauiAppMinhasCompras.Helpers;

public class SQLiteDatabaseHelper
{
    private readonly SQLiteAsyncConnection _conn;

    public SQLiteDatabaseHelper(string dbPath)
    {
        _conn = new SQLiteAsyncConnection(dbPath);

        _conn.CreateTableAsync<Produto>().Wait();

        AdicionarColunaCategoria();
    }

    private void AdicionarColunaCategoria()
    {
        try
        {
            _conn.ExecuteAsync(
                "ALTER TABLE Produto ADD COLUMN Categoria TEXT").Wait();
        }
        catch
        {
            // A coluna já existe ou não é necessário adicioná-la.
        }
    }

    public Task<List<Produto>> GetAll()
    {
        return _conn
            .Table<Produto>()
            .ToListAsync();
    }

    public Task<int> Insert(Produto produto)
    {
        return _conn.InsertAsync(produto);
    }

    public Task<int> Update(Produto produto)
    {
        return _conn.UpdateAsync(produto);
    }

    public Task<int> Delete(Produto produto)
    {
        return _conn.DeleteAsync(produto);
    }

    public Task<List<Produto>> Search(string q)
    {
        return _conn.QueryAsync<Produto>(
            "SELECT * FROM Produto WHERE Descricao LIKE ?",
            "%" + q + "%");
    }
}