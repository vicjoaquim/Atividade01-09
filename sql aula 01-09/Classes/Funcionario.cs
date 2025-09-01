using System;

namespace sql_aula_01_09.Classes
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public string Cargo { get; set; }

        public void RegistrarEmprestimo(Biblioteca biblioteca, Usuario usuario, Livro livro)
        {
            if (!livro.Disponivel)
            {
                Console.WriteLine($"Livro '{livro.Titulo}' não está disponível para empréstimo!");
                return;
            }

            Emprestimo emp = new Emprestimo
            {
                LivroEmprestado = livro,
                Usuario = usuario,
                DataEmprestimo = DateTime.Now,
                DataDevolucao = DateTime.Now.AddDays(7)
            };

            usuario.Historico.Add(emp);
            livro.Disponivel = false;
            biblioteca.Emprestimos.Add(emp);

            Console.WriteLine($"Empréstimo registrado por {Nome} para {usuario.Nome}: {livro.Titulo}");
        }
    }
}
