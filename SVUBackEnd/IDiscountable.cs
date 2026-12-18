using System;
using System.Collections.Generic;
using System.Text;

namespace SVUBackEnd
{
    public interface IDiscountable
    {
        decimal ApplyDiscount(decimal percentage);

    }
}
