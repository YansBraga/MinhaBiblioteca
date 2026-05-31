using MinhaBiblioteca.Model;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Diagnostics.CodeAnalysis;

namespace MinhaBiblioteca.UI
{
    [ExcludeFromCodeCoverage]
    public partial class FormEmprestimos : XtraForm
    {
        private GridControl gridEmprestimos;
        private GridView viewEmprestimos;
        private SimpleButton btnNovoEmprestimo, btnDevolver, btnAtualizar;

        public FormEmprestimos()
        {
            InitializeComponent();
            CarregarGrid();
        }

        private void CarregarGrid()
        {
            gridEmprestimos.DataSource = FormPrincipal.GerEmprestimos.ListarTodos();
        }

        private void btnNovoEmprestimo_Click(object sender, EventArgs e)
        {
            using var form = new FormNovoEmprestimo();
            if (form.ShowDialog() == DialogResult.OK)
                CarregarGrid();
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            var emprestimo = ObterEmprestimoSelecionado();
            if (emprestimo == null) return;

            if (emprestimo.Status == Enums.StatusEmprestimo.Devolvido)
            {
                XtraMessageBox.Show("Este empréstimo já foi devolvido.", "Aviso",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            string aviso = emprestimo.EstaAtrasado()
                ? $"⚠ Atenção: este livro está {emprestimo.DiasAtraso()} dia(s) atrasado. Uma multa será gerada."
                : "Confirmar devolução?";

            if (XtraMessageBox.Show(aviso, "Devolução",
                System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                FormPrincipal.GerEmprestimos.DevolverLivro(emprestimo.Id);
                CarregarGrid();
                XtraMessageBox.Show("Devolução registrada com sucesso.", "Sucesso",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Erro",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private Emprestimo ObterEmprestimoSelecionado()
        {
            var row = viewEmprestimos.GetFocusedRow();
            if (row is Emprestimo e) return e;
            XtraMessageBox.Show("Selecione um empréstimo.", "Aviso",
                System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            return null;
        }

        private void InitializeComponent()
        {
            this.Text = "Empréstimos";
            this.Size = new System.Drawing.Size(900, 520);
            this.StartPosition = FormStartPosition.CenterParent;

            btnNovoEmprestimo = new SimpleButton { Text = "+ Novo Empréstimo", Location = new System.Drawing.Point(15, 15), Size = new System.Drawing.Size(150, 28) };
            btnDevolver = new SimpleButton { Text = "↩ Devolver", Location = new System.Drawing.Point(175, 15), Size = new System.Drawing.Size(100, 28) };
            btnAtualizar = new SimpleButton { Text = "🔄 Atualizar", Location = new System.Drawing.Point(285, 15), Size = new System.Drawing.Size(100, 28) };

            gridEmprestimos = new GridControl { Location = new System.Drawing.Point(15, 55), Size = new System.Drawing.Size(860, 410) };
            viewEmprestimos = new GridView();
            gridEmprestimos.MainView = viewEmprestimos;
            viewEmprestimos.OptionsView.ShowGroupPanel = false;
            viewEmprestimos.OptionsBehavior.Editable = false;

            btnNovoEmprestimo.Click += btnNovoEmprestimo_Click;
            btnDevolver.Click += btnDevolver_Click;
            btnAtualizar.Click += (s, e) => CarregarGrid();

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                btnNovoEmprestimo, btnDevolver, btnAtualizar, gridEmprestimos
            });
        }
    }
}
