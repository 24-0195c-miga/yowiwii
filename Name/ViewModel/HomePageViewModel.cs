using Name.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;


namespace Name.ViewModel
{
    internal class HomePageViewModel : ObservableObject
    {

        public ObservableCollection<LostItems> LostItemsList { get; set; }
        //data
        public UserModel LoggedInUser { get; set; }

        public LostItems newLostItems { get; set; }

        private LostItems _selectedLostItems;
        public LostItems SelectedLostItems
        {
            get { return _selectedLostItems; }
            set
            {
                _selectedLostItems = value;
                OnPropertyChanged(nameof(SelectedLostItems));

                if (SelectedLostItems != null)
                {
                    newLostItems.Pangalan = SelectedLostItems.Pangalan;
                    newLostItems.ItemName = SelectedLostItems.ItemName;
                    newLostItems.Description = SelectedLostItems.Description;
                    newLostItems.Location = SelectedLostItems.Location;
                    newLostItems.DateReported = SelectedLostItems.DateReported;
                    newLostItems.IsFound = SelectedLostItems.IsFound;
                }

            }
        }

        public ICommand ShowHomePageCommand { get; set; }
        public ICommand SaveCommand { get; set; }

        public ICommand DeleteCommand { get; set; }

        public ICommand ClearCommand { get; set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand ExitCommand { get; set; }





        public HomePageViewModel(UserModel CurrentUser)
        {
            LostItemsList = new ObservableCollection<LostItems>()
            {
                new LostItems { Pangalan = "Toriel",ItemName = " Wallet", Description = "Black", Location = "Library", DateReported = new DateTime(2024, 5, 10), IsFound = true },
                new LostItems { Pangalan = "Sans", ItemName = " Keys", Description = "Set of 3", Location = "Cafeteria", DateReported = new DateTime(2024, 5, 12), IsFound = true },
                new LostItems { Pangalan = "Baby", ItemName = " Backpack", Description = "Blue with white stripes", Location = "Gym", DateReported = new DateTime(2024, 5, 15), IsFound = false },
                new LostItems { Pangalan = "Angel", ItemName = " Phone", Description = "iPhone 12", Location = "Lecture Hall", DateReported = new DateTime(2024, 5, 18), IsFound = false },
                new LostItems { Pangalan = "Nigger", ItemName = " Sunglasses", Description = "Ray-Ban Aviators", Location = "Park", DateReported = new DateTime(2024, 5, 20), IsFound = false }

            };

            LoggedInUser = CurrentUser;
            newLostItems = new LostItems();
            _selectedLostItems = new LostItems();
            ShowHomePageCommand = new RelayCommand(ExecuteShowHomePage);
            SaveCommand = new RelayCommand(ExecuteSaveCommand);
            DeleteCommand = new RelayCommand(ExecuteDeleteCommand);
            ClearCommand = new RelayCommand(ExecuteClearCommand);
            LogoutCommand = new RelayCommand(ExecuteLogout);
            ExitCommand = new RelayCommand(ExecuteExit);


        }


        public void ExecuteShowHomePage(object? par)
        {
            // This method can be used to refresh the home page.
            // Refresh Current Window
            var homePageWindow = new View.HomePage();
            homePageWindow.DataContext = this; // Set the DataContext to the current ViewModel
            homePageWindow.Show();
            //close the current main window
            Application.Current.MainWindow.Close();
        }

        public void ExecuteSaveCommand(object? par)
        {

            LostItemsList.Add(new LostItems
            {
                Pangalan = newLostItems.Pangalan,
                ItemName = newLostItems.ItemName,
                Description = newLostItems.Description,
                DateReported = newLostItems.DateReported,
                Location = newLostItems.Location,
                IsFound = newLostItems.IsFound
            });
            MessageBox.Show("NEW ITEM ADDED!", "SUCCESS", MessageBoxButton.OK, MessageBoxImage.Information);
            newLostItems.Pangalan = string.Empty;
            newLostItems.ItemName = string.Empty;
            newLostItems.Description = string.Empty;
            newLostItems.Location = string.Empty;
            newLostItems.DateReported = DateTime.Now;
            newLostItems.IsFound = false;
        }

        public void ExecuteDeleteCommand(object? par)
        {
            LostItemsList.Remove(SelectedLostItems);
            MessageBox.Show($"DELETED.",$"DELETE", MessageBoxButton.OK, MessageBoxImage.Information);

        }

        public void ExecuteClearCommand(object? par)
        {
            newLostItems.Pangalan = string.Empty;
            newLostItems.ItemName = string.Empty;
            newLostItems.Description = string.Empty;
            newLostItems.Location = string.Empty;
            newLostItems.DateReported = DateTime.Now;
            newLostItems.IsFound = false;
            MessageBox.Show($"CLEARED.", $"CLEAR.", MessageBoxButton.OK, MessageBoxImage.Information);

        }


        public void ExecuteLogout(object? par)
        {
            var loginWindow = new View.User_Login();
            loginWindow.Show();
            //close the current main window
            Application.Current.MainWindow.Close();
        }

        public void ExecuteExit(object? par)
        {
            Application.Current.Shutdown();
        }

        public void ExecuteViewFoundItems(object? par)
        {
            MessageBox.Show("This feature is coming soon!", "Coming Soon", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}