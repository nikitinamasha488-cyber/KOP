using System.Collections.Generic;
using System.Linq;

namespace OrdersData
{
    public static class OrdersRepository
    {
        private static readonly List<Order> _orders = new()
        {
            new Order
            {
                Id = 1,
                CustomerName = "Иванов Иван",
                Photo = "",
                SelectedProduct = "Ноутбук",
                Email = "ivanov@mail.ru"
            },
            new Order
            {
                Id = 2,
                CustomerName = "Петрова Мария",
                Photo = "",
                SelectedProduct = "Смартфон",
                Email = "petrova@mail.ru"
            },
            new Order
            {
                Id = 3,
                CustomerName = "Сидоров Пётр",
                Photo = "",
                SelectedProduct = "Наушники",
                Email = "sidorov@mail.ru"
            }
        };

        private static int _nextId = 4;

        public static List<Order> GetAll() => _orders.ToList();

        public static Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

        public static void Add(Order order)
        {
            order.Id = _nextId++;
            _orders.Add(order);
        }

        public static void Update(Order order)
        {
            var existing = GetById(order.Id);
            if (existing == null) return;

            existing.CustomerName = order.CustomerName;
            existing.Photo = order.Photo;
            existing.SelectedProduct = order.SelectedProduct;
            existing.Email = order.Email;
        }

        public static void Delete(int id)
        {
            var order = GetById(id);
            if (order != null)
                _orders.Remove(order);
        }
    }
}