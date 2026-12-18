using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuv
{
    public partial class OrderItem
    {
        public decimal TotalItemPrice => Price * Quantity;
    }
}
