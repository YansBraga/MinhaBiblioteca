using MinhaBiblioteca.Model;
using DevExpress.XtraEditors;
using System.Diagnostics.CodeAnalysis;

namespace MinhaBiblioteca.UI
{
    [ExcludeFromCodeCoverage]
    public partial class FormNovoEmprestimo : XtraForm
    {
        private DevExpress.XtraEditors.ComboBoxEdit cmbUsuario, cmbLivro;
        private DevExpress.XtraEditors.SpinEdit txtDias;
        private SimpleButton btnConfirmar, btnCancelar;

        public FormNovoEmprestimo()
        {
            InitializeComponent();
            CarregarCombos();
        }

        private void CarregarCombos()
        {
            var usuarios = FormPrincipal.GerUsuarios.ListarTodos();
            cmbUsuario.Properties.Items.Clear();
            foreach (var u in usuarios)
                cmbUsuario.Properties.Items.Add(u);

            var livros = FormPrincipal.GerLivros.ListarDisponiveis();
            cmbLivro.Properties.Items.Clear();
            foreach (var l in livros)
                cmbLivro.Properties.Items.Add(l);
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedItem is not Usuario usuario)
            { XtraMessageBox.Show("Selecione um usuário.", "Aviso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning); return; }

            if (cmbLivro.SelectedItem is not Livro livro)
            { XtraMessageBox.Show("Selecione um livro.", "Aviso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning); return; }

            try
            {
                var emprestimo = FormPrincipal.GerEmprestimos.RealizarEmprestimo(usuario.Id, livro.Id, (int)txtDias.Value);
                XtraMessageBox.Show($"Empréstimo #{emprestimo.Id} realizado!\nPrazo: {emprestimo.DataPrevistaDevolucao:dd/MM/yyyy}", "Sucesso",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Erro", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Novo Empréstimo";
            this.Size = new System.Drawing.Size(400, 280);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            this.Controls.Add(new LabelControl { Text = "Usuário:", Location = new System.Drawing.Point(20, y + 4), AutoSizeMode = LabelAutoSizeMode.None, Size = new System.Drawing.Size(100, 22) });
            cmbUsuario = new ComboBoxEdit { Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(220, 28) };
            this.Controls.Add(cmbUsuario);
            y += 45;

            this.Controls.Add(new LabelControl { Text = "Livro:", Location = new System.Drawing.Point(20, y + 4), AutoSizeMode = LabelAutoSizeMode.None, Size = new System.Drawing.Size(100, 22) });
            cmbLivro = new ComboBoxEdit { Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(220, 28) };
            this.Controls.Add(cmbLivro);
            y += 45;

            this.Controls.Add(new LabelControl { Text = "Prazo (dias):", Location = new System.Drawing.Point(20, y + 4), AutoSizeMode = LabelAutoSizeMode.None, Size = new System.Drawing.Size(100, 22) });
            txtDias = new SpinEdit { Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(100, 28), Properties = { MinValue = 1, MaxValue = 60, IsFloatValue = false } };
            txtDias.Value = 14;
            this.Controls.Add(txtDias);
            y += 55;

            btnConfirmar = new SimpleButton { Text = "Confirmar", Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(100, 32) };
            btnCancelar = new SimpleButton { Text = "Cancelar", Location = new System.Drawing.Point(250, y), Size = new System.Drawing.Size(100, 32), DialogResult = DialogResult.Cancel };
            btnConfirmar.Click += btnConfirmar_Click;
            this.Controls.AddRange(new System.Windows.Forms.Control[] { btnConfirmar, btnCancelar });
        }
    }
}
