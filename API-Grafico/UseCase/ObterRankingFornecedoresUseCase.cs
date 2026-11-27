using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API_Grafico.DTO;

using API_Grafico.Repositories;

namespace API_Grafico.UseCases
{
    public class ObterRankingFornecedoresUseCase
    {
        private readonly IVendaRepository _repositorio;

        public ObterRankingFornecedoresUseCase(IVendaRepository repositorio)
        {
            _repositorio = repositorio;
        }

        // Devolve o resultado LÍQUIDO (vendas - devoluções) por fornecedor
        public async Task<IReadOnlyList<FornecedorVendaDto>> ExecutarAsync(DateTime inicio, DateTime fim)
        {
            var vendas = await _repositorio.ObterVendasPorFornecedorAsync(inicio, fim).ConfigureAwait(false);
            var devolucoes = await _repositorio.ObterDevolucoesPorFornecedorAsync(inicio, fim).ConfigureAwait(false);

            var liquido = vendas.ToDictionary(v => v.Id);

            foreach (var d in devolucoes)
            {
                if (!liquido.TryGetValue(d.Id, out var item))
                {
                    item = new FornecedorVendaDto
                    {
                        Id = d.Id,
                        CodigoExterno = d.CodigoExterno,
                        Nome = d.Nome
                    };
                    liquido[d.Id] = item;
                }

                item.Total -= d.Total;
                item.TotalCusto -= d.TotalCusto;
                item.CaixaFechada -= d.CaixaFechada;
                // ClientesAtendidos permanece o das vendas (subtrair clientes distintos não faz sentido)
            }

            return liquido.Values.ToList();
        }
    }
}