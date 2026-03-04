using Dapper;
using Domain.Models;
using Framework.Repositories;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Framework.Data;
using System.Data;
using System.Linq;

namespace Framework.Repositories
{
    
    public class ClientRepository : IClientRepository
    {
        public readonly ClientDbContext _context;

        public ClientRepository(ClientDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Client> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Client>(
                "sp_GetAllClients",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Client> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Client>(
                "sp_SearchClients",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Client client)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "sp_AddClient",
                new
                {
                    client.ClientName,
                    client.ContactNumber,
                    client.Date,
                    client.Time
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Client client)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "sp_UpdateClient",
                client,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "sp_DeleteClient",
                new { ClientId = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
