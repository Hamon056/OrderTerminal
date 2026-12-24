using System.Collections.Generic;
using System.Linq;
using OrderTerminal.Model;

namespace OrderTerminal.Control
{
    /// <summary>
    /// Контроллер заказов (UML-схема): хранит список заказов и отвечает за
    /// проверку кода получения, поиск ячейки заказа и подтверждение выдачи.
    /// Бизнес-логика вынесена из обработчиков формы (этап 2 методических указаний).
    /// </summary>
    public class OrderController
    {
        private readonly List<Order> orders = new List<Order>(); // список заказов

        public OrderController()
        {
            // Демонстрационная база заказов, ожидающих получения
            orders.Add(new Order("123456", "Иванова Анна", 3,
                new OrderItem("Пуховик женский", 1),
                new OrderItem("Кроссовки", 1)));
            orders.Add(new Order("246810", "Петров Игорь", 7,
                new OrderItem("Наушники беспроводные", 1)));
            orders.Add(new Order("135790", "Сидорова Мария", 11,
                new OrderItem("Корм для кошек", 2),
                new OrderItem("Книга «Программирование на C#»", 1)));
        }

        /// <summary>Список заказов, ожидающих получения (для синхронизации ячеек).</summary>
        public List<Order> GetActiveOrders()
        {
            return orders.Where(o => !o.IsIssued).ToList();
        }

        /// <summary>Поиск заказа по коду (null, если код неверный или заказ выдан).</summary>
        public Order FindOrder(string code)
        {
            return orders.FirstOrDefault(o => o.Code == code && !o.IsIssued);
        }

        /// <summary>Проверить код получения: есть ли заказ с таким кодом.</summary>
        public bool CheckCode(string code)
        {
            return FindOrder(code) != null;
        }

        /// <summary>Найти номер ячейки по коду получения (0, если код неверный).</summary>
        public int GetOrderCell(string code)
        {
            Order order = FindOrder(code);
            return order != null ? order.CellNumber : 0;
        }

        /// <summary>Подтвердить выдачу заказа по коду (обновление статуса заказа).</summary>
        public bool ConfirmPickup(string code)
        {
            Order order = FindOrder(code);
            if (order == null)
            {
                return false;
            }
            order.IsIssued = true;
            return true;
        }

        /// <summary>
        /// Регистрация заказа, сданного курьером: новый код занимает ячейку.
        /// </summary>
        public bool RegisterOrder(string code, int cellNumber)
        {
            if (code == null || code.Length != 6 || cellNumber < 1)
            {
                return false;
            }
            if (FindOrder(code) != null)
            {
                return false; // код уже ожидает получения
            }
            orders.Add(new Order(code, "Получатель по коду " + code, cellNumber));
            return true;
        }
    }
}
