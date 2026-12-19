using Final_project.Core.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Common
{
    public class DbContext : IDbContext, IDisposable

    {
        private DbConnection connection;
        private readonly IConfiguration configuration;
        public DbContext(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
        public DbConnection Connection
        {
            get
            {
                if (connection == null)
                {
                    connection = new OracleConnection(configuration["ConnectionStrings:DBConnectionString"]);
                    connection.Open();
                }
                else if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                return connection;
            }

        }

        // Called at the end of every request. Without it the connection is never given back
        // to the pool, and after about 100 requests the API stops answering (ORA-50012).
        public void Dispose()
        {
            connection?.Dispose();
        }
    }
}