using MVVM_a_b.ViewModel;
using System.Windows.Controls;

namespace MVVM_a_b.Views.Admins
{
    public partial class AdminControl : UserControl
    {
        public AdminControl()
        {
            InitializeComponent();

            AdminContolVM control = new AdminContolVM();
            DataContext = control;
        }
    }
}
