using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_Grafico.DTO
{
    public class ProdutoVendaDto
    {
        public string Codigo { get; set; } = string.Empty;   // PROCC_PRODUTO
        public string Nome { get; set; } = string.Empty;     // PRODS_PRODUTO
        public string Marca { get; set; } = string.Empty;    // CLADS_CLASSIFICACAO
        public double Total { get; set; }
        public double Quantidade { get; set; }
        public double QtdCaixaFechada { get; set; }          // PROQT_CAIXA_FECHADA
        public double QtdUnidadeVenda { get; set; }          // PROQT_UNIDADE_VENDA
        public int QtdPedidos { get; set; }
        public double PesoLiquido { get; set; }
    }
}
