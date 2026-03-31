using System;
using System.Collections.Generic;

namespace Stolyarova3103.Models;

public partial class OrderProduct
{
    public int OrderId { get; set; }

    public string ProductArticul { get; set; } = null!;

    public int OrderProductCount { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product ProductArticulNavigation { get; set; } = null!;
}
