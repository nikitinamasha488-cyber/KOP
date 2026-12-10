using System;
using System.Windows.Forms;
using ComponentOrientedPlatform;
using WinFormsControlLibrary1;

namespace SimpleOrdersComponent
{
    public class OrdersSimpleComponent : IComponentContract
    {
        public string Id => "OrdersSimple";
        public string Title => "Справочник товаров";
        public string Category => "Справочники";

        public UserControl Control => new OrdersSimpleControl();
    }
}
