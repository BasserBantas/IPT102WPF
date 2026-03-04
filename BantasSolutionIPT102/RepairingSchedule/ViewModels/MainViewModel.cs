using RepairingSchedule.Commands;
using Framework.Services;

namespace RepairingSchedule.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public BaseViewModel _currentView;
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

       
        public RelayCommand OpenHomeCommand { get; }
        public RelayCommand OpenAddClientCommand { get; }

        public readonly IClientService _clientService;

        
        public MainViewModel(IClientService clientService)
        {
            _clientService = clientService;

            OpenHomeCommand = new RelayCommand(_ => OpenHome());
            OpenAddClientCommand = new RelayCommand(_ => OpenAddClient());

            
            OpenHome();
        }

        public void OpenHome()
        {
            CurrentView = new HomeViewModel(_clientService, this);
        }

        public void OpenAddClient()
        {
            CurrentView = new AddClientViewModel(_clientService, this);
        }
    }
}