using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using API_Grafico.DTO;
using API_Grafico.Repository;
using API_Grafico.Repository;
using API_Grafico.UseCases;

namespace API_Grafico
{
    public partial class Grafico : Form
    {
        private const int TopN = 15;
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

        // true  = barras horizontais (nomes legíveis, mais espaço)
        // false = colunas verticais (em janelas estreitas mostra menos posições)
        private readonly bool _barrasHorizontais = true;

        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer();
        private readonly ObterRankingFornecedoresUseCase _rankingFornecedoresUseCase;
        private readonly ObterRankingProdutosUseCase _rankingProdutosUseCase;
        private bool _carregando;

        private Label lblStatus;

        // Estado de cada gráfico (para redesenhar quando a janela mudar de tamanho)
        private sealed record ItemRanking(string Nome, double Valor, string Tooltip);

        private sealed class EstadoRanking
        {
            public string Titulo = string.Empty;
            public string Formato = "C2";
            public string Periodo = string.Empty;
            public List<ItemRanking> Itens = new List<ItemRanking>();
        }

        private readonly Dictionary<Chart, EstadoRanking> _estados = new Dictionary<Chart, EstadoRanking>();
        private readonly Dictionary<string, Font> _fontes = new Dictionary<string, Font>();

        public Grafico()
        {
            InitializeComponent();
            MontarTela();

            var repositorio = new VendaRepository(Configuracao.ConnectionString);
            _rankingFornecedoresUseCase = new ObterRankingFornecedoresUseCase(repositorio);
            _rankingProdutosUseCase = new ObterRankingProdutosUseCase(repositorio);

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

        // ---------------------------------------------------------------
        // DESIGN DA TELA
        // ---------------------------------------------------------------
        private void MontarTela()
        {
            Text = "Rankings de Fornecedores e Produtos";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(800, 500);
            BackColor = Color.White;
            AutoScroll = false;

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

            ConfigurarRanking(RankingFornecedores, "Faturamento líquido por fornecedor", "C2");
            ConfigurarRanking(RankingProdutos, "Faturamento líquido por produto", "C2");

            Controls.Add(pnlTopo);
            Controls.Add(lblStatus);

            ConfigurarLayoutResponsivo();
        }

        // Faz a grade (TableLayoutPanel) e os gráficos acompanharem o tamanho da janela
        private void ConfigurarLayoutResponsivo()
        {
            var tabela = RankingFornecedores.Parent as TableLayoutPanel;

            // Se os gráficos não estiverem numa mesma tabela, cria uma
            if (tabela == null || RankingProdutos.Parent != tabela)
            {
                tabela = new TableLayoutPanel();
                Controls.Add(tabela);
                tabela.Controls.Add(RankingFornecedores, 0, 0);
                tabela.Controls.Add(RankingProdutos, 1, 0);
            }

            tabela.Dock = DockStyle.Fill;
            tabela.AutoSize = false;
            tabela.Margin = new Padding(0);
            tabela.Padding = new Padding(10);

            // Duas colunas iguais
            tabela.ColumnStyles.Clear();
            tabela.ColumnCount = 2;
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            // Se nada usa a segunda linha, a primeira ocupa a altura toda
            bool usaSegundaLinha = tabela.Controls.Cast<Control>().Any(c => tabela.GetRow(c) >= 1);
            int linhas = usaSegundaLinha ? 2 : 1;

            tabela.RowStyles.Clear();
            tabela.RowCount = linhas;
            for (int i = 0; i < linhas; i++)
                tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / linhas));

            RankingFornecedores.Dock = DockStyle.Fill;
            RankingProdutos.Dock = DockStyle.Fill;

            // A tabela (Fill) precisa ficar na frente dos controles Top/Bottom
            tabela.BringToFront();
        }

