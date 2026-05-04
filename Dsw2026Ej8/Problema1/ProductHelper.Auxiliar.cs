using System;
using System.Collections.Generic;
using System.Text;

public partial class ProductHelper
{
    private string FormatearPrecio(decimal precio)
    {
        return precio.ToString("C");
    }
}
