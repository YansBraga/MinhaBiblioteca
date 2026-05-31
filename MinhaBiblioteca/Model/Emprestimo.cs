using MinhaBiblioteca.Enums;

namespace MinhaBiblioteca.Model
{
    public class Emprestimo
    {
        public int Id { get; set; }
        public int LivroId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime DataPrevistaDevolucao { get; set; }
        public DateTime? DataDevolucaoReal { get; set; }
        public StatusEmprestimo Status { get; set; }

        public Emprestimo()
        {
            DataEmprestimo = DateTime.Now;
            Status = StatusEmprestimo.Ativo;
        }

        public Emprestimo(int id, int livroId, int usuarioId, int diasPrazo = 14)
        {
            Id = id;
            LivroId = livroId;
            UsuarioId = usuarioId;
            DataEmprestimo = DateTime.Now;
            DataPrevistaDevolucao = DateTime.Now.AddDays(diasPrazo);
            Status = StatusEmprestimo.Ativo;
        }

        public bool EstaAtrasado()
        {
            if (Status == StatusEmprestimo.Devolvido)
                return false;
            return DateTime.Now > DataPrevistaDevolucao;
        }

        public int DiasAtraso()
        {
            if (!EstaAtrasado()) return 0;
            var dataRef = DataDevolucaoReal ?? DateTime.Now;
            return (int)(dataRef - DataPrevistaDevolucao).TotalDays;
        }

        public override string ToString()
        {
            return $"[{Id}] Livro {LivroId} -> Usuario {UsuarioId} | {Status} | Prazo: {DataPrevistaDevolucao:dd/MM/yyyy}";
        }
    }
}
