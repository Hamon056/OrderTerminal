using System.Collections.Generic;
using System.Linq;
using OrderTerminal.Model;

namespace OrderTerminal.Control
{
    /// <summary>
    /// Контроллер ячеек (UML-схема): хранит ячейки постамата, открывает и
    /// закрывает их, сообщает состояние ячейки и подсвечивает нужную ячейку.
    /// </summary>
    public class CellController
    {
        private readonly List<Cell> cells = new List<Cell>(); // список ячеек

        /// <summary>Номер подсвеченной ячейки (0 — подсветки нет).</summary>
        public int HighlightedNumber { get; private set; }

        public CellController()
        {
            // Постамат пункта выдачи: 12 ячеек
            for (int i = 1; i <= 12; i++)
            {
                cells.Add(new Cell(i));
            }
            HighlightedNumber = 0;
        }

        /// <summary>Все ячейки постамата (для схемы на экране).</summary>
        public IReadOnlyList<Cell> Cells => cells;

        /// <summary>Узнать состояние ячейки по номеру (null, если номера нет).</summary>
        public Cell GetCellStatus(int number)
        {
            return cells.FirstOrDefault(c => c.Number == number);
        }

        /// <summary>Открыть указанную ячейку.</summary>
        public void OpenCell(int number)
        {
            Cell cell = GetCellStatus(number);
            if (cell != null)
            {
                cell.Open();
            }
        }

        /// <summary>Закрыть указанную ячейку.</summary>
        public void CloseCell(int number)
        {
            Cell cell = GetCellStatus(number);
            if (cell != null)
            {
                cell.Close();
            }
        }

        /// <summary>Подсветить нужную ячейку (для получателя).</summary>
        public void HighlightCell(int number)
        {
            HighlightedNumber = number;
        }

        /// <summary>Снять подсветку ячейки.</summary>
        public void ClearHighlight()
        {
            HighlightedNumber = 0;
        }

        /// <summary>Занять ячейку (в неё положили заказ).</summary>
        public void OccupyCell(int number)
        {
            Cell cell = GetCellStatus(number);
            if (cell != null)
            {
                cell.IsOccupied = true;
            }
        }

        /// <summary>Освободить ячейку (заказ забрали).</summary>
        public void ReleaseCell(int number)
        {
            Cell cell = GetCellStatus(number);
            if (cell != null)
            {
                cell.IsOccupied = false;
            }
        }

        /// <summary>Информация о ячейке для оператора ПВЗ.</summary>
        public string GetCellInfo(int number)
        {
            Cell cell = GetCellStatus(number);
            if (cell == null)
            {
                return "Ячейка не найдена.";
            }
            if (cell.IsOpen)
            {
                return "ячейка № " + cell.Number + " открыта.";
            }
            return cell.IsOccupied
                ? "ячейка № " + cell.Number + " занята."
                : "ячейка № " + cell.Number + " свободна.";
        }

        /// <summary>Сводка занятости пункта выдачи.</summary>
        public string GetOccupancy()
        {
            int busy = cells.Count(c => c.IsOccupied);
            return "Занято ячеек: " + busy + " из " + cells.Count + ".";
        }
    }
}
