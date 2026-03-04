using Domain.Models;
using Framework.Repositories;
using System.Collections.Generic;

namespace Framework.Services
{
    
    public class ClientService : IClientService
    {
        public readonly IClientRepository _repository;

        public ClientService(IClientRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Client> GetClients()
            => _repository.GetAll();

        public IEnumerable<Client> SearchClients(string keyword)
            => _repository.Search(keyword);

        public void CreateClient(Client client)
        {
            if (string.IsNullOrWhiteSpace(client.ClientName))
                throw new System.Exception("Client name is required");

            _repository.Add(client);
        }

        public void EditClient(Client client)
            => _repository.Update(client);

        public void RemoveClient(int id)
            => _repository.Delete(id);
    }
}