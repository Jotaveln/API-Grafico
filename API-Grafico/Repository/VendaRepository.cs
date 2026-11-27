using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using API_Grafico.DTO;
using API_Grafico.DTO;
using Dapper;
using FirebirdSql.Data.FirebirdClient;

namespace API_Grafico.Repositories
{
    public class VendaRepository : IVendaRepository
    {
        private const string FiltroVenda =
            "CFOP.CFOFG_VENDA = 'S' AND CFOP.CFOFG_NEGOCIAR = 'N'";

        private const string FiltroDevolucao =
            "CFOP.CFOFG_DEVOLUCAO = 'S' AND CFOP.CFOFG_NEGOCIAR = 'N'";

        private const string SqlBase = @"
SELECT FORN.ISN_FORNECEDOR AS Id,
       FORN.FORCN_FORNECEDOR AS CodigoExterno,
       FORN.FORNM_FORNECEDOR AS Nome,
       CAST(SUM(IPED.IPEQT_QUANTIDADE * (IPED.IPEVL_UNITARIO + IPED.IPEVL_ACRESCIMO - IPED.IPEVL_DESCONTO) * (1 - (IPED.IPEPR_DESCPED / 100))) AS DOUBLE PRECISION) AS Total,
       CAST(SUM(IPED.IPEQT_QUANTIDADE * IPED.IPEVL_CUSTO_FINAL) AS DOUBLE PRECISION) AS TotalCusto,
       COUNT(DISTINCT PED.ISN_CLIENTE) AS ClientesAtendidos,
       CAST(SUM(IPED.IPEQT_QUANTIDADE / COALESCE(PROD.PROQT_CAIXA_FECHADA, 1)) AS DOUBLE PRECISION) AS CaixaFechada
FROM T_PEDIDO PED
INNER JOIN T_ITEM_PEDIDO IPED ON (IPED.ISN_PEDIDO = PED.ISN_PEDIDO)
INNER JOIN T_TIPO_PEDIDO TPED ON (TPED.ISN_TIPO_PEDIDO = PED.ISN_TIPO_PEDIDO)
INNER JOIN T_PRODUTO PROD ON (PROD.ISN_PRODUTO = IPED.ISN_PRODUTO)
INNER JOIN T_FORNECEDOR FORN ON (FORN.ISN_FORNECEDOR = PROD.ISN_FORNECEDOR)
INNER JOIN T_CFOP CFOP ON (CFOP.ISN_CFOP = PED.ISN_CFOP)
INNER JOIN T_GRUPO GRUP ON (GRUP.ISN_GRUPO = PROD.ISN_GRUPO)
INNER JOIN T_TIPO_PRODUTO TPRO ON (PROD.ISN_TIPO_PRODUTO = TPRO.ISN_TIPO_PRODUTO)
INNER JOIN T_CLIENTE CLIE ON (CLIE.ISN_CLIENTE = PED.ISN_CLIENTE)
INNER JOIN T_REPRESENTANTE REP ON (REP.ISN_REPRESENTANTE = PED.ISN_REPRESENTANTE)
INNER JOIN T_FORMA_PAGAMENTO FP ON (PED.ISN_FORMA_PAGAMENTO = FP.ISN_FORMA_PAGAMENTO)
INNER JOIN T_ESTOQUE EST ON (EST.ISN_PRODUTO = PROD.ISN_PRODUTO)
JOIN T_GRUPO_FORNECEDOR GF ON (GF.ISN_GRUPO_FORNECEDOR = FORN.ISN_GRUPO_FORNECEDOR)
JOIN T_EQUIPE_VENDA EQP ON (EQP.ISN_EQUIPE_VENDA = REP.ISN_EQUIPE_VENDA)
WHERE PED.PEDDT_TRANSFERENCIA >= @Inicio AND
      PED.PEDDT_TRANSFERENCIA < @Fim AND
      PED.PEDFG_TRANSFERIDO = 'S' AND
      PED.ISN_EMPRESA = 1 AND
      {FILTRO_CFOP} AND
      FP.FPACN_FORMA <> 'BN' AND
      TPRO.TPFG_TIPO_PRODUTO = 'V' AND
      TPED.TIPFG_ESTOQUE_LOJA = 'N' AND
      TPED.TIPFG_AVARIA_ACERTO = 'N'
GROUP BY FORN.ISN_FORNECEDOR, FORN.FORCN_FORNECEDOR, FORN.FORNM_FORNECEDOR";

        private static readonly string SqlVenda =
            SqlBase.Replace("{FILTRO_CFOP}", FiltroVenda);

        private static readonly string SqlDevolucao =
            SqlBase.Replace("{FILTRO_CFOP}", FiltroDevolucao);

        private readonly string _connectionString;

        public VendaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public Task<IReadOnlyList<FornecedorVendaDto>> ObterVendasPorFornecedorAsync(DateTime inicio, DateTime fim)
            => ExecutarAsync(SqlVenda, inicio, fim);

        public Task<IReadOnlyList<FornecedorVendaDto>> ObterDevolucoesPorFornecedorAsync(DateTime inicio, DateTime fim)
            => ExecutarAsync(SqlDevolucao, inicio, fim);

        private async Task<IReadOnlyList<FornecedorVendaDto>> ExecutarAsync(string sql, DateTime inicio, DateTime fim)
        {
            using var conn = new FbConnection(_connectionString);
            await conn.OpenAsync().ConfigureAwait(false);

            var linhas = await conn.QueryAsync<FornecedorVendaDto>(
                sql,
                new { Inicio = inicio, Fim = fim },
                commandTimeout: 120).ConfigureAwait(false);

            return linhas.AsList();
        }
    }
}
