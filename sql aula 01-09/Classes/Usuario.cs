using System;
using System.Collections.Generic;

namespace sql_aula_01_09.Classes
{
    public class Usuario
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public List<Emprestimo> Historico { get; set; }

        public Usuario(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
            Historico = new List<Emprestimo>();
        }

        public void MostrarHistorico()
        {
            Console.WriteLine($"=== Histórico de {Nome} ===");
            foreach (var e in Historico)
            {
                Console.WriteLine($"{e.LivroEmprestado.Titulo} - Emprestado em {e.DataEmprestimo.ToShortDateString()}, devolução {e.DataDevolucao.ToShortDateString()}");
            }
            Console.WriteLine();
        }
    }
}
