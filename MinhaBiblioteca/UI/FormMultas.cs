using MinhaBiblioteca.Model;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Diagnostics.CodeAnalysis;

namespace MinhaBiblioteca.UI
{
    [ExcludeFromCodeCoverage]
    public partial class FormMultas : XtraForm
    {
        private GridControl gridMultas;
        private GridView viewMultas;
        private SimpleButton btnPagar, btnMostrarTodas, btnAtualizar;
        private bool _mostrarTodas = false;

        public FormMultas()
        {
            InitializeComponent();
            CarregarGrid();
        }

        private void CarregarGrid()
        {
            gridMultas.DataSource = _mostrarTodas
                ? FormPrincipal.GerMultas.ListarTodas()
                : FormPrincipal.GerMultas.ListarPendentes();
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            var multa = ObterMultaSelecionada();
            if (multa == null) return;

            if (multa.Paga)
            { XtraMessageBox.Show("Esta multa já foi paga.", "Aviso", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning); return; }

            if (XtraMessageBox.Show($"Registrar pagamento de R$ {multa.Valor:F2}?", "Confirmar",
                System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                FormPrincipal.GerMultas.PagarMulta(multa.Id);
                CarregarGrid();
                XtraMessageBox.Show("Multa paga com sucesso.", "Sucesso",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Erro",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void btnMostrarTodas_Click(object sender, EventArgs e)
        {
            _mostrarTodas = !_mostrarTodas;
            btnMostrarTodas.Text = _mostrarTodas ? "Só pendentes" : "Ver todas";
            CarregarGrid();
        }

        private Multa ObterMultaSelecionada()
        {
            var row = viewMultas.GetFocusedRow();
            if (row is Multa m) return m;
            XtraMessageBox.Show("Selecione uma multa.", "Aviso",
                System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            return null;
        }

        private void InitializeComponent()
        {
            this.Text = "Multas";
            this.Size = new System.Drawing.Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            btnPagar = new SimpleButton { Text = "✔ Registrar Pagamento", Location = new System.Drawing.Point(15, 15), Size = new System.Drawing.Size(160, 28) };
            btnMostrarTodas = new SimpleButton { Text = "Ver todas", Location = new System.Drawing.Point(185, 15), Size = new System.Drawing.Size(100, 28) };
            btnAtualizar = new SimpleButton { Text = "🔄 Atualizar", Location = new System.Drawing.Point(295, 15), Size = new System.Drawing.Size(100, 28) };

            gridMultas = new GridControl { Location = new System.Drawing.Point(15, 55), Size = new System.Drawing.Size(760, 390) };
            viewMultas = new GridView();
            gridMultas.MainView = viewMultas;
            viewMultas.OptionsView.ShowGroupPanel = false;
            viewMultas.OptionsBehavior.Editable = false;

            btnPagar.Click += btnPagar_Click;
            btnMostrarTodas.Click += btnMostrarTodas_Click;
            btnAtualizar.Click += (s, e) => CarregarGrid();

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                btnPagar, btnMostrarTodas, btnAtualizar, gridMultas
            });
        }
    }
}
