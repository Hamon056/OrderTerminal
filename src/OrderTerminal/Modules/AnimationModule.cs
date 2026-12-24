using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using OrderTerminal.Model;

namespace OrderTerminal.Modules
{
    /// <summary>
    /// Модуль анимации (этап 5, вариант 22).
    /// Анимация 1 — мигающая подсветка ячейки на схеме ПВЗ (таймер tmrHighlight):
    /// обязательная анимация варианта 22 «подсветка ячейки на схеме».
    /// Анимация 2 — «открытие дверцы» ячейки: прямоугольник-дверца движется
    /// вправо по таймеру tmrDoor (движение элемента по форме).
    /// Оба таймера останавливаются, когда операция завершена, —
    /// постоянно работающий таймер считается ошибкой.
    /// </summary>
    public class AnimationModule
    {
        // Цвета ячеек схемы — единая цветовая схема терминала (этап 1.2)
        private static readonly Brush FreeBrush =
            new SolidColorBrush(Color.FromRgb(0xE2, 0xE8, 0xF0));   // свободна
        private static readonly Brush OccupiedBrush =
            new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8));  // занята
        private static readonly Brush HighlightBrush =
            new SolidColorBrush(Color.FromRgb(0xF9, 0x73, 0x16)); // подсветка (оранжевая)
        private static readonly Brush OpenBrush =
            new SolidColorBrush(Color.FromRgb(0x22, 0xC5, 0x5E));  // открыта (зелёная)

        private readonly DispatcherTimer tmrHighlight = new DispatcherTimer(); // мигание подсветки
        private readonly DispatcherTimer tmrDoor = new DispatcherTimer();       // движение дверцы

        private readonly Rectangle door; // дверца в окне выдачи (этап 5)
        private Button highlightedCell;   // ячейка на схеме, которую подсвечиваем
        private bool lit;                 // фаза мигания: подсвечена / не подсвечена

        /// <summary>Сообщает форме, что дверца открылась полностью.</summary>
        public event EventHandler DoorOpened;

        public AnimationModule(Rectangle door)
        {
            this.door = door;

            tmrHighlight.Interval = TimeSpan.FromMilliseconds(400); // ~2,5 мигания в секунду
            tmrHighlight.Tick += tmrHighlight_Tick;                  // связывание (этап 4)

            tmrDoor.Interval = TimeSpan.FromMilliseconds(100);       // не менее 100 мс (этап 5)
            tmrDoor.Tick += tmrDoor_Tick;                            // связывание (этап 4)
        }

        /// <summary>Цвет ячейки схемы по её состоянию (используется формой).</summary>
        public static Brush BrushForCell(Cell cell)
        {
            if (cell.IsOpen)
            {
                return OpenBrush;
            }
            return cell.IsOccupied ? OccupiedBrush : FreeBrush;
        }

        /// <summary>Начать мигающую подсветку ячейки на схеме (вариант 22).</summary>
        public void StartHighlight(Button cell)
        {
            highlightedCell = cell;
            lit = true;
            cell.Background = HighlightBrush;
            tmrHighlight.Start();
        }

        /// <summary>Остановить подсветку — операция завершена или отменена.</summary>
        public void StopHighlight()
        {
            tmrHighlight.Stop();
            highlightedCell = null;
        }

        /// <summary>Начать анимацию открытия дверцы (движение элемента по форме).</summary>
        public void OpenDoor()
        {
            tmrDoor.Start();
        }

        /// <summary>Вернуть дверцу в закрытое положение.</summary>
        public void ResetDoor()
        {
            tmrDoor.Stop();
            ((TranslateTransform)door.RenderTransform).X = 0;
        }

        // Мигание: цвет подсвеченной ячейки чередуется каждый тик таймера
        private void tmrHighlight_Tick(object sender, EventArgs e)
        {
            if (highlightedCell == null)
            {
                tmrHighlight.Stop(); // подсвечивать нечего — таймер остановлен
                return;
            }
            lit = !lit;
            highlightedCell.Background = lit ? HighlightBrush : OccupiedBrush;
        }

        // Движение дверцы: каждый тик сдвигает дверцу на один шаг вправо
        private void tmrDoor_Tick(object sender, EventArgs e)
        {
            TranslateTransform shift = (TranslateTransform)door.RenderTransform;
            shift.X += 30; // шаг движения, пикселей

            if (shift.X >= door.ActualWidth) // дверца вышла из ячейки полностью
            {
                tmrDoor.Stop();                    // анимация завершена — таймер остановлен
                DoorOpened?.Invoke(this, EventArgs.Empty); // сообщаем форме
            }
        }
    }
}
