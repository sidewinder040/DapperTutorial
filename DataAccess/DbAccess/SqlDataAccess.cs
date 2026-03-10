using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using Microsoft.Data;
using Dapper;
using Microsoft.Data.SqlTypes;
using System.Data;


namespace DataAccess.DbAccess
{
    public class SqlDataAccess : ISqlDataAccess
    {
        private IConfiguration _config;
        public SqlDataAccess(IConfiguration config)
        {
            _config = config;
        }

        public async Task<IEnumerable<T>> LoadData<T, U>(
            string storedProcedure,
            U parameters,
            string ConnectionId = "Default")
        {
            using IDbConnection connection = new
                SqlConnection(_config.GetConnectionString(ConnectionId));

            return await connection.QueryAsync<T>(storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task SaveData<T>(string storedProcedure,
            T parameters,
            string ConnectionId = "Default")
        {
            using IDbConnection connection = new
               SqlConnection(_config.GetConnectionString(ConnectionId));

            await connection.ExecuteAsync(storedProcedure,
                parameters, commandType: CommandType.StoredProcedure);
        }


    }
}
