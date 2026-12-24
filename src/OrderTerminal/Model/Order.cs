using System.Collections.Generic;

namespace OrderTerminal.Model
{
    /// <summary>Заказ службы «Городская Доставка» (модель, UML-схема, вариант 22).</summary>
    public class Order
    {
        /// <summary>Код получения — шесть цифр из СМС.</summary>
        public string Code { get; }

        /// <summary>Номер ячейки хранения в пункте выдачи.</summary>
        public int CellNumber { get; }

        /// <summary>Заказ выдан получателю.</summary>
        public bool IsIssued { get; set; }

        /// <summary>Имя получателя заказа (для отображения на экране).</summary>
        public string Recipient { get; }

        /// <summary>Состав заказа (позиции) для экрана получателя.</summary>
        public List<OrderItem> Items { get; } = new List<OrderItem>();

        public Order(string code, string recipient, int cellNumber, params OrderItem[] items)
        {
            Code = code;
            Recipient = recipient;
            CellNumber = cellNumber;
            IsIssued = false;
            Items.AddRange(items);
        }
    }
}
