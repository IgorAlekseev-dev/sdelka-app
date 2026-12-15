using Sdelka.Application;
using Sdelka.Domain.Entities;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Sdelka.Desktop.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private User? selectedUser;

    public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();

    public User? SelectedUser
    {
        get { return selectedUser; }
        set { SetProperty(ref selectedUser, value); }
    }

    public SettingsViewModel()
    {
    }

    public SettingsViewModel(IDataAccess dataAccess, User currentUser)
    {
        List<User> list = dataAccess.GetUsers();
        foreach (User u in list)
        {
            Users.Add(u);
            if (u.Id == currentUser.Id)
            {
                SelectedUser = u;
            }
        }
    }
}