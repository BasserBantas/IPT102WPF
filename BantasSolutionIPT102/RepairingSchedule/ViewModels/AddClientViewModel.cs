using RepairingSchedule.ViewModels;
using Domain.Models;
using Framework.Services;
using RepairingSchedule.Commands;
using System;

namespace RepairingSchedule.ViewModels
{
    public class AddClientViewModel : BaseViewModel
    {
        public readonly IClientService _service;
        public readonly MainViewModel _mainViewModel;

       
        public string ClientName { get; set; }
        public string ContactNumber { get; set; }
        public DateTime RepairDate { get; set; } = DateTime.Now;
        public string RepairTime { get; set; }

       
        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddClientViewModel(IClientService service, MainViewModel mainViewModel)
        {
            _service = service;
            _mainViewModel = mainViewModel;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _mainViewModel.OpenHomeCommand.Execute(null));
        }

        public void Save()
        {
            var client = new Client
            {
                ClientName = ClientName,
                ContactNumber = ContactNumber,
                Date = RepairDate,
                Time = RepairTime
            };

            _service.CreateClient(client);

           
            _mainViewModel.OpenHomeCommand.Execute(null);
        }
    }
}