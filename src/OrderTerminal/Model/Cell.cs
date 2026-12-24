namespace OrderTerminal.Model
{
    /// <summary>Ячейка постамата пункта выдачи (модель, UML-схема).</summary>
    public class Cell
    {
        /// <summary>Номер ячейки (1–12).</summary>
        public int Number { get; }

        /// <summary>Дверца ячейки открыта.</summary>
        public bool IsOpen { get; private set; }

        /// <summary>В ячейке лежит заказ (ячейка занята).</summary>
        public bool IsOccupied { get; set; }

        public Cell(int number)
        {
            Number = number;
            IsOpen = false;
            IsOccupied = false;
        }

        /// <summary>Открыть дверцу ячейки.</summary>
        public void Open()
        {
            IsOpen = true;
        }

        /// <summary>Закрыть дверцу ячейки.</summary>
        public void Close()
        {
            IsOpen = false;
        }
    }
}
