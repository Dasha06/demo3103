using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MsBox.Avalonia;
using Stolyarova3103.Models;
using System;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Stolyarova3103;

public partial class AddAndEditOrderWindow : Window
{
    User _user;
    Order _order;
    public AddAndEditOrderWindow()
    {
        InitializeComponent();
    }

    public AddAndEditOrderWindow(User user)
    {
        InitializeComponent();
        _user = user;
        PullCombo();
    }
    public AddAndEditOrderWindow(User user, Order order)
    {
        InitializeComponent();
        PullCombo();
        _user = user;
        _order = order;
        idOrderBox.Text = _order.OrderId.ToString();
        StatusCombo.SelectedItem = _order.Status.StatusName;
        AddressCombo.SelectedItem = _order.Address.AddressName;
        CreateDate.SelectedDate = DateTimeOffset.Parse(_order.OrderCreateDate.ToString());
        DeliveryDate.SelectedDate = DateTimeOffset.Parse(_order.OrderDeliveryDate.ToString());
    }

    private void PullCombo()
    {
        var context = new StolyarovaContext();

        StatusCombo.ItemsSource = context.Statuses.Select(x => x.StatusName).ToList();
        AddressCombo.ItemsSource = context.Addresses.Select(x => x.AddressName).ToList();
    }

    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var context = new StolyarovaContext();
        StringBuilder errors = new StringBuilder();

        if (idOrderBox.Text == null) errors.AppendLine("Артикул заказа не вписан");
        if (StatusCombo.SelectedIndex == -1) errors.AppendLine("Статус не выбран");
        if (AddressCombo.SelectedIndex == -1) errors.AppendLine("Адрес пункта выдачи не выбран");
        if (CreateDate.SelectedDate == null) errors.AppendLine("Дата создания не выбрана");
        if (DeliveryDate.SelectedDate == null) errors.AppendLine("Дата доставки не выбрана");

        if (!int.TryParse(idOrderBox.Text, out int orderId) && idOrderBox.Text != null) errors.AppendLine("Артикул заказа не в числовом формате");

        if (errors.Length > 0)
        { 
            var message = MessageBoxManager.GetMessageBoxStandard("Уведомление", errors.ToString(),
                MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await message.ShowAsync();
        }
        else if (_order != null) 
        {
            _order.OrderId = orderId;
            _order.AddressId = context.Addresses.Where(x => x.AddressName == AddressCombo.SelectedItem!.ToString()).Select(x => x.AddressId).FirstOrDefault();
            _order.UserId = _user.UserId;
            _order.OrderCreateDate = DateOnly.Parse(CreateDate.SelectedDate.ToString());
            _order.OrderDeliveryDate = DateOnly.Parse(DeliveryDate.SelectedDate.ToString());

            context.Orders.Update(_order);
            context.SaveChanges();

            OrdersWindow orders = new OrdersWindow(_user);
            orders.Show();
            Close();
        }

        else
        {
            var newOrder = new Order
            {
                OrderId = orderId,
                OrderCode = context.Orders.Select(x => x.OrderCode).Max() +1,
                AddressId = context.Addresses.Where(x => x.AddressName == AddressCombo.SelectedItem!.ToString()).Select(x => x.AddressId).FirstOrDefault(),
                UserId = _user.UserId,
                OrderCreateDate = DateOnly.Parse(CreateDate.SelectedDate.ToString()),
                OrderDeliveryDate = DateOnly.Parse(DeliveryDate.SelectedDate.ToString())
            };

            context.Orders.Add(newOrder);
            context.SaveChanges();

            OrdersWindow orders = new OrdersWindow(_user);
            orders.Show();
            Close();

        }

    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        OrdersWindow orders = new OrdersWindow(_user);
        orders.Show();
        Close();
    }
}