        private void ConfigurarRanking(Chart chart, string titulo, string formatoValor)
        {
            chart.BackColor = Color.White;
            chart.Margin = new Padding(10);

            chart.ChartAreas.Clear();
            chart.Series.Clear();
            chart.Legends.Clear();
            chart.Titles.Clear();

            var area = new ChartArea("area");
            area.AxisX.Interval = 1;
            area.AxisX.IsReversed = _barrasHorizontais;   // 1º lugar no topo (modo horizontal)
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;

            area.AxisY.MajorGrid.Enabled = false;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisY.LabelStyle.Enabled = false;
            area.AxisY.LineWidth = 0;
            chart.ChartAreas.Add(area);

            chart.Titles.Add(new Title(titulo, Docking.Top, ObterFonte(14, FontStyle.Bold), Color.Black));

            var serie = new Series("dados")
            {
                ChartType = _barrasHorizontais ? SeriesChartType.Bar : SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = Color.SteelBlue
            };
            serie["PointWidth"] = "0.65";
            serie.SmartLabelStyle.Enabled = false;   // acaba com as setinhas e rótulos empurrados
            chart.Series.Add(serie);

            _estados[chart] = new EstadoRanking { Titulo = titulo, Formato = formatoValor };

            // Responsivo: redesenha ao mudar de tamanho
            chart.Resize += (s, e) => Renderizar(chart);
        }

        // ---------------------------------------------------------------
        // PERÍODO
        // ---------------------------------------------------------------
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

                var erros = new List<string>();
                var avisos = new List<string>();

                // Fornecedores
                try
                {
                    var fornecedores = await Task.Run(() =>
                        _rankingFornecedoresUseCase.ExecutarAsync(inicio, fimExclusivo));

                    PreencherRankingFornecedores(fornecedores, periodoTexto);
                    if (fornecedores.Count == 0) avisos.Add("sem dados de fornecedores");
                }
                catch (Exception ex)
                {
                    erros.Add($"Fornecedores: {ex.GetBaseException().Message}");
                }

                // Produtos
                try
                {
                    var produtos = await Task.Run(() =>
                        _rankingProdutosUseCase.ExecutarAsync(inicio, fimExclusivo));

                    PreencherRankingProdutos(produtos, periodoTexto);
                    if (produtos.Count == 0) avisos.Add("sem dados de produtos");
                }
                catch (Exception ex)
                {
                    erros.Add($"Produtos: {ex.GetBaseException().Message}");
                }

                if (erros.Count > 0)
                {
                    lblStatus.ForeColor = Color.Firebrick;
                    lblStatus.Text =
                        $"Falha ao atualizar às {DateTime.Now:HH:mm:ss} - {string.Join("  |  ", erros)}";
                }
                else
                {
                    string aviso = avisos.Count > 0 ? $"   |   Atenção: {string.Join(", ", avisos)}" : "";
                    lblStatus.Text =
                        $"Período: {periodoTexto}   |   " +
                        $"Última atualização: {DateTime.Now:dd/MM/yyyy HH:mm:ss}{aviso}";
                }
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

        // ---------------------------------------------------------------
        // MONTAGEM DOS RANKINGS
        // ---------------------------------------------------------------
        private void PreencherRankingFornecedores(IEnumerable<FornecedorVendaDto> dados, string periodoTexto)
        {
            // Para ranquear por outra métrica, troque d => d.Total (e o formato "C2" em ConfigurarRanking se não for dinheiro)
            var itens = dados
                .OrderByDescending(d => d.Total)
                .Take(TopN)
                .Select(d => new ItemRanking(
                    d.Nome,
                    d.Total,
                    $"{d.Nome}\n" +
                    $"Faturamento líquido: {Moeda(d.Total)}\n" +
                    $"Lucro bruto: {Moeda(d.Lucro)}\n" +
                    $"Clientes atendidos: {d.ClientesAtendidos}\n" +
                    $"Caixas fechadas: {d.CaixaFechada.ToString("N2", PtBr)}"))
                .ToList();

            DefinirRanking(RankingFornecedores, itens, periodoTexto);
        }

