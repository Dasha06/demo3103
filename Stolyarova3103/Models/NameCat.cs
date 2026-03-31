using System;
using System.Collections.Generic;

namespace Stolyarova3103.Models;

public partial class NameCat
{
    public int NamecatId { get; set; }

    public string NamecatName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
