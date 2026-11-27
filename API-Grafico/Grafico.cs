using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using API_Grafico.DTO;
using API_Grafico.Repositories;
using API_Grafico.UseCases;
using System.Collections.Generic;
using System.Linq;

namespace API_Grafico
{
    public partial class Grafico : Form
    {
        private const int TopN = 15; // posições do ranking
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer();
        private readonly ObterRankingFornecedoresUseCase _rankingUseCase;
        private bool _carregando;

        private Chart chartRanking;
        private Label lblStatus;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFim;
        private Button btnFiltrar;
        private Button btnMesAtual;

        public Grafico()
        {
            InitializeComponent();
            MontarTela();

            _rankingUseCase = new ObterRankingFornecedoresUseCase(
                new VendaRepository(Configuracao.ConnectionString));

            _timer.Interval = 10 * 60 * 1000; // 10 minutos
            _timer.Tick += async (s, e) => await AtualizarRankingAsync();

            FormClosing += (s, e) => _timer.Stop();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            _timer.Start();                 
            await AtualizarRankingAsync();  
        }

       
        // DESIGN DA TELA
       
        private void MontarTela()
        {
            Text = "Ranking de Fornecedores";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(800, 500);
            BackColor = Color.White;

            var hoje = DateTime.Today;
            var primeiroDiaMes = new DateTime(hoje.Year, hoje.Month, 1);
            var ultimoDiaMes = primeiroDiaMes.AddMonths(1).AddDays(-1);

            // Barra superior com filtro de data início e fim
            var pnlTopo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(12, 8, 12, 8),
                BackColor = Color.WhiteSmoke
            };

            var lblInicio = new Label
            {
                Text = "Data Início:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(12, 14)
            };

            dtpInicio = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short, // dd/MM/yyyy
                Font = new Font("Segoe UI", 10),
                Width = 115,
                Location = new Point(98, 10),
                Value = primeiroDiaMes
            };

            var lblFim = new Label
            {
                Text = "Data Fim:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(225, 14)
            };

