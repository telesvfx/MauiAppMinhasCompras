// Importa a biblioteca SQLite para usar atributos como PrimaryKey e AutoIncrement
using SQLite;

namespace MauiAppMinhasCompras.Models
{
    // Define o modelo Produto, que representa cada item no banco de dados
    public class Produto
    {
        [PrimaryKey, AutoIncrement]
        // Indica que Id é a chave primária da tabela e será incrementado automaticamente
        public int Id { get; set; }

        // Campo para armazenar a descrição ou nome do produto
        public string Descricao { get; set; } = string.Empty;

        // Campo para armazenar a quantidade disponível do produto
        public double Quantidade { get; set; }

        // Campo para armazenar o preço do produto
        public double Preco { get; set; }
    }
}
