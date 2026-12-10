using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ComponentOrientedPlatform;

namespace OrdersReportComponent
{
    public class OrdersReportComponentClass : IComponentContract
    {
        public string Id => "OrdersReport";
        public string Title => "Заказы по товару";
        public string Category => "Отчеты";

        public UserControl Control => new OrdersReportControl();
    }
}
