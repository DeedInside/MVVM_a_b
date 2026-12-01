using MVVM_a_b.Data;
using MVVM_a_b.Model;
using MVVM_a_b.Views;
using MVVM_a_b.Views.Contorls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace MVVM_a_b.ViewModel
{
    internal class AdminContolVM: INotifyPropertyChanged
    {
        public UserControl SortFindFilt { get; set; }
        private ObservableCollection<UserControl> listItemsProducts = new();
        public ObservableCollection<UserControl> ListItemsProducts 
        {
            get
            {
                return listItemsProducts;
            }
            set
            {
                listItemsProducts = value;
                OnPropertyChanged("ListItemsProducts");
            }
        }
        public ObservableCollection<Product> Products { get; set; }
        public AdminContolVM()
        {
            Products = LocalDataContext.products;
            ListItemsProducts = InitProductsItems(Products);
        }

        public ObservableCollection<UserControl> InitProductsItems(ObservableCollection<Product> products)
        {
            ObservableCollection<UserControl> result = new();

            foreach (var product in products) 
            {
                result.Add(new ItemProductControl(product));
            }

            return result;
        }

        private RelayCommand exitCommand;
        public RelayCommand ExitCommand
        {
            get
            {
                return exitCommand ??
                  (exitCommand = new RelayCommand(obj =>
                  {
                      var currentWindow = Application.Current.Windows
                        .OfType<Window>()
                        .FirstOrDefault(w => w.IsActive)
                        ?? Application.Current.MainWindow;
                      try
                      {

                          currentWindow.Visibility = Visibility.Hidden;
                          var newWindow = (Window)Activator.CreateInstance(currentWindow.GetType());

                          newWindow.Show();
                          currentWindow.Close();
                      }
                      catch
                      {
                          currentWindow.Close();
                      }
                  }));
            }
        }

        private RelayCommand addProductCommand;
        public RelayCommand AddProductCommand
        {
            get
            {
                return addProductCommand ??
                  (addProductCommand = new RelayCommand(obj =>
                  {
                      AddProductWindow addProduct = new();

                      if(addProduct.ShowDialog() == true)
                      {
                          LocalDataContext.products.Add(addProduct.NewProduct);
                          ListItemsProducts = InitProductsItems(Products);
                      }
                  }));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
