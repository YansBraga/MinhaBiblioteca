using MinhaBiblioteca.Model;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Diagnostics.CodeAnalysis;

namespace MinhaBiblioteca.UI
{
    [ExcludeFromCodeCoverage]
    public partial class FormLivros : XtraForm
    {
        private GridControl gridLivros;
        private GridView viewLivros;
        private TextEdit txtBusca;
        private SimpleButton btnBuscar, btnAdicionar, btnEditar, btnRemover, btnLimpar;

        public FormLivros()
        {
            InitializeComponent();
            CarregarGrid();
        }

        private void CarregarGrid()
        {
            gridLivros.DataSource = FormPrincipal.GerLivros.ListarTodos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBusca.Text))
            {
                CarregarGrid();
                return;
            }
            gridLivros.DataSource = FormPrincipal.GerLivros.BuscarPorTitulo(txtBusca.Text);
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtBusca.Text = "";
            CarregarGrid();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            using var form = new FormCadastroLivro(null);
            if (form.ShowDialog() == DialogResult.OK)
                CarregarGrid();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var livro = ObterLivroSelecionado();
            if (livro == null) return;
            using var form = new FormCadastroLivro(livro);
            if (form.ShowDialog() == DialogResult.OK)
                CarregarGrid();
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            var livro = ObterLivroSelecionado();
            if (livro == null) return;

            if (XtraMessageBox.Show($"Remover '{livro.Titulo}'?", "Confirmar",
                System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                FormPrincipal.GerLivros.RemoverLivro(livro.Id);
                CarregarGrid();
                XtraMessageBox.Show("Livro removido com sucesso.", "Sucesso",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Erro",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private Livro ObterLivroSelecionado()
        {
            var row = viewLivros.GetFocusedRow();
            if (row is Livro livro) return livro;
            XtraMessageBox.Show("Selecione um livro.", "Aviso",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Warning);
            return null;
        }

        private void InitializeComponent()
        {
            this.Text = "Gerenciar Livros";
            this.Size = new System.Drawing.Size(860, 520);
            this.StartPosition = FormStartPosition.CenterParent;

            txtBusca = new TextEdit { Location = new System.Drawing.Point(15, 15), Size = new System.Drawing.Size(300, 28), Properties = { NullValuePrompt = "Buscar por título..." } };
            btnBuscar = new SimpleButton { Text = "Buscar", Location = new System.Drawing.Point(325, 15), Size = new System.Drawing.Size(80, 28) };
            btnLimpar = new SimpleButton { Text = "Limpar", Location = new System.Drawing.Point(415, 15), Size = new System.Drawing.Size(80, 28) };
            btnAdicionar = new SimpleButton { Text = "+ Adicionar", Location = new System.Drawing.Point(600, 15), Size = new System.Drawing.Size(90, 28) };
            btnEditar = new SimpleButton { Text = "✏ Editar", Location = new System.Drawing.Point(700, 15), Size = new System.Drawing.Size(70, 28) };
            btnRemover = new SimpleButton { Text = "🗑 Remover", Location = new System.Drawing.Point(780, 15), Size = new System.Drawing.Size(60, 28) };

            gridLivros = new GridControl { Location = new System.Drawing.Point(15, 55), Size = new System.Drawing.Size(820, 400) };
            viewLivros = new GridView();
            gridLivros.MainView = viewLivros;
            viewLivros.OptionsView.ShowGroupPanel = false;
            viewLivros.OptionsBehavior.Editable = false;

            btnBuscar.Click += btnBuscar_Click;
            btnLimpar.Click += btnLimpar_Click;
            btnAdicionar.Click += btnAdicionar_Click;
            btnEditar.Click += btnEditar_Click;
            btnRemover.Click += btnRemover_Click;

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                txtBusca, btnBuscar, btnLimpar, btnAdicionar, btnEditar, btnRemover, gridLivros
            });
        }
    }
}
