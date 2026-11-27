using System;
using FirebirdSql.Data.FirebirdClient;

namespace API_Grafico
{
    public static class Configuracao
    {
        public const string ConnectionString =
            "";


        public static FbConnection CreateConnection()
        {
            if (string.IsNullOrWhiteSpace(ConnectionString))
                throw new ArgumentNullException(nameof(ConnectionString), "ConnectionString não configurada.");

            return new FbConnection(ConnectionString);
        }
    }
}
