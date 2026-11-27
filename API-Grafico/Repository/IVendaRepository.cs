using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using API_Grafico.DTO;
using API_Grafico.DTO;

namespace API_Grafico.Repositories
{
    public interface IVendaRepository
    {
        Task<IReadOnlyList<FornecedorVendaDto>> ObterVendasPorFornecedorAsync(DateTime inicio, DateTime fim);
        Task<IReadOnlyList<FornecedorVendaDto>> ObterDevolucoesPorFornecedorAsync(DateTime inicio, DateTime fim);
    }
}