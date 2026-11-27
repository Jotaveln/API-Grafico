using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_Grafico.DTO
{
    public class FornecedorVendaDto
    {
        public int Id { get; set; }
        public int CodigoExterno { get; set; }
        public string Nome { get; set; } = string.Empty;
        public double Total { get; set; }
        public double TotalCusto { get; set; }
        public int ClientesAtendidos { get; set; }
        public double CaixaFechada { get; set; }

        // Calculado, não vem do banco
        public double Lucro => Total - TotalCusto;
    }
}

