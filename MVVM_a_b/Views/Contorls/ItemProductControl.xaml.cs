using MVVM_a_b.Model;
using System.Windows.Controls;

namespace MVVM_a_b.Views.Contorls
{
    public partial class ItemProductControl : UserControl
    {
        public string DecorCount { get; set; } = null;
        public Product Product { get; set; } = null;
        public ItemProductControl(Product product)
        {
            InitializeComponent();

            Product = product;

            DataContext = this;

            if(product.Count <= 0)
            {
                DecorCount = "Strikethrough";
            }
        }
    }
}
