using System.Data;
using Dapper;
using Financiera.Api.Data;
using Financiera.Api.DTOs;
using Financiera.Api.Models;
using Financiera.Api.Repositories.Interfaces;

namespace Financiera.Api.Repositories.Implementations
{
    public class CreditoRepository : ICreditoRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public CreditoRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task InsertAsync(Credito credito)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CodigoCredito", credito.CodigoCredito, DbType.String);
            parameters.Add("@ClienteId", credito.ClienteId, DbType.Guid);
            parameters.Add("@MontoPrestamo", credito.MontoPrestamo, DbType.Decimal);
            parameters.Add("@TasaInteresMensual", credito.TasaInteresMensual, DbType.Decimal);
            parameters.Add("@PlazoMeses", credito.PlazoMeses, DbType.Int32);
            parameters.Add("@FechaOtorgamiento", credito.FechaOtorgamiento, DbType.DateTime);

            await connection.ExecuteAsync(
                "sp_Credito_Insert",
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<CreditoResponseDto>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();

            var creditos = await connection.QueryAsync<CreditoResponseDto>(
                "sp_Credito_GetAll",
                commandType: CommandType.StoredProcedure);

            return creditos;
        }

        public async Task<CreditoResponseDto?> GetByCodigoAsync(string codigoCredito)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@CodigoCredito", codigoCredito, DbType.String);

            var credito = await connection.QueryFirstOrDefaultAsync<CreditoResponseDto>(
                "sp_Credito_GetByCodigo",
                parameters,
                commandType: CommandType.StoredProcedure);

            return credito;
        }

        public async Task<IEnumerable<CreditoResponseDto>> GetByClienteIdAsync(Guid clienteId)
        {
            using var connection = _connectionFactory.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@ClienteId", clienteId, DbType.Guid);

            var creditos = await connection.QueryAsync<CreditoResponseDto>(
                "sp_Credito_GetByClienteId",
                parameters,
                commandType: CommandType.StoredProcedure);

            return creditos;
        }
    }
}