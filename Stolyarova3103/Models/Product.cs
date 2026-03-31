using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace Stolyarova3103.Models;

public partial class Product
{
    public string ProductArticul { get; set; } = null!;

    public double ProductPrice { get; set; }

    public int ProductActiveDiscount { get; set; }

    public int ProductCount { get; set; }

    public string ProductDescription { get; set; } = null!;

    public string? ProducImage { get; set; } = null!;

    public Bitmap ProductImagesWithDef
    {
        get
        {
            if (ProducImage != null && ProducImage != "") return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/images/" + ProducImage);
            else return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/images/picture.png");
        }
    }

    public string Color
    {
        get
        {
            if (ProductActiveDiscount > 14) return "#2E8B57";
            else if (ProductCount == 0) return "#1E90FF";
            else return null;
        }
    }

    public int NamecatId { get; set; }

    public int UnitId { get; set; }

    public int ProviderId { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual NameCat Namecat { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Provider Provider { get; set; } = null!;

    public virtual Unit Unit { get; set; } = null!;
}
