using MVVM_a_b.Model;
using MVVM_a_b.Views.Admins;
using MVVM_a_b.Views.Menegers;
using MVVM_a_b.Views.Users;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace MVVM_a_b.ViewModel
{
    public class MainVM
    {
        public UserControl SelectContorl { get; set; }
        public User AuthUser { get; set; }

        public MainVM(User user)
        {
            AuthUser = user;
            if(AuthUser.Role.Name == "user")
            {
                UsersControl control = new UsersControl();
                SelectContorl = control;
            }
            else if(AuthUser.Role.Name == "meneger")
            {
                MenegerControl control = new MenegerControl();
                SelectContorl = control;
            }
            else if (AuthUser.Role.Name == "admin")
            {
                AdminControl control = new AdminControl();
                SelectContorl = control;
            }
            else
            {
                //todo переделать на null exception
                throw new Exception("ошибка пользователя");
            }
        }
    }
}
