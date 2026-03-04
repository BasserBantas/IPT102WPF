using System;
using Domain.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Services
{
    public interface IClientService
    {
        IEnumerable<Client> GetClients();
        IEnumerable<Client> SearchClients(string keyword);
        void CreateClient(Client client);
        void EditClient(Client client);
        void RemoveClient(int id);
    }
}
