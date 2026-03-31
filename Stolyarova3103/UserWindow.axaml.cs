using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Stolyarova3103.Models;
using System.Linq;

namespace Stolyarova3103;

public partial class UserWindow : Window
{
    public UserWindow()
    {
        InitializeComponent();
        GetInfo();
    }

    public UserWindow(User user)
    {
        InitializeComponent();
        UserBlock.Text = user.UserName;
        GetInfo();
    }

    private void GetInfo()
    {
        var context = new StolyarovaContext();
        var productList = context.Products
            .Include(x => x.Manufacturer)
            .Include(x =>x.Category)
            .Include(x =>x.Provider)
            .Include(x=> x.Unit)
            .Include(x => x.Namecat).ToList();

        ProductListBox.ItemsSource = productList;
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainWindow main = new MainWindow();
        main.Show();
        Close();
    }
}