        private void PreencherRankingProdutos(IEnumerable<ProdutoVendaDto> dados, string periodoTexto)
        {
            // Para ranquear por quantidade, troque p => p.Total por p => p.Quantidade (e o formato para "N0")
            var itens = dados
                .OrderByDescending(p => p.Total)
                .Take(TopN)
                .Select(p => new ItemRanking(
                    p.Nome,
                    p.Total,
                    $"{p.Nome}\n" +
                    $"Código: {p.Codigo}   Marca: {p.Marca}\n" +
                    $"Faturamento líquido: {Moeda(p.Total)}\n" +
                    $"Quantidade líquida: {p.Quantidade.ToString("N0", PtBr)}\n" +
                    $"Pedidos: {p.QtdPedidos}\n" +
                    $"Peso líquido: {p.PesoLiquido.ToString("N2", PtBr)}"))
                .ToList();

            DefinirRanking(RankingProdutos, itens, periodoTexto);
        }

        private void DefinirRanking(Chart chart, List<ItemRanking> itens, string periodoTexto)
        {
            var estado = _estados[chart];
            estado.Itens = itens;
            estado.Periodo = periodoTexto;
            Renderizar(chart);
        }

        // ---------------------------------------------------------------
        // DESENHO RESPONSIVO
        // ---------------------------------------------------------------
        private void Renderizar(Chart chart)
        {
            if (!_estados.TryGetValue(chart, out var estado)) return;
            if (chart.Width < 120 || chart.Height < 120) return;
            if (chart.ChartAreas.Count == 0 || chart.Series.Count == 0 || chart.Titles.Count == 0) return;

            var area = chart.ChartAreas[0];
            var serie = chart.Series[0];
            bool horizontal = _barrasHorizontais;

            float larguraUtil = chart.Width - 24f;
            float alturaUtil = chart.Height - 70f; // desconta o título

            // 1) Quantas posições cabem sem apertar
            int cabem = horizontal ? (int)(alturaUtil / 26f) : (int)(larguraUtil / 80f);
            int visiveis = Math.Max(3, Math.Min(TopN, cabem));
            var itens = estado.Itens.Take(visiveis).ToList();

            // 2) Espaço por barra e tamanhos de fonte
            float porBarra = (horizontal ? alturaUtil : larguraUtil) / Math.Max(itens.Count, 1);

            float fonteEixo = horizontal
                ? Limitar(porBarra / 2.6f, 8f, 11f)
                : Limitar(porBarra / 8f, 7f, 10f);

            float fonteValor = horizontal
                ? Limitar(porBarra / 2.8f, 8f, 11f)
                : Limitar(porBarra / 10.5f, 7f, 10f);

            float fonteTitulo = Limitar(chart.Width / 38f, 10f, 15f);
            float pxPorChar = fonteEixo * 0.8f;

            int anguloEixo = (!horizontal && porBarra < 130f) ? -45 : 0;
            bool compacto = horizontal ? chart.Width < 520 : porBarra < 125f;

            // 3) Tamanho máximo dos nomes
            int maxChars;
            if (horizontal)
                maxChars = (int)(chart.Width * 0.38f / pxPorChar);
            else if (anguloEixo == 0)
                maxChars = (int)(porBarra * 0.92f / pxPorChar);
            else
                maxChars = (int)(chart.Height * 0.24f / (pxPorChar * 0.72f));

            maxChars = Math.Max(8, Math.Min(45, maxChars));

            var rotulos = itens.Select((it, i) => $"{i + 1}º {Truncar(it.Nome, maxChars)}").ToList();
            var textos = itens.Select(it => FormatarValor(it.Valor, estado.Formato, compacto)).ToList();

            int maiorRotulo = rotulos.Count > 0 ? rotulos.Max(r => r.Length) : 8;
            int maiorTexto = textos.Count > 0 ? textos.Max(t => t.Length) : 8;

            // 4) Folga para o valor caber fora da barra
            double folga;
            if (horizontal)
            {
                double larguraPlot = Math.Max(120, chart.Width - maiorRotulo * pxPorChar - 40);
                double espaco = maiorTexto * fonteValor * 0.8 + 12;
                folga = 1 + 1.15 * espaco / larguraPlot;
            }
            else
            {
                double eixoPx = anguloEixo == 0
                    ? fonteEixo * 2.4
                    : maiorRotulo * pxPorChar * 0.72 + 14;
                double alturaPlot = Math.Max(120, chart.Height - 70 - eixoPx);
                double espaco = fonteValor * 2.6;
                folga = 1 + 1.15 * espaco / alturaPlot;
            }
            folga = Math.Min(folga, 1.8);

            // 5) Aplicar
            var titulo = chart.Titles[0];
            titulo.Font = ObterFonte(fonteTitulo, FontStyle.Bold);
            titulo.Text = string.IsNullOrEmpty(estado.Periodo)
                ? estado.Titulo
                : (chart.Width >= 700
                    ? $"{estado.Titulo} ({estado.Periodo})"
                    : $"{estado.Titulo}\n{estado.Periodo}");

            area.AxisX.LabelStyle.Font = ObterFonte(fonteEixo, FontStyle.Bold);
            area.AxisX.LabelStyle.Angle = anguloEixo;
            serie.Font = ObterFonte(fonteValor, FontStyle.Bold);
            serie.LabelAngle = 0;

            serie.Points.Clear();
            for (int i = 0; i < itens.Count; i++)
            {
                int idx = serie.Points.AddXY(i + 1, itens[i].Valor);
                var ponto = serie.Points[idx];
                ponto.AxisLabel = rotulos[i];
                ponto.Label = textos[i];
                ponto.Color = CorDoRanking(i);
                ponto.ToolTip = itens[i].Tooltip;
            }

            double max = itens.Count > 0 ? itens.Max(i => i.Valor) : 0;
            double min = itens.Count > 0 ? itens.Min(i => i.Valor) : 0;

            area.AxisY.Maximum = max > 0 ? max * folga : (min < 0 ? 0 : 100);
            area.AxisY.Minimum = min < 0 ? min * folga : 0;
        }

