using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Order_repository.data
{
    internal class DbConnectionFactory
    {
        private readonly string connectionString;

        public DbConnectionFactory()
        {
            connectionString =
                Environment.GetEnvironmentVariable("ORDERDB_CONNECTION")
                ?? throw new InvalidOperationException(
                    "Database connection string not configured."
                );
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }


}