            dtpFim = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short, // dd/MM/yyyy
                Font = new Font("Segoe UI", 10),
                Width = 115,
                Location = new Point(298, 10),
                Value = ultimoDiaMes
            };

            btnFiltrar = new Button
            {
                Text = "Filtrar",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Height = 28,
                Width = 85,
                Location = new Point(428, 10),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.Click += async (s, e) => await AtualizarRankingAsync();

            btnMesAtual = new Button
            {
                Text = "Mês Atual",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Height = 28,
                Width = 95,
                Location = new Point(522, 10),
                BackColor = Color.White,
                FlatStyle = FlatStyle.System
            };
            btnMesAtual.Click += async (s, e) =>
            {
                var agora = DateTime.Today;
                var inicioMes = new DateTime(agora.Year, agora.Month, 1);
                dtpInicio.Value = inicioMes;
                dtpFim.Value = inicioMes.AddMonths(1).AddDays(-1);
                await AtualizarRankingAsync();
            };

            pnlTopo.Controls.Add(lblInicio);
            pnlTopo.Controls.Add(dtpInicio);
            pnlTopo.Controls.Add(lblFim);
            pnlTopo.Controls.Add(dtpFim);
            pnlTopo.Controls.Add(btnFiltrar);
            pnlTopo.Controls.Add(btnMesAtual);

            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0),
                Font = new Font("Segoe UI", 9),
                Text = "Carregando..."
            };

            chartRanking = CriarRanking("chartRanking",
                "Faturamento líquido por fornecedor", "C0");

            // Fill primeiro, Top e Bottom depois
            Controls.Add(chartRanking);
            Controls.Add(pnlTopo);
            Controls.Add(lblStatus);
        }

        private Chart CriarRanking(string nome, string tituloBase, string formatoValor)
        {
            var chart = new Chart
            {
                Name = nome,
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(6),
                Tag = tituloBase
            };

            var area = new ChartArea("area");
            area.AxisX.IsReversed = true;              // 1º lugar no topo
            area.AxisX.Interval = 1;                   // mostra todos os nomes
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            area.AxisY.MajorGrid.Enabled = false;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisY.LabelStyle.Enabled = false;     // esconde os números do eixo Y
            area.AxisY.LineWidth = 0;                  // remove a linha preta de cima
            chart.ChartAreas.Add(area);

            chart.Titles.Add(new Title(tituloBase, Docking.Top,
                new Font("Segoe UI", 14, FontStyle.Bold), Color.Black));

            var serie = new Series("dados")
            {
                ChartType = SeriesChartType.Bar,       // Bar = barras horizontais
                IsValueShownAsLabel = true,
                LabelFormat = formatoValor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Color = Color.SteelBlue
            };
            serie["PointWidth"] = "0.65";              // espaço entre cada barra horizontal
            serie["BarLabelStyle"] = "Outside";        // valor escrito na ponta direita da barra

            chart.Series.Add(serie);

            return chart;
        }

        // ---------------------------------------------------------------
        // PERÍODO: BASEADO NAS DATAS SELECIONADAS
        // ---------------------------------------------------------------
        // fimExclusivo = dia seguinte ao dtpFim para incluir o dia final inteiro na consulta
        private (DateTime inicio, DateTime fimExclusivo) PeriodoSelecionado()
        {
            var inicio = dtpInicio.Value.Date;
            var fim = dtpFim.Value.Date;

            if (inicio > fim)
            {
                // Se a data inicial for maior que a final, ajusta automaticamente
                fim = inicio;
                dtpFim.Value = fim;
            }

            return (inicio, fim.AddDays(1));
        }

        // ---------------------------------------------------------------
        // ATUALIZAÇÃO DOS DADOS
        // ---------------------------------------------------------------
        private async Task AtualizarRankingAsync()
        {
            if (_carregando) return;
            _carregando = true;
            AlternarControlesFiltro(false);

            try
            {
                var (inicio, fimExclusivo) = PeriodoSelecionado();
                var fimInclusivo = fimExclusivo.AddDays(-1);
                string periodoTexto = $"{inicio:dd/MM/yyyy} a {fimInclusivo:dd/MM/yyyy}";

                lblStatus.ForeColor = Color.Black;
                lblStatus.Text = $"Atualizando dados de {periodoTexto}...";

                var dados = await Task.Run(() => _rankingUseCase.ExecutarAsync(inicio, fimExclusivo));

                PreencherRanking(chartRanking, dados, d => d.Total, periodoTexto);

                string aviso = dados.Count == 0 ? "   |   Nenhum dado encontrado no período" : "";

                lblStatus.Text =
                    $"Período: {periodoTexto}   |   " +
                    $"Última atualização: {DateTime.Now:dd/MM/yyyy HH:mm:ss}{aviso}";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Firebrick;
                lblStatus.Text =
                    $"Falha ao atualizar às {DateTime.Now:HH:mm:ss}: {ex.GetBaseException().Message}";
            }
            finally
            {
                _carregando = false;
                AlternarControlesFiltro(true);
            }
        }
        private void AlternarControlesFiltro(bool habilitado)
        {
            dtpInicio.Enabled = habilitado;
            dtpFim.Enabled = habilitado;
            btnFiltrar.Enabled = habilitado;
            btnMesAtual.Enabled = habilitado;
        }
        // Ordena pela métrica escolhida (maior primeiro) e mostra só os TopN
        private void PreencherRanking(Chart chart, IEnumerable<FornecedorVendaDto> dados,
                                 Func<FornecedorVendaDto, double> metrica, string periodoTexto)
        {
            chart.Titles[0].Text = $"{chart.Tag} ({periodoTexto})";
            var serie = chart.Series["dados"];
            serie.Points.Clear();
            var ranking = dados.OrderByDescending(metrica).Take(TopN).ToList();
            for (int i = 0; i < ranking.Count; i++)
            {
                int idx = serie.Points.AddXY(i + 1, metrica(ranking[i]));
                serie.Points[idx].AxisLabel = $"{i + 1}º {Truncar(ranking[i].Nome, 30)}";
                serie.Points[idx].Color = CorDoRanking(i);
            }
            var area = chart.ChartAreas["area"];
            area.RecalculateAxesScale();
            double maxValor = ranking.Any() ? ranking.Max(metrica) : 0;
            area.AxisY.Maximum = maxValor > 0 ? maxValor * 1.15 : 100;
        }
        private static string Truncar(string texto, int max)
        {
            texto = (texto ?? string.Empty).Trim();
            return texto.Length <= max ? texto : texto.Substring(0, max - 1) + "…";
        }
        private Color CorDoRanking(int posicao)
        {
            switch (posicao)
            {
                case 0: return Color.FromArgb(240, 180, 0);    // ouro
                case 1: return Color.FromArgb(150, 150, 160);  // prata
                case 2: return Color.FromArgb(200, 125, 50);   // bronze
                default: return Color.SteelBlue;
            }
        }
    }
}

