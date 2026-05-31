using MinhaBiblioteca.Enums;
using MinhaBiblioteca.Model;
using DevExpress.XtraEditors;
using System.Diagnostics.CodeAnalysis;

namespace MinhaBiblioteca.UI
{
    [ExcludeFromCodeCoverage]
    public partial class FormCadastroUsuario : XtraForm
    {
        private readonly Usuario _usuario;
        private TextEdit txtNome, txtEmail, txtTelefone, txtCPF;
        private DevExpress.XtraEditors.ComboBoxEdit cmbTipo;
        private SimpleButton btnSalvar, btnCancelar;

        public FormCadastroUsuario(Usuario usuario)
        {
            _usuario = usuario;
            InitializeComponent();
            if (usuario != null) PreencherCampos();
        }

        private void PreencherCampos()
        {
            txtNome.Text = _usuario.Nome;
            txtEmail.Text = _usuario.Email;
            txtTelefone.Text = _usuario.Telefone;
            txtCPF.Text = _usuario.CPF;
            cmbTipo.SelectedItem = _usuario.Tipo.ToString();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                var tipo = Enum.Parse<TipoUsuario>(cmbTipo.Text);
                if (_usuario == null)
                {
                    var novo = new Usuario(0, txtNome.Text, txtEmail.Text, txtCPF.Text, tipo)
                    { Telefone = txtTelefone.Text };
                    FormPrincipal.GerUsuarios.CadastrarUsuario(novo);
                    XtraMessageBox.Show("Usuário cadastrado!", "Sucesso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                }
                else
                {
                    _usuario.Nome = txtNome.Text;
                    _usuario.Email = txtEmail.Text;
                    _usuario.Telefone = txtTelefone.Text;
                    _usuario.CPF = txtCPF.Text;
                    _usuario.Tipo = tipo;
                    FormPrincipal.GerUsuarios.AtualizarUsuario(_usuario);
                    XtraMessageBox.Show("Usuário atualizado!", "Sucesso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                }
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
            this.Text = _usuario == null ? "Cadastrar Usuário" : "Editar Usuário";
            this.Size = new System.Drawing.Size(400, 360);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            txtNome = CriarCampo("Nome:", ref y);
            txtEmail = CriarCampo("E-mail:", ref y);
            txtTelefone = CriarCampo("Telefone:", ref y);
            txtCPF = CriarCampo("CPF:", ref y);

            this.Controls.Add(new LabelControl { Text = "Tipo:", Location = new System.Drawing.Point(20, y + 4), AutoSizeMode = LabelAutoSizeMode.None, Size = new System.Drawing.Size(100, 22) });
            cmbTipo = new ComboBoxEdit { Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(220, 28) };
            cmbTipo.Properties.Items.AddRange(new[] { "Aluno", "Professor", "Visitante" });
            cmbTipo.SelectedIndex = 0;
            this.Controls.Add(cmbTipo);
            y += 45;

            btnSalvar = new SimpleButton { Text = "Salvar", Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(100, 32) };
            btnCancelar = new SimpleButton { Text = "Cancelar", Location = new System.Drawing.Point(250, y), Size = new System.Drawing.Size(100, 32), DialogResult = DialogResult.Cancel };
            btnSalvar.Click += btnSalvar_Click;

            this.Controls.AddRange(new System.Windows.Forms.Control[] { btnSalvar, btnCancelar });
        }

        private TextEdit CriarCampo(string label, ref int y)
        {
            this.Controls.Add(new LabelControl { Text = label, Location = new System.Drawing.Point(20, y + 4), AutoSizeMode = LabelAutoSizeMode.None, Size = new System.Drawing.Size(100, 22) });
            var txt = new TextEdit { Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(220, 28) };
            this.Controls.Add(txt);
            y += 40;
            return txt;
        }
    }
}
