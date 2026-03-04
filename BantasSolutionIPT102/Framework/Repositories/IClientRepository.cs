using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Repositories
{
    public interface IClientRepository
    {
        IEnumerable<Client> GetAll();
        IEnumerable<Client> Search(string keyword);
        void Add(Client client);
        void Update(Client client);
        void Delete(int id);
    }
}
