namespace MinhaBiblioteca.Model
{
    public class Multa
    {
        public int Id { get; set; }
        public int EmprestimoId { get; set; }
        public int UsuarioId { get; set; }
        public decimal Valor { get; set; }
        public bool Paga { get; set; }
        public DateTime DataGeracao { get; set; }
        public DateTime? DataPagamento { get; set; }

        public Multa()
        {
            DataGeracao = DateTime.Now;
            Paga = false;
        }

        public Multa(int id, int emprestimoId, int usuarioId, decimal valor)
        {
            Id = id;
            EmprestimoId = emprestimoId;
            UsuarioId = usuarioId;
            Valor = valor;
            Paga = false;
            DataGeracao = DateTime.Now;
        }

        public override string ToString()
        {
            string status = Paga ? "Paga" : "Pendente";
            return $"[{Id}] Emprestimo {EmprestimoId} | R$ {Valor:F2} | {status}";
        }
    }
}
