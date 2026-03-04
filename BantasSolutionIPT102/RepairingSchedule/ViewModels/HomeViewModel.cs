using RepairingSchedule.ViewModels;
using Domain.Models;
using Framework.Services;
using RepairingSchedule.Commands;
using System.Collections.ObjectModel;

namespace RepairingSchedule.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        public readonly IClientService _service;
        public readonly MainViewModel _mainViewModel;

       
        public ObservableCollection<Client> Clients { get; set; }

        
        public Client SelectedClient { get; set; }

        
        public string SearchText { get; set; }

        
        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddClientCommand { get; }

        public HomeViewModel(IClientService service, MainViewModel mainViewModel)
        {
            _service = service;
            _mainViewModel = mainViewModel;

            Clients = new ObservableCollection<Client>(_service.GetClients());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());

            OpenAddClientCommand = new RelayCommand(_ =>
                _mainViewModel.OpenAddClientCommand.Execute(null)); 
        }

        public void Search()
        {
            var result = _service.SearchClients(SearchText);

            Clients.Clear();
            foreach (var client in result)
                Clients.Add(client);
        }

        public void Delete()
        {
            if (SelectedClient == null) return;

            _service.RemoveClient(SelectedClient.ClientId);
            Clients.Remove(SelectedClient);
        }

        public void Update()
        {
            if (SelectedClient == null) return;

            _service.EditClient(SelectedClient);
        }
    }
}