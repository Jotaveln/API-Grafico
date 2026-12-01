using System;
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

namespace API_Grafico
{
    public partial class Grafico : Form
    {
        private const int TopN = 15; // posições do ranking
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer();
        private readonly ObterRankingFornecedoresUseCase _rankingUseCase;
        private bool _carregando;

        // Único controle criado em código (os demais já existem no designer)
        private Label lblStatus;

        public Grafico()
        {
            InitializeComponent();
            MontarTela();

            _rankingUseCase = new ObterRankingFornecedoresUseCase(
                new VendaRepository(Configuracao.ConnectionString));

            _timer.Interval = 10 * 60 * 1000; // 10 minutos -- trocar tempo aqui
            _timer.Tick += async (s, e) => await AtualizarRankingAsync();

            FormClosing += (s, e) => _timer.Stop();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            _timer.Start();
            await AtualizarRankingAsync();
        }


        private async void Buscar_Click(object sender, EventArgs e)
        {
            await AtualizarRankingAsync();
        }

        private async void MesAtual_Click(object sender, EventArgs e)
        {
            var agora = DateTime.Today;
            var inicioMes = new DateTime(agora.Year, agora.Month, 1);
            dateInicio.Value = inicioMes;
            dateFim.Value = inicioMes.AddMonths(1).AddDays(-1);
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

            var lblFim = new Label
            {
                Text = "Data Fim:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(225, 14)
            };

            dateInicio.Format = DateTimePickerFormat.Short; 
            dateInicio.Font = new Font("Segoe UI", 10);
            dateInicio.Width = 115;
            dateInicio.Location = new Point(98, 10);
            dateInicio.Value = primeiroDiaMes;

            dateFim.Format = DateTimePickerFormat.Short; 
            dateFim.Font = new Font("Segoe UI", 10);
            dateFim.Width = 115;
            dateFim.Location = new Point(298, 10);
            dateFim.Value = ultimoDiaMes;

            Buscar.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            Buscar.Height = 28;
            Buscar.Width = 85;
            Buscar.Location = new Point(428, 10);
            Buscar.BackColor = Color.SteelBlue;
            Buscar.ForeColor = Color.White;
            Buscar.FlatStyle = FlatStyle.Flat;
            Buscar.FlatAppearance.BorderSize = 0;

            MesAtual.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            MesAtual.Height = 28;
            MesAtual.Width = 95;
            MesAtual.Location = new Point(522, 10);
            MesAtual.BackColor = Color.White;
            MesAtual.FlatStyle = FlatStyle.System;

            pnlTopo.Controls.Add(lblInicio);
            pnlTopo.Controls.Add(dateInicio);
            pnlTopo.Controls.Add(lblFim);
            pnlTopo.Controls.Add(dateFim);
            pnlTopo.Controls.Add(Buscar);
            pnlTopo.Controls.Add(MesAtual);

            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0),
                Font = new Font("Segoe UI", 9),
                Text = "Carregando..."
            };

            ConfigurarRanking(RankingFornecedores,
                "Faturamento líquido por fornecedor", "C0");

            Controls.Add(pnlTopo);
            Controls.Add(lblStatus);
            RankingFornecedores.Dock = DockStyle.Fill;
            RankingFornecedores.BringToFront();
        }

        private void ConfigurarRanking(Chart chart, string tituloBase, string formatoValor)
        {
            chart.BackColor = Color.White;
            chart.Margin = new Padding(6);
            chart.Tag = tituloBase;

            chart.ChartAreas.Clear();
            chart.Series.Clear();
            chart.Legends.Clear();
            chart.Titles.Clear();

            var area = new ChartArea("area");
            area.AxisX.IsReversed = true;              
            area.AxisX.Interval = 1;                   
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            area.AxisY.MajorGrid.Enabled = false;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisY.LabelStyle.Enabled = false;     
            area.AxisY.LineWidth = 0;                  
            chart.ChartAreas.Add(area);

            chart.Titles.Add(new Title(tituloBase, Docking.Top,
                new Font("Segoe UI", 14, FontStyle.Bold), Color.Black));

            var serie = new Series("dados")
            {
                ChartType = SeriesChartType.Column,    
                IsValueShownAsLabel = true,
                LabelFormat = formatoValor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Color = Color.SteelBlue
            };
            serie["PointWidth"] = "0.65";              
            serie["BarLabelStyle"] = "Outside";        

            chart.Series.Add(serie);
        }

        private (DateTime inicio, DateTime fimExclusivo) PeriodoSelecionado()
        {
            var inicio = dateInicio.Value.Date;
            var fim = dateFim.Value.Date;

            if (inicio > fim)
            {
                
                fim = inicio;
                dateFim.Value = fim;
            }

            return (inicio, fim.AddDays(1));
        }

        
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

                PreencherRanking(RankingFornecedores, dados, d => d.Total, periodoTexto);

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
            dateInicio.Enabled = habilitado;
            dateFim.Enabled = habilitado;
            Buscar.Enabled = habilitado;
            MesAtual.Enabled = habilitado;
        }

        
        private void PreencherRanking(Chart chart, IEnumerable<FornecedorVendaDto> dados,
                                      Func<FornecedorVendaDto, double> metrica, string periodoTexto)
        {
            chart.Titles[0].Text = $"{chart.Tag} ({periodoTexto})";
            var serie = chart.Series["dados"];
            serie.LabelFormat = "C2"; 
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
                case 0: return Color.FromArgb(240, 180, 0);    
                case 1: return Color.FromArgb(150, 150, 160);  
                case 2: return Color.FromArgb(200, 125, 50);   
                default: return Color.SteelBlue;
            }
        }
    }
}

