using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersData
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        public string SelectedProduct { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}