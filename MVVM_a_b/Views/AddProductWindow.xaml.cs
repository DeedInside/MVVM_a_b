using Microsoft.Win32;
using MVVM_a_b.Data;
using MVVM_a_b.Model;
using System.Windows;

namespace MVVM_a_b.Views
{
    public partial class AddProductWindow : Window
    {
        public Product NewProduct { get; set; } = new();
        public AddProductWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private RelayCommand saveProductCommand;
        public RelayCommand SaveProductCommand
        {
            get
            {
                return saveProductCommand ??
                  (saveProductCommand = new RelayCommand(obj =>
                  {
                      if (!string.IsNullOrWhiteSpace(NewProduct.Name) &&
                          NewProduct.Price >= 1 &&
                          NewProduct.Count >= 0 &&
                          !string.IsNullOrWhiteSpace(NewProduct.ImagePath) &&
                          !string.IsNullOrWhiteSpace(NewProduct.Description))
                      {
                          DialogResult = true;
                      }
                      else
                      {
                          MessageBox.Show("заполните все поля");
                      }
                  }));
            }
        }
        private RelayCommand addImageCommand;
        public RelayCommand AddImageCommand
        {
            get
            {
                return addImageCommand ??
                  (addImageCommand = new RelayCommand(obj =>
                  {
                      OpenFileDialog openFile = new();

                      if(openFile.ShowDialog() == true)
                      {
                          NewProduct.ImagePath = openFile.SafeFileName;
                      }
                  }));
            }
        }
        private RelayCommand closeCommand;
        public RelayCommand CloseCommand
        {
            get
            {
                return closeCommand ??
                  (closeCommand = new RelayCommand(obj =>
                  {
                      DialogResult = false;
                  }));
            }
        }
    }
}
