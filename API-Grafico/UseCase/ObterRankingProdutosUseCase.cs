using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API_Grafico.DTO;
using API_Grafico.Repository;

namespace API_Grafico.UseCases
{
    public class ObterRankingProdutosUseCase
    {
        private readonly IVendaRepository _repositorio;

        public ObterRankingProdutosUseCase(IVendaRepository repositorio)
        {
            _repositorio = repositorio;
        }

        // Devolve o resultado LÍQUIDO (vendas - devoluções) por produto
        public async Task<IReadOnlyList<ProdutoVendaDto>> ExecutarAsync(DateTime inicio, DateTime fim)
        {
            var vendas = await _repositorio.ObterVendasPorProdutoAsync(inicio, fim).ConfigureAwait(false);
            var devolucoes = await _repositorio.ObterDevolucoesPorProdutoAsync(inicio, fim).ConfigureAwait(false);

            var liquido = new Dictionary<string, ProdutoVendaDto>();

            foreach (var v in vendas)
            {
                string chave = Chave(v.Codigo);
                v.Codigo = chave;

                if (liquido.TryGetValue(chave, out var existente))
                {
                    existente.Total += v.Total;
                    existente.Quantidade += v.Quantidade;
                    existente.QtdPedidos += v.QtdPedidos;
                    existente.PesoLiquido += v.PesoLiquido;
                }
                else
                {
                    liquido[chave] = v;
                }
            }

            foreach (var d in devolucoes)
            {
                string chave = Chave(d.Codigo);

                if (!liquido.TryGetValue(chave, out var item))
                {
                    item = new ProdutoVendaDto { Codigo = chave, Nome = d.Nome };
                    liquido[chave] = item;
                }

                item.Total -= d.Total;
                item.Quantidade -= d.Quantidade;
            }

            return liquido.Values.ToList();
        }

        private static string Chave(string codigo) => (codigo ?? string.Empty).Trim();
    }
}