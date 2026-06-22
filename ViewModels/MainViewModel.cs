using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using VendingManager.Models;
using VendingManager.Services;

namespace VendingManager.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiService;
        private readonly User _currentUser;
        private readonly NotificationService _notificationService;

     
        public MainViewModel(ApiService apiService, User currentUser, NotificationService notificationService)
        {
            _apiService = apiService;
            _currentUser = currentUser;
            _notificationService = notificationService;

            UserFullName = currentUser.Full_name;
            UserRole = currentUser.Role;
            FranchiseName = "ООО Торговые Автоматы";
        }

        private UserControl _currentPage;
        public UserControl CurrentPage
        {
            get => _currentPage;
            set { _currentPage = value; OnPropertyChanged(); }
        }

        private string _userFullName;
        public string UserFullName
        {
            get => _userFullName;
            set { _userFullName = value; OnPropertyChanged(); OnPropertyChanged(nameof(UserInitials)); }
        }

        private string _userRole;
        public string UserRole
        {
            get => _userRole;
            set { _userRole = value; OnPropertyChanged(); }
        }

        private string _franchiseName;
        public string FranchiseName
        {
            get => _franchiseName;
            set { _franchiseName = value; OnPropertyChanged(); }
        }

        public string UserInitials
        {
            get
            {
                if (string.IsNullOrWhiteSpace(UserFullName)) return "??";
                var parts = UserFullName.Split(' ');
                return string.Concat(parts.Where(p => !string.IsNullOrEmpty(p)).Select(p => p[0])).ToUpper();
            }
        }

        public void SetCurrentUser(User user)
        {
            UserFullName = user.Full_name;
            UserRole = user.Role;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}