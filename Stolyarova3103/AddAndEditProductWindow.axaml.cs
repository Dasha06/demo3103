using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using MsBox.Avalonia;
using Stolyarova3103.Models;
using System;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Text;

namespace Stolyarova3103;

public partial class AddAndEditProductWindow : Window
{

    User _user;
    string namePhoto;
    Product _product;
    public AddAndEditProductWindow()
    {
        InitializeComponent();
    }

    public AddAndEditProductWindow(User user)
    {
        InitializeComponent();
        _user = user;
        PullComboBoxes();
    }
    public AddAndEditProductWindow(User user, Product product)
    {
        InitializeComponent();
        _user = user;
        _product = product;
        ArticulBlock.Text = _product.ProductArticul;
        SetInfo();
        PullComboBoxes();
    }

    private void PullComboBoxes()
    {
        var context = new StolyarovaContext();

        var categor = context.Categories.Select(x => x.CategoryName).ToList();
        var manufs = context.Manufacturers.Select(x => x.ManufacturerName).ToList();
        var nameCats = context.NameCats.Select(x => x.NamecatName).ToList();
        var providers = context.Providers.Select(x => x.ProviderName).ToList();
        var units = context.Units.Select(x => x.UnitName).ToList();

        NameCatCombo.ItemsSource = nameCats;
        ManufCombo.ItemsSource = manufs;
        ProviderCombo.ItemsSource = providers;
        CategoryCombo.ItemsSource = categor;
        UnitCombo.ItemsSource = units;
    }

