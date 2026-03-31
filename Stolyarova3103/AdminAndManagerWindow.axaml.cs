using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using Stolyarova3103.Models;
using System;
using System.IO;
using System.Linq;

namespace Stolyarova3103;

public partial class AdminAndManagerWindow : Window
{

    User _user;
    public AdminAndManagerWindow()
    {
        InitializeComponent();
    }

    public AdminAndManagerWindow(User user)
    {
        InitializeComponent();
        _user = user;
        UserBlock.Text = _user.UserName;
        PullCombo();
        GetInfo();
        if (_user.Role.RoleName == "Администратор") AddButton();
    }

    private void PullCombo()
    {
        var context = new StolyarovaContext();
        var combos = context.Providers.Select(x => x.ProviderName).ToList();
        combos.Add("Все поставщики");

        FilterCombo.ItemsSource = combos.OrderByDescending(x => x == "Все поставщики");
    }

    public void GetInfo()
    {
        var context = new StolyarovaContext();
        var productList = context.Products
            .Include(x => x.Manufacturer)
            .Include(x => x.Category)
            .Include(x => x.Provider)
            .Include(x => x.Unit)
            .Include(x => x.Namecat).ToList();

        if (SearchBox.Text != null)
        {
            productList = productList.Where(x => x.Manufacturer.ManufacturerName.Contains(SearchBox.Text) ||
            x.Category.CategoryName.Contains(SearchBox.Text) ||
            x.Namecat.NamecatName.Contains(SearchBox.Text) ||
            x.ProductDescription.Contains(SearchBox.Text) ||
            x.Provider.ProviderName.Contains(SearchBox.Text)).ToList();
        }

        switch (SortingCombo.SelectedIndex)
        {
            case 0:
                productList = productList.OrderBy(x => x.ProductCount).ToList();
                break;
            case 1:
                productList = productList.OrderByDescending(x => x.ProductCount).ToList();
                break;
        }

        if (FilterCombo.SelectedIndex != -1 && FilterCombo.SelectedIndex != 0)
        {
            productList = productList.Where(x => x.Provider.ProviderName == FilterCombo.SelectedItem!.ToString()).ToList();
        }


        ProductListBox.ItemsSource = productList;
    }

    private void AddButton()
    {
        Button addProduct = new Button();
        addProduct.Content = "Добавить товар";
        addProduct.Click += AddProduct_Click;
        OperationStackPanel.Children.Add(addProduct);
    }

    private void DeleteProductClick(object? sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }

    private void AddProduct_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AddAndEditProductWindow addAndEdit = new AddAndEditProductWindow(_user);
        addAndEdit.Show();
        Close();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainWindow main = new MainWindow();
        main.Show();
        Close();
    }

    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        GetInfo();
    }

    private void SortingCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        GetInfo();
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    { 
        OrdersWindow orders = new OrdersWindow(_user);
        orders.Show();
        Close();
    }

    private async void ProductListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (ProductListBox.SelectedItem != null && _user.Role.RoleName == "Администратор")
        {
            Product product = ProductListBox.SelectedItem as Product;
            
            AddAndEditProductWindow addAndEdit = new AddAndEditProductWindow(_user, product);
            addAndEdit.Show();
            Close();
        }
    }
}