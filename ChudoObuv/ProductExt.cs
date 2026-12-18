using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChudoObuv
{
    public partial class Product
    {
        public int TotalQuantity => StockProductItems.Sum(s => s.Quantity);
        public string QuantityText => TotalQuantity > 5 ? "Много" : "Мало";
        public bool IsLowStock => TotalQuantity <= 3;
        public bool HasDiscount
        {
            get
            {
                var startOfPrevMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);
                var endOfPrevMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddDays(-1);
                if (this.OrderItems == null) return true;
                bool hasOrdersInPrevMonth = this.OrderItems.Any(oi =>
                    oi.Order != null &&
                    oi.Order.DateOrder >= startOfPrevMonth &&
                    oi.Order.DateOrder <= endOfPrevMonth);

                return !hasOrdersInPrevMonth;
            }
        }
        public decimal FinalPrice => HasDiscount ? Price * 0.75m : Price;
    }
}