using System;
using FirebirdSql.Data.FirebirdClient;

namespace API_Grafico
{
    public static class Configuracao
    {
        public const string ConnectionString =
            "User=SYSDBA;Password=masterkey;Database=C:\\Arquivos\\Database\\lider\\DBNEGOCIUS_.FDB;DataSource=Tower;Port=3050;Dialect=3;Charset=NONE;";


        public static FbConnection CreateConnection()
        {
            if (string.IsNullOrWhiteSpace(ConnectionString))
                throw new ArgumentNullException(nameof(ConnectionString), "ConnectionString não configurada.");

            return new FbConnection(ConnectionString);
        }
    }
}
