using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;
using System.Diagnostics.CodeAnalysis;

namespace MinhaBiblioteca.UI
{
    [ExcludeFromCodeCoverage]
    public partial class FormUsuarios : XtraForm
    {
        private GridControl gridUsuarios;
        private GridView viewUsuarios;
        private TextEdit txtBusca;
        private SimpleButton btnBuscar, btnAdicionar, btnEditar, btnRemover, btnLimpar;

        public FormUsuarios()
        {
            InitializeComponent();
            CarregarGrid();
        }

        private void CarregarGrid()
        {
            gridUsuarios.DataSource = FormPrincipal.GerUsuarios.ListarTodos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBusca.Text)) { CarregarGrid(); return; }
            try { gridUsuarios.DataSource = FormPrincipal.GerUsuarios.BuscarPorNome(txtBusca.Text); }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Erro", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error); }
        }

        private void btnLimpar_Click(object sender, EventArgs e) { txtBusca.Text = ""; CarregarGrid(); }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            using var form = new FormCadastroUsuario(null);
            if (form.ShowDialog() == DialogResult.OK) CarregarGrid();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var usuario = ObterUsuarioSelecionado();
            if (usuario == null) return;
            using var form = new FormCadastroUsuario(usuario);
            if (form.ShowDialog() == DialogResult.OK) CarregarGrid();
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            var usuario = ObterUsuarioSelecionado();
            if (usuario == null) return;
            if (XtraMessageBox.Show($"Remover '{usuario.Nome}'?", "Confirmar",
                System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                FormPrincipal.GerUsuarios.RemoverUsuario(usuario.Id);
                CarregarGrid();
            }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Erro", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error); }
        }

        private Usuario ObterUsuarioSelecionado()
        {
            var row = viewUsuarios.GetFocusedRow();
            if (row is Usuario u) return u;
            XtraMessageBox.Show("Selecione um usuário.", "Aviso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            return null;
        }

        private void InitializeComponent()
        {
            this.Text = "Gerenciar Usuários";
            this.Size = new System.Drawing.Size(860, 520);
            this.StartPosition = FormStartPosition.CenterParent;

            txtBusca = new TextEdit { Location = new System.Drawing.Point(15, 15), Size = new System.Drawing.Size(300, 28), Properties = { NullValuePrompt = "Buscar por nome..." } };
            btnBuscar = new SimpleButton { Text = "Buscar", Location = new System.Drawing.Point(325, 15), Size = new System.Drawing.Size(80, 28) };
            btnLimpar = new SimpleButton { Text = "Limpar", Location = new System.Drawing.Point(415, 15), Size = new System.Drawing.Size(80, 28) };
            btnAdicionar = new SimpleButton { Text = "+ Adicionar", Location = new System.Drawing.Point(600, 15), Size = new System.Drawing.Size(90, 28) };
            btnEditar = new SimpleButton { Text = "✏ Editar", Location = new System.Drawing.Point(700, 15), Size = new System.Drawing.Size(70, 28) };
            btnRemover = new SimpleButton { Text = "🗑 Remover", Location = new System.Drawing.Point(780, 15), Size = new System.Drawing.Size(60, 28) };

            gridUsuarios = new GridControl { Location = new System.Drawing.Point(15, 55), Size = new System.Drawing.Size(820, 400) };
            viewUsuarios = new GridView();
            gridUsuarios.MainView = viewUsuarios;
            viewUsuarios.OptionsView.ShowGroupPanel = false;
            viewUsuarios.OptionsBehavior.Editable = false;

            btnBuscar.Click += btnBuscar_Click;
            btnLimpar.Click += btnLimpar_Click;
            btnAdicionar.Click += btnAdicionar_Click;
            btnEditar.Click += btnEditar_Click;
            btnRemover.Click += btnRemover_Click;

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                txtBusca, btnBuscar, btnLimpar, btnAdicionar, btnEditar, btnRemover, gridUsuarios
            });
        }
    }
}
