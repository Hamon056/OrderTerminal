namespace OrderTerminal.Model
{
    /// <summary>Позиция заказа: товар и количество.</summary>
    public class OrderItem
    {
        /// <summary>Наименование товара.</summary>
        public string Name { get; }

        /// <summary>Количество единиц товара.</summary>
        public int Quantity { get; }

        public OrderItem(string name, int quantity)
        {
            Name = name;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return Quantity == 1 ? Name : Name + " × " + Quantity;
        }
    }
}
