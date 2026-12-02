using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using API_Grafico.DTO;
using API_Grafico.DTO;

namespace API_Grafico.Repository
{
    public interface IVendaRepository
    {
        // Fornecedor

        Task<IReadOnlyList<FornecedorVendaDto>> ObterVendasPorFornecedorAsync(DateTime inicio, DateTime fim);
        Task<IReadOnlyList<FornecedorVendaDto>> ObterDevolucoesPorFornecedorAsync(DateTime inicio, DateTime fim);

        // Produto
        Task<IReadOnlyList<ProdutoVendaDto>> ObterVendasPorProdutoAsync(DateTime inicio, DateTime fim);
        Task<IReadOnlyList<ProdutoVendaDto>> ObterDevolucoesPorProdutoAsync(DateTime inicio, DateTime fim);
    }
}
