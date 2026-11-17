using MVVM_a_b.Model;
using MVVM_a_b.Views;
using System.Windows;
using System.Windows.Controls;

namespace MVVM_a_b.ViewModel
{
    internal class AdminContolVM
    {
        public UserControl SortFindFilt { get; set; }

        public AdminContolVM()
        {

        }

        private RelayCommand exitCommand;
        public RelayCommand ExitCommand
        {
            get
            {
                return exitCommand ??
                  (exitCommand = new RelayCommand(obj =>
                  {
                      Application.Current.MainWindow.Visibility = Visibility.Hidden;
                      
                      Main main = new Main();
                      main.Show();

                      Application.Current.MainWindow.Close();
                  }));
            }
        }

    }
}
