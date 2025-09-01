using System;

namespace sql_aula_01_09.Classes
{
    public class Emprestimo
    {
        public Livro LivroEmprestado { get; set; }
        public Usuario Usuario { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime DataDevolucao { get; set; }

        public void MostrarDetalhes()
        {
            Console.WriteLine($"Livro: {LivroEmprestado.Titulo}, Usuário: {Usuario.Nome}, Devolução: {DataDevolucao.ToShortDateString()}");
        }
    }
}
