using System.Data;
using Dapper;
using Financiera.Api.Data;
using Financiera.Api.Models;
using Financiera.Api.Repositories.Interfaces;

namespace Financiera.Api.Repositories.Implementations
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ClienteRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task InsertAsync(Cliente cliente)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", cliente.Id, DbType.Guid);
            parameters.Add("@NombreCompleto", cliente.NombreCompleto, DbType.String);
            parameters.Add("@Dni", cliente.Dni, DbType.String);
            parameters.Add("@Correo", cliente.Correo, DbType.String);
            parameters.Add("@Telefono", cliente.Telefono, DbType.String);

            await connection.ExecuteAsync(
                "sp_Cliente_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();

            var clientes = await connection.QueryAsync<Cliente>(
                "sp_Cliente_GetAll",
                commandType: CommandType.StoredProcedure);

            return clientes;
        }

        public async Task<Cliente?> GetByIdAsync(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id, DbType.Guid);

            var cliente = await connection.QueryFirstOrDefaultAsync<Cliente>(
                "sp_Cliente_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return cliente;
        }

        public async Task DesactivarAsync(Guid id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id, DbType.Guid);

            await connection.ExecuteAsync(
                "sp_Cliente_Desactivar",
                parameters,
                commandType: CommandType.StoredProcedure);
        }
    }
}
