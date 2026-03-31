using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Stolyarova3103.Models;
using System.Linq;

namespace Stolyarova3103;

public partial class OrdersWindow : Window
{
    User _user;
    public OrdersWindow()
    {
        InitializeComponent();
        GetInfo();
    }

    public OrdersWindow(User user)
    {
        InitializeComponent();
        _user = user;
        GetInfo();
        if (_user.Role.RoleName == "Администратор") AddButton();
    }

    private void GetInfo()
    {
        var context = new StolyarovaContext();

        var orders = context.Orders.Include(x => x.OrderProducts).Include(x => x.Address).Include(x => x.Status).ToList();
        OrderListBox.ItemsSource = orders;
    }

    private void AddButton()
    {
        Button addProduct = new Button();
        addProduct.Content = "Добавить заказ";
        addProduct.Click += AddOrder_Click;
        ButtonsPanel.Children.Add(addProduct);
    }

    private void AddOrder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AddAndEditOrderWindow addAndEditOrder = new AddAndEditOrderWindow(_user);
        addAndEditOrder.Show();
        Close();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AdminAndManagerWindow adminAndManager = new AdminAndManagerWindow(_user);
        adminAndManager.Show();
        Close();
    }

    private void OrderListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (OrderListBox.SelectedItem != null && _user.Role.RoleName == "Администратор")
        {
            Order product = OrderListBox.SelectedItem as Order;

            AddAndEditOrderWindow addAndEdit = new AddAndEditOrderWindow(_user, Order);
            addAndEdit.Show();
            Close();
        }
    }
}