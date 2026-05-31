using MinhaBiblioteca.Model;
using DevExpress.XtraEditors;
using System.Diagnostics.CodeAnalysis;

namespace MinhaBiblioteca.UI
{
    [ExcludeFromCodeCoverage]
    public partial class FormCadastroLivro : XtraForm
    {
        private readonly Livro _livro;
        private TextEdit txtTitulo, txtAutor, txtISBN, txtGenero;
        private DevExpress.XtraEditors.SpinEdit txtAno;
        private SimpleButton btnSalvar, btnCancelar;

        public FormCadastroLivro(Livro livro)
        {
            _livro = livro;
            InitializeComponent();
            if (livro != null) PreencherCampos();
        }

        private void PreencherCampos()
        {
            txtTitulo.Text = _livro.Titulo;
            txtAutor.Text = _livro.Autor;
            txtISBN.Text = _livro.ISBN;
            txtGenero.Text = _livro.Genero;
            txtAno.Value = _livro.AnoPublicacao;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_livro == null)
                {
                    var novo = new Livro(0, txtTitulo.Text, txtAutor.Text, txtISBN.Text, (int)txtAno.Value, txtGenero.Text);
                    FormPrincipal.GerLivros.AdicionarLivro(novo);
                    XtraMessageBox.Show("Livro adicionado!", "Sucesso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                }
                else
                {
                    _livro.Titulo = txtTitulo.Text;
                    _livro.Autor = txtAutor.Text;
                    _livro.ISBN = txtISBN.Text;
                    _livro.Genero = txtGenero.Text;
                    _livro.AnoPublicacao = (int)txtAno.Value;
                    FormPrincipal.GerLivros.AtualizarLivro(_livro);
                    XtraMessageBox.Show("Livro atualizado!", "Sucesso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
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
            this.Text = _livro == null ? "Adicionar Livro" : "Editar Livro";
            this.Size = new System.Drawing.Size(400, 340);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            txtTitulo = CriarCampo("Título:", ref y);
            txtAutor = CriarCampo("Autor:", ref y);
            txtISBN = CriarCampo("ISBN:", ref y);
            txtGenero = CriarCampo("Gênero:", ref y);

            this.Controls.Add(new LabelControl { Text = "Ano:", Location = new System.Drawing.Point(20, y), AutoSizeMode = LabelAutoSizeMode.None, Size = new System.Drawing.Size(100, 22) });
            txtAno = new DevExpress.XtraEditors.SpinEdit
            {
                Location = new System.Drawing.Point(130, y),
                Size = new System.Drawing.Size(220, 28),
                Properties = { MinValue = 1000, MaxValue = DateTime.Now.Year, IsFloatValue = false }
            };
            txtAno.Value = DateTime.Now.Year;
            this.Controls.Add(txtAno);
            y += 40;

            btnSalvar = new SimpleButton { Text = "Salvar", Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(100, 32), DialogResult = DialogResult.None };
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
