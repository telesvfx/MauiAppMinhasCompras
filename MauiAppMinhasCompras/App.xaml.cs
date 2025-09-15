// Importa o helper do banco de dados SQLite do projeto
using MauiAppMinhasCompras.Helpers;

namespace MauiAppMinhasCompras
{
    // Classe principal do aplicativo, que herda de Application 
    public partial class App : Application
    {
        // Variável estática para armazenar a instância do banco de dados
        // Isso garante que só exista uma instância do SQLiteDatabaseHelper
        static SQLiteDatabaseHelper _db = null!;

        // Propriedade pública para acessar o banco de dados
        public static SQLiteDatabaseHelper Db
        {
            get
            {
                // Verifica se a instância ainda não foi criada
                if (_db == null)
                {
                    // Define o caminho do arquivo SQLite no armazenamento local do dispositivo
                    string path = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData), // pasta de dados do app
                        "banco_sqlite_compras.db3"); // nome do arquivo do banco de dados

                    // Cria a instância do helper do SQLite passando o caminho do arquivo
                    _db = new SQLiteDatabaseHelper(path);
                }

                // Retorna a instância do banco de dados
                return _db;
            }
        }

        // Construtor da aplicação
        public App()
        {
            // Inicializa os componentes definidos no XAML 
            InitializeComponent();

            // Define a página principal do app
            // Comentar AppShell e abrir ListaProduto dentro de uma NavigationPage
            // Isso permite navegação entre páginas
            //MainPage = new AppShell();
            MainPage = new NavigationPage(new Views.ListaProduto());
        }
    }
}
