using MinhaBiblioteca.Repository;
using MinhaBiblioteca.Services;
using DevExpress.XtraEditors;
using System.Diagnostics.CodeAnalysis;

namespace MinhaBiblioteca.UI
{
    [ExcludeFromCodeCoverage]
    public partial class FormPrincipal : XtraForm
    {
        // Repositórios (dados em memória - instância única compartilhada)
        public static LivroRepository LivroRepo = new LivroRepository();
        public static UsuarioRepository UsuarioRepo = new UsuarioRepository();
        public static EmprestimoRepository EmprestimoRepo = new EmprestimoRepository();
        public static MultaRepository MultaRepo = new MultaRepository();

        // Serviços
        public static CalculadoraMulta Calculadora = new CalculadoraMulta();
        public static GerenciadorUsuarios GerUsuarios = new GerenciadorUsuarios(UsuarioRepo);
        public static GerenciadorMultas GerMultas = new GerenciadorMultas(MultaRepo, UsuarioRepo, Calculadora);
        public static GerenciadorLivros GerLivros = new GerenciadorLivros(LivroRepo);
        public static GerenciadorEmprestimos GerEmprestimos = new GerenciadorEmprestimos(
            EmprestimoRepo, LivroRepo, UsuarioRepo, GerUsuarios, GerMultas);
        public static RelatorioService Relatorio = new RelatorioService(
            EmprestimoRepo, LivroRepo, UsuarioRepo, MultaRepo);

        public FormPrincipal()
        {
            InitializeComponent();
            AtualizarDashboard();
        }

        private void AtualizarDashboard()
        {
            var resumo = Relatorio.ResumoGeral();
            lblTotalLivros.Text = resumo.TotalLivros.ToString();
            lblLivrosDisponiveis.Text = resumo.LivrosDisponiveis.ToString();
            lblTotalUsuarios.Text = resumo.TotalUsuarios.ToString();
            lblEmprestimosAtivos.Text = resumo.EmprestimosAtivos.ToString();
            lblAtrasados.Text = resumo.EmprestimosAtrasados.ToString();
            lblMultasPendentes.Text = $"R$ {resumo.TotalMultasPendentes:F2}";
        }

        private void btnLivros_Click(object sender, EventArgs e)
        {
            using var form = new FormLivros();
            form.ShowDialog();
            AtualizarDashboard();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            using var form = new FormUsuarios();
            form.ShowDialog();
            AtualizarDashboard();
        }

        private void btnEmprestimos_Click(object sender, EventArgs e)
        {
            using var form = new FormEmprestimos();
            form.ShowDialog();
            AtualizarDashboard();
        }

        private void btnMultas_Click(object sender, EventArgs e)
        {
            using var form = new FormMultas();
            form.ShowDialog();
            AtualizarDashboard();
        }

        // ========== DESIGNER ==========
        private void InitializeComponent()
        {
            this.Text = "Sistema de Biblioteca";
            this.Size = new System.Drawing.Size(800, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblTitulo = new DevExpress.XtraEditors.LabelControl
            {
                Text = "Sistema de Biblioteca",
                Font = new System.Drawing.Font("Segoe UI", 18f, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(30, 20),
                AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None,
                Size = new System.Drawing.Size(400, 40)
            };

            // Cards do dashboard
            lblTotalLivros = CriarCard("Total de Livros", 30, 80);
            lblLivrosDisponiveis = CriarCard("Livros Disponíveis", 200, 80);
            lblTotalUsuarios = CriarCard("Usuários", 370, 80);
            lblEmprestimosAtivos = CriarCard("Empréstimos Ativos", 30, 200);
            lblAtrasados = CriarCard("Atrasados", 200, 200);
            lblMultasPendentes = CriarCard("Multas Pendentes (R$)", 370, 200);

            // Botões de navegação
            btnLivros = CriarBotao("📚  Livros", 30, 340);
            btnUsuarios = CriarBotao("👤  Usuários", 220, 340);
            btnEmprestimos = CriarBotao("🔄  Empréstimos", 410, 340);
            btnMultas = CriarBotao("💰  Multas", 620, 340);

            btnLivros.Click += btnLivros_Click;
            btnUsuarios.Click += btnUsuarios_Click;
            btnEmprestimos.Click += btnEmprestimos_Click;
            btnMultas.Click += btnMultas_Click;

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblTitulo, btnLivros, btnUsuarios, btnEmprestimos, btnMultas
            });
        }

        private DevExpress.XtraEditors.LabelControl CriarCard(string titulo, int x, int y)
        {
            var panel = new System.Windows.Forms.Panel
            {
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(155, 90),
                BackColor = System.Drawing.Color.FromArgb(240, 244, 250),
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            };
            var lblTitulo = new DevExpress.XtraEditors.LabelControl
            {
                Text = titulo,
                Location = new System.Drawing.Point(8, 8),
                AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None,
                Size = new System.Drawing.Size(139, 20),
                Font = new System.Drawing.Font("Segoe UI", 8f)
            };
            var lblValor = new DevExpress.XtraEditors.LabelControl
            {
                Text = "0",
                Location = new System.Drawing.Point(8, 35),
                AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None,
                Size = new System.Drawing.Size(139, 35),
                Font = new System.Drawing.Font("Segoe UI", 20f, System.Drawing.FontStyle.Bold)
            };
            panel.Controls.AddRange(new System.Windows.Forms.Control[] { lblTitulo, lblValor });
            this.Controls.Add(panel);
            return lblValor;
        }

        private DevExpress.XtraEditors.SimpleButton CriarBotao(string texto, int x, int y)
        {
            return new DevExpress.XtraEditors.SimpleButton
            {
                Text = texto,
                Location = new System.Drawing.Point(x, y),
                Size = new System.Drawing.Size(165, 55),
                Font = new System.Drawing.Font("Segoe UI", 10f)
            };
        }

        private DevExpress.XtraEditors.LabelControl lblTotalLivros;
        private DevExpress.XtraEditors.LabelControl lblLivrosDisponiveis;
        private DevExpress.XtraEditors.LabelControl lblTotalUsuarios;
        private DevExpress.XtraEditors.LabelControl lblEmprestimosAtivos;
        private DevExpress.XtraEditors.LabelControl lblAtrasados;
        private DevExpress.XtraEditors.LabelControl lblMultasPendentes;
        private DevExpress.XtraEditors.SimpleButton btnLivros;
        private DevExpress.XtraEditors.SimpleButton btnUsuarios;
        private DevExpress.XtraEditors.SimpleButton btnEmprestimos;
        private DevExpress.XtraEditors.SimpleButton btnMultas;
    }
}
