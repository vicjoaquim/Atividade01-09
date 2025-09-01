using System;
using sql_aula_01_09.Classes;

class Program
{
    static void Main()
    {
        // Criando biblioteca
        Biblioteca biblioteca = new Biblioteca();

        // Criando livros
        Livro l1 = new Livro { Titulo = "O Senhor dos Anéis", Autor = "J.R.R. Tolkien", AnoPublicacao = 1954, Disponivel = true };
        Livro l2 = new Livro { Titulo = "Harry Potter", Autor = "J.K. Rowling", AnoPublicacao = 1997, Disponivel = true };
        biblioteca.AdicionarLivro(l1);
        biblioteca.AdicionarLivro(l2);

        // Criando usuários
        Usuario u1 = new Usuario("Carlos", 21);
        Usuario u2 = new Usuario("Ana", 19);
        biblioteca.RegistrarUsuario(u1);
        biblioteca.RegistrarUsuario(u2);

        // Criando funcionário
        Funcionario f1 = new Funcionario { Nome = "João", Cargo = "Atendente" };
        biblioteca.ContratarFuncionario(f1);

        // Registrando empréstimos
        f1.RegistrarEmprestimo(biblioteca, u1, l1);
        f1.RegistrarEmprestimo(biblioteca, u2, l2);

        // Mostrando histórico dos usuários
        u1.MostrarHistorico();
        u2.MostrarHistorico();

        // Mostrando todos os empréstimos da biblioteca
        Console.WriteLine("=== Empréstimos Registrados na Biblioteca ===");
        foreach (var e in biblioteca.Emprestimos)
        {
            e.MostrarDetalhes();
        }

        // Mostrando catálogo atualizado
        biblioteca.MostrarCatalogo();
    }
}
