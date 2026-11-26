
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace API_Grafico
{
    public partial class Form1 : Form
    {
        private const int TopN = 10;

        private static readonly CultureInfo PtBr =
            new CultureInfo("pt-BR");

        private readonly System.Windows.Forms.Timer _timer =
            new System.Windows.Forms.Timer();

        private Chart chart1, chart2, chart3, chart4;

        private Label lblUltimaAtualizacao;
        private DateTimePicker dtpMes;
        private Button btnMesAtual;

        private DateTime _mesSelecionado =
            new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        public Form1()
        {
            InitializeComponent();
            MontarTela();

            _timer.Interval = 20 * 60 * 1000;
            _timer.Tick += (s, e) => AtualizarGraficos();

            FormClosing += (s, e) => _timer.Stop();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AtualizarGraficos();
            _timer.Start();
        }

        
        private void MontarTela()
        {
            Text = "Painel de Rankings";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 700);
            BackColor = Color.FromArgb(245, 247, 250);

            lblUltimaAtualizacao = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Black,
                BackColor = Color.White,
                Text = "Aguardando primeira atualização..."
            };

            // BARRA DO PERÍODO

            var painelMes = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White
            };

            var lblSelecionarMes = new Label
            {
                Text = "Selecionar período:",
                AutoSize = true,
                Location = new Point(15, 23),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45)
            };

            dtpMes = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MMMM/yyyy",
                ShowUpDown = false,
                Width = 170,
                Height = 30,
                Location = new Point(160, 17),
                Font = new Font("Segoe UI", 10),
                Value = _mesSelecionado,
                MaxDate = DateTime.Today,
                MinDate = new DateTime(2000, 1, 1)
            };

            dtpMes.ValueChanged += (s, e) =>
            {
                DateTime novoMes = new DateTime(
                    dtpMes.Value.Year,
                    dtpMes.Value.Month,
                    1);

                if (_mesSelecionado != novoMes)
                {
                    _mesSelecionado = novoMes;
                    AtualizarGraficos();
                }
            };

            btnMesAtual = new Button
            {
                Text = "Mês atual",
                Size = new Size(100, 30),
                Location = new Point(345, 16),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand,
                BackColor = Color.White
            };

            btnMesAtual.FlatAppearance.BorderColor = Color.LightGray;

            btnMesAtual.Click += (s, e) =>
            {
                _mesSelecionado = new DateTime(
                    DateTime.Today.Year,
                    DateTime.Today.Month,
                    1);

                dtpMes.Value = _mesSelecionado;
                AtualizarGraficos();
            };

            painelMes.Controls.Add(lblSelecionarMes);
            painelMes.Controls.Add(dtpMes);
            painelMes.Controls.Add(btnMesAtual);

            // TABELA DOS GRÁFICOS

            var tabela = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 2,
                Padding = new Padding(12),
                BackColor = Color.FromArgb(245, 247, 250),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };

            tabela.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            tabela.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            tabela.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            tabela.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            chart1 = CriarRanking(
                "chart1", "Produtos mais vendidos", "N0");

            chart2 = CriarRanking(
                "chart2", "Ranking de vendedores", "C0");

            chart3 = CriarRanking(
                "chart3", "Ranking de clientes", "C0");

            chart4 = CriarRanking(
                "chart4", "Ranking de categorias", "N0");

            tabela.Controls.Add(chart1, 0, 0);
            tabela.Controls.Add(chart2, 1, 0);
            tabela.Controls.Add(chart3, 0, 1);
            tabela.Controls.Add(chart4, 1, 1);

            Controls.Add(tabela);
            Controls.Add(painelMes);
            Controls.Add(lblUltimaAtualizacao);
        }

 
        // CRIAÇÃO DOS GRÁFICOS
 

        private Chart CriarRanking(
            string nome,
            string tituloBase,
            string formatoValor)
        {
            var chart = new Chart
            {
                Name = nome,
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(10),
                Tag = tituloBase,
                Padding = new Padding(5)
            };

            var area = new ChartArea("area");

            // EIXO X

            area.AxisX.IsReversed = false;
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;

            area.AxisX.LabelStyle.Font =
                new Font("Segoe UI", 9);

            area.AxisX.LabelStyle.Angle = -30;
            area.AxisX.LabelStyle.IsStaggered = false;
            area.AxisX.LineColor = Color.LightGray;

            // EIXO Y

            area.AxisY.MajorGrid.Enabled = true;

            area.AxisY.MajorGrid.LineColor =
                Color.FromArgb(230, 230, 230);

            area.AxisY.LabelStyle.Enabled = true;
            area.AxisY.LabelStyle.Format = formatoValor;

            area.AxisY.LabelStyle.Font =
                new Font("Segoe UI", 8);

            area.AxisY.LineColor = Color.Transparent;
            area.AxisY.IsStartedFromZero = true;

            // AJUSTE AUTOMÁTICO DA ESCALA

            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = double.NaN;
            area.AxisY.Interval = double.NaN;

            area.AxisY.IsMarginVisible = true;
            area.AxisY.MajorTickMark.Enabled = false;

            area.BackColor = Color.White;

            area.Position.Auto = true;
            area.InnerPlotPosition.Auto = true;

            chart.ChartAreas.Add(area);


            var titulo = new Title
            {
                Text = tituloBase,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 45, 45),
                Docking = Docking.Top,
                Alignment = ContentAlignment.MiddleCenter,
                IsDockedInsideChartArea = false
            };

            chart.Titles.Add(titulo);


            var serie = new Series("dados")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = formatoValor,

                Font = new Font(
                    "Segoe UI", 9, FontStyle.Bold),

                Color = Color.SteelBlue,
                BorderWidth = 0,
                IsXValueIndexed = true
            };

            serie["PointWidth"] = "0.65";
            serie["DrawingStyle"] = "Cylinder";

            serie.SmartLabelStyle.Enabled = true;

            serie.SmartLabelStyle.AllowOutsidePlotArea =
                LabelOutsidePlotAreaStyle.Yes;

            serie.SmartLabelStyle.MovingDirection =
                LabelAlignmentStyles.Top;

            chart.Series.Add(serie);

            return chart;
        }

        private (DateTime inicio, DateTime fim) PeriodoDoMes()
        {
            DateTime inicio = _mesSelecionado;
            DateTime fim = inicio.AddMonths(1);

            return (inicio, fim);
        }

        private void AtualizarGraficos()
        {
            var (inicio, fim) = PeriodoDoMes();

            string mesTexto =
                PtBr.TextInfo.ToTitleCase(
                    inicio.ToString("MMMM/yyyy", PtBr));

            // DADOS DE EXEMPLO (APAGAR QUANDO LINKAR NO FIREBIRD)
            PreencherRanking(
                chart1,
                Exemplo(
                    ("Produto A", 180),
                    ("Produto B", 150),
                    ("Produto C", 130),
                    ("Produto D", 90),
                    ("Produto E", 70),
                    ("Produto F", 55),
                    ("Produto G", 40)
                ),
                mesTexto
            );

            PreencherRanking(
                chart2,
                Exemplo(
                    ("Ana", 52000),
                    ("Bruno", 47000),
                    ("Carla", 39000),
                    ("Diego", 31000),
                    ("Elisa", 24000)
                ),
                mesTexto
            );

            PreencherRanking(
                chart3,
                Exemplo(
                    ("Cliente 1", 28000),
                    ("Cliente 2", 21000),
                    ("Cliente 3", 19500),
                    ("Cliente 4", 12000),
                    ("Cliente 5", 8000)
                ),
                mesTexto
            );

            PreencherRanking(
                chart4,
                Exemplo(
                    ("Categoria X", 320),
                    ("Categoria Y", 270),
                    ("Categoria Z", 140),
                    ("Categoria W", 60)
                ),
                mesTexto
            );

        
            lblUltimaAtualizacao.ForeColor = Color.Black;

            lblUltimaAtualizacao.Text =
                $"Período: {inicio:dd/MM/yyyy} a " +
                $"{fim.AddDays(-1):dd/MM/yyyy}   |   " +
                $"Última atualização: " +
                $"{DateTime.Now:dd/MM/yyyy HH:mm:ss}";
        }

 
        private void PreencherRanking(
            Chart chart,
            DataTable dt,
            string mesTexto)
        {
            chart.Titles[0].Text =
                $"{chart.Tag} - {mesTexto}";

            var serie = chart.Series["dados"];

            serie.Points.Clear();

            var ranking = dt.AsEnumerable()
                .Select(r => new
                {
                    Nome = r["X"].ToString(),

                    Valor = Convert.ToDouble(
                        r["Y"],
                        CultureInfo.InvariantCulture)
                })
                .OrderByDescending(r => r.Valor)
                .Take(TopN)
                .ToList();

            for (int i = 0; i < ranking.Count; i++)
            {
                int idx = serie.Points.AddXY(
                    $"{i + 1}º {ranking[i].Nome}",
                    ranking[i].Valor
                );

                serie.Points[idx].Color =
                    CorDoRanking(i);

                serie.Points[idx].Label =
                    ranking[i].Valor.ToString(
                        serie.LabelFormat,
                        PtBr);

                serie.Points[idx].LabelForeColor =
                    Color.FromArgb(45, 45, 45);
            }

            var eixoY = chart.ChartAreas["area"].AxisY;

            eixoY.Minimum = 0;
            eixoY.Maximum = double.NaN;
            eixoY.Interval = double.NaN;

            chart.Invalidate();
        }

        private Color CorDoRanking(int posicao)
        {
            switch (posicao)
            {
                case 0:
                    return Color.FromArgb(240, 180, 0);

                case 1:
                    return Color.FromArgb(150, 150, 160);

                case 2:
                    return Color.FromArgb(200, 125, 50);

                default:
                    return Color.SteelBlue;
            }
        }

      
        // DADOS DE EXEMPLO (APAGAR QUANDO LINKAR NO FIREBIRD)
        

        private DataTable Exemplo(
            params (string x, double y)[] itens)
        {
            var dt = new DataTable();

            dt.Columns.Add("X", typeof(string));
            dt.Columns.Add("Y", typeof(double));

            foreach (var i in itens)
            {
                dt.Rows.Add(i.x, i.y);
            }

            return dt;
        }
    }
}
