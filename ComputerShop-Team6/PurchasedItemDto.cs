using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerShop_Team6
{
    public class PurchasedItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Saleprice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => Saleprice * Quantity;
    }
}
