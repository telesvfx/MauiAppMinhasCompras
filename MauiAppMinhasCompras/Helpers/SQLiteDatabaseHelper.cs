// Importa o modelo Produto, que representa cada produto no banco
using MauiAppMinhasCompras.Models;
// Importa a biblioteca SQLite para manipular o banco de dados
using SQLite;

namespace MauiAppMinhasCompras.Helpers
{
    // Classe que ajuda a manipular o banco SQLite
    public class SQLiteDatabaseHelper
    {
        // Conexão assíncrona com o banco SQLite
        readonly SQLiteAsyncConnection _conn;

        // Construtor: recebe o caminho do banco e cria a tabela Produto se não existir
        public SQLiteDatabaseHelper(string path)
        {
            _conn = new SQLiteAsyncConnection(path); // cria conexão com o banco
            _conn.CreateTableAsync<Produto>().Wait(); // cria a tabela Produto de forma assíncrona
        }

        // Insere um produto no banco
        public Task<int> Insert(Produto p)
        {
            return _conn.InsertAsync(p); // retorna número de linhas afetadas
        }

        // Atualiza um produto existente
        public Task<List<Produto>> Update(Produto p)
        {
            // SQL que atualiza os campos Descricao, Quantidade e Preco do produto com Id específico
            string sql = "UPDATE Produto SET Descricao=?, Quantidade=?, Preco=? WHERE Id=?";

            // Executa a query passando os valores do produto
            return _conn.QueryAsync<Produto>(
                sql, p.Descricao, p.Quantidade, p.Preco, p.Id
            );
        }

        // Deleta um produto pelo Id
        public Task<int> Delete(int id)
        {
            return _conn.Table<Produto>().DeleteAsync(i => i.Id == id); // deleta de forma assíncrona
        }

        // Retorna todos os produtos do banco
        public Task<List<Produto>> GetAll()
        {
            return _conn.Table<Produto>().ToListAsync(); // converte a tabela em lista
        }

        // Procura produtos pela descrição
        public Task<List<Produto>> Search(string q)
        {
            // SQL que busca produtos cujo nome contenha a string 'q'
            string sql = "SELECT * Produto WHERE descricao LIKE '%" + q + "%'";

            return _conn.QueryAsync<Produto>(sql); // retorna lista de produtos encontrados
        }
    }
}
