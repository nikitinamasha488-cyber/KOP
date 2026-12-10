using System.Windows.Forms;
using ComponentOrientedPlatform;

namespace ComplexOrdersComponent
{
    public class OrdersComplexComponent : IComponentContract
    {
        public string Id => "OrdersComplex";
        public string Title => "Заказы (сложный)";
        public string Category => "Справочники";

        public UserControl Control => new OrdersComplexControl();
    }
}