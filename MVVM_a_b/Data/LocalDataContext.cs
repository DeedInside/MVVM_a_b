using MVVM_a_b.Model;
using System.Collections.ObjectModel;

namespace MVVM_a_b.Data
{
    public static class LocalDataContext
    {
        public static List<Role> Roles { get; set; } = new List<Role>()
        {
            new Role(){ Id = 1, Name = "user"},
            new Role(){ Id = 2, Name = "meneger"},
            new Role(){ Id = 3, Name = "admin"},
        };
        public static List<User> Users { get; set; } = new List<User>()
        {
            new User(){Id = 1, Login = "1", Password = "1", Role = Roles[0], Name = "name 1"},
            new User(){Id = 2, Login = "2", Password = "2", Role = Roles[1], Name = "name 2"},
            new User(){Id = 3, Login = "3", Password = "3", Role = Roles[2], Name = "name 3"},
        };
        public static ObservableCollection<Product> products { get; set; } = new()
        {
            new Product(){Id = 1, Count = 0, Description = "description 1", Name = "name - 1", Price = 1999, ImagePath = "Source\\Images\\Default.png"},
            new Product(){Id = 2, Count = 98, Description = "description 2", Name = "name - 2", Price = 1, ImagePath = "Source\\Images\\Default.png"},
        };
    }
}
