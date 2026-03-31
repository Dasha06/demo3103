using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using Stolyarova3103.Models;
using System.Linq;

namespace Stolyarova3103
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (LoginBlock.Text != null && PasswordBlock.Text != null)
            {
                var context = new StolyarovaContext();
                var foundUser = context.Users.Include(x => x.Role).FirstOrDefault(x => x.UserLogin == LoginBlock.Text && x.UserPassword == PasswordBlock.Text);

                if (foundUser != null)
                {
                    if (foundUser.Role.RoleName == "Авторизированный клиент")
                    {
                        UserWindow user = new UserWindow(foundUser);
                        user.Show();
                        Close();
                    }
                    else
                    {
                        AdminAndManagerWindow adminAndManager = new AdminAndManagerWindow(foundUser);
                        adminAndManager.Show();
                        Close();
                    }
                }
                else
                {
                    var message = MessageBoxManager.GetMessageBoxStandard("Уведомление", "Логин или пароль неправильно внесены",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                    await message.ShowAsync();
                }
            }
            else
            {
                UserWindow user = new UserWindow();
                user.Show();
                Close();
            }

        }

    }
}