        // Valor completo (R$ 380.133,30) ou compacto (R$ 380 mil) quando o espaço é curto
        private static string FormatarValor(double valor, string formato, bool compacto)
        {
            if (!compacto) return valor.ToString(formato, PtBr);

            bool moeda = formato.StartsWith("C", StringComparison.OrdinalIgnoreCase);
            string sinal = valor < 0 ? "-" : "";
            string prefixo = moeda ? "R$ " : "";
            double abs = Math.Abs(valor);

            if (abs >= 1_000_000) return $"{sinal}{prefixo}{(abs / 1_000_000).ToString("N2", PtBr)} mi";
            if (abs >= 100_000) return $"{sinal}{prefixo}{(abs / 1_000).ToString("N0", PtBr)} mil";
            if (abs >= 1_000) return $"{sinal}{prefixo}{(abs / 1_000).ToString("N1", PtBr)} mil";
            return $"{sinal}{prefixo}{abs.ToString("N0", PtBr)}";
        }

        private Font ObterFonte(float tamanho, FontStyle estilo)
        {
            tamanho = (float)Math.Round(tamanho * 2) / 2f; // passos de 0,5 para reaproveitar fontes
            string chave = $"{tamanho}-{estilo}";

            if (!_fontes.TryGetValue(chave, out var fonte))
            {
                fonte = new Font("Segoe UI", tamanho, estilo);
                _fontes[chave] = fonte;
            }
            return fonte;
        }

        private static float Limitar(float valor, float minimo, float maximo)
            => Math.Max(minimo, Math.Min(maximo, valor));

        private static string Truncar(string texto, int max)
        {
            texto = (texto ?? string.Empty).Trim();
            return texto.Length <= max ? texto : texto.Substring(0, max - 1) + "…";
        }

        private static string Moeda(double valor) => valor.ToString("C2", PtBr);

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