    private void SetInfo()
    {
        NameCatCombo.SelectedItem = _product.Namecat.NamecatName;
        ManufCombo.SelectedItem = _product.Manufacturer.ManufacturerName;
        ProviderCombo.SelectedItem = _product.Provider.ProviderName;
        CategoryCombo.SelectedItem = _product.Category.CategoryName;
        UnitCombo.SelectedItem = _product.Unit.UnitName;
        DescriptionBox.Text = _product.ProductDescription;
        PriceBox.Text = _product.ProductPrice.ToString();
        ActivDiscBox.Text = _product.ProductActiveDiscount.ToString();
        CountBox.Text = _product.ProductCount.ToString();
        PreviewImage.Source = _product.ProductImagesWithDef;
    }

    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);

        var topLevels = TopLevel.GetTopLevel(this);

        var files = await topLevels.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open Image File",
            AllowMultiple = false
        });

        var photo = new Bitmap(files[0].Path.LocalPath);
        var pixels = photo.PixelSize;

        if (pixels.Width > 300 && pixels.Height > 200)
        {
            var message = MessageBoxManager.GetMessageBoxStandard("Уведомление", "Размер фотографии не может превышать 300х200 пикселей",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await message.ShowAsync();
        }
        else
        {
            namePhoto = Guid.NewGuid().ToString("N") + ".png";
            File.Copy(files[0].Path.LocalPath, AppDomain.CurrentDomain.BaseDirectory + "/images/" + namePhoto);
        }
        PreviewImage.Source = new Bitmap(files[0].Path.LocalPath);


    }

    private async void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var context = new StolyarovaContext();
        StringBuilder errors = new StringBuilder();

        if (NameCatCombo.SelectedIndex == -1) errors.AppendLine("Наименование не выбрано");
        if (ManufCombo.SelectedIndex == -1) errors.AppendLine("Производитель не выбран");
        if (ProviderCombo.SelectedIndex == -1) errors.AppendLine("Поставщик не выбран");
        if (CategoryCombo.SelectedIndex == -1) errors.AppendLine("категория не выбрана");
        if (UnitCombo.SelectedIndex == -1) errors.AppendLine("Единица измерения не выбрана");
        if (DescriptionBox.Text == null) errors.AppendLine("Описание не заполнено");
        if (PriceBox.Text == null) errors.AppendLine("Цена не заполнена");
        if (ActivDiscBox.Text == null) errors.AppendLine("Дейсвующая скидка не заполнена");
        if (CountBox.Text == null) errors.AppendLine("Количество на складе не заполнено");

        if (!double.TryParse(PriceBox.Text, out double price) && PriceBox.Text != null) errors.AppendLine("Цена не в числовом формате");
        if (!int.TryParse(ActivDiscBox.Text, out int activDiscount) && ActivDiscBox.Text != null) errors.AppendLine("Действующая скидка не в числовом формате");
        if (!int.TryParse(CountBox.Text, out int count) && CountBox.Text != null) errors.AppendLine("Количество на складе не в числовом формате");

        if (errors.Length > 0)
        {
            var message = MessageBoxManager.GetMessageBoxStandard("Уведомление", errors.ToString(),
                    MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await message.ShowAsync();
        }

        else if (_product == null)
        {
            var articul = Guid.NewGuid().ToString("N").ToUpper().Substring(26);
            var newProduct = new Product
            {
                ProductArticul = articul,
                ProductPrice = price,
                ProductActiveDiscount = activDiscount,
                ProductCount = count,
                ProductDescription = DescriptionBox.Text,
                NamecatId = context.NameCats.Where(x => x.NamecatName == NameCatCombo.SelectedItem.ToString()).Select(x => x.NamecatId).FirstOrDefault(),
                UnitId = context.Units.Where(x => x.UnitName == UnitCombo.SelectedItem.ToString()).Select(x => x.UnitId).FirstOrDefault(),
                ProviderId = context.Providers.Where(x => x.ProviderName == ProviderCombo.SelectedItem.ToString()).Select(x => x.ProviderId).FirstOrDefault(),
                ManufacturerId = context.Manufacturers.Where(x => x.ManufacturerName == ManufCombo.SelectedItem.ToString()).Select(x => x.ManufacturerId).FirstOrDefault(),
                CategoryId = context.Categories.Where(x => x.CategoryName == CategoryCombo.SelectedItem.ToString()).Select(x => x.CategoryId).FirstOrDefault(),
            };

            if (namePhoto != null) newProduct.ProducImage = namePhoto;

            context.Products.Add(newProduct);
            context.SaveChanges();

            AdminAndManagerWindow adminAndManager = new AdminAndManagerWindow(_user);
            adminAndManager.Show();
            Close();
        }
        else
        {
            _product.ProductPrice = price;
            _product.ProductActiveDiscount = activDiscount;
            _product.ProductCount = count;
            _product.ProductDescription = DescriptionBox.Text;
            _product.NamecatId = context.NameCats.Where(x => x.NamecatName == NameCatCombo.SelectedItem.ToString()).Select(x => x.NamecatId).FirstOrDefault();
            _product.UnitId = context.Units.Where(x => x.UnitName == UnitCombo.SelectedItem.ToString()).Select(x => x.UnitId).FirstOrDefault();
            _product.ProviderId = context.Providers.Where(x => x.ProviderName == ProviderCombo.SelectedItem.ToString()).Select(x => x.ProviderId).FirstOrDefault();
            _product.ManufacturerId = context.Manufacturers.Where(x => x.ManufacturerName == ManufCombo.SelectedItem.ToString()).Select(x => x.ManufacturerId).FirstOrDefault();
            _product.CategoryId = context.Categories.Where(x => x.CategoryName == CategoryCombo.SelectedItem.ToString()).Select(x => x.CategoryId).FirstOrDefault();
            _product.ProducImage = namePhoto;

            context.Products.Update(_product);
            context.SaveChanges();
            AdminAndManagerWindow adminAndManager = new AdminAndManagerWindow(_user);
            adminAndManager.Show();
            Close();
        }
    }

    private void Button_Click_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AdminAndManagerWindow adminAndManager = new AdminAndManagerWindow(_user);
        adminAndManager.Show();
        Close();
    }
}