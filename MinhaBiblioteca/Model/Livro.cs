using System;
using System.Collections.Generic;
using System.Text;

namespace MinhaBiblioteca.Model
{
    public class Livro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public int AnoPublicacao { get; set; }
        public string Genero { get; set; }
        public bool Disponivel { get; set; }

        public Livro()
        {
            Disponivel = true;
        }

        public Livro(int id, string titulo, string autor, string isbn, int anoPublicacao, string genero)
        {
            Id = id;
            Titulo = titulo;
            Autor = autor;
            ISBN = isbn;
            AnoPublicacao = anoPublicacao;
            Genero = genero;
            Disponivel = true;
        }

        public override string ToString()
        {
            return $"[{Id}] {Titulo} - {Autor} ({AnoPublicacao})";
        }
    }
}
