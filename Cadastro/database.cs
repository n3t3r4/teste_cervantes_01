using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace Cadastro
{
    internal class database
    {
       private static string connectionString = "Host=localhost;Port=5432;Database=database_cervantes01;Username=usercervantes;Password=010203";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}
