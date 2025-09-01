using System;
using System.Collections.Generic;

namespace sql_aula_01_09.Classes
{
    public class Biblioteca
    {
        private List<Livro> catalogo;
        private List<Usuario> usuarios;
        private List<Funcionario> funcionarios;
        public List<Emprestimo> Emprestimos { get; set; }

        public Biblioteca()
        {
            catalogo = new List<Livro>();
            usuarios = new List<Usuario>();
            funcionarios = new List<Funcionario>();
            Emprestimos = new List<Emprestimo>();
        }

        public void AdicionarLivro(Livro livro) => catalogo.Add(livro);

        public void RegistrarUsuario(Usuario u) => usuarios.Add(u);

        public void ContratarFuncionario(Funcionario f) => funcionarios.Add(f);

        public void MostrarCatalogo()
        {
            Console.WriteLine("=== Catálogo da Biblioteca ===");
            foreach (var l in catalogo)
                l.MostrarInformacoes();
            Console.WriteLine();
        }
    }
}
