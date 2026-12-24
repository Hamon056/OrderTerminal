using System.IO;
using System.Media;

namespace OrderTerminal.Modules
{
    /// <summary>
    /// Модуль воспроизведения аудио (этап 7).
    /// Звуковые сигналы терминала лежат в папке media рядом с программой,
    /// пути относительные, поэтому проект работает на любом компьютере.
    /// Воспроизведение — асинхронное (Play): звук идёт в фоне и не блокирует
    /// интерфейс; PlaySync использовался бы, если нужно ждать конца звука.
    /// </summary>
    public class AudioNotifier
    {
        private readonly SoundPlayer beep;      // успешный ввод / выбор ячейки
        private readonly SoundPlayer error;    // ошибка: неверный код, не та ячейка
        private readonly SoundPlayer welcome;  // приветствие при запуске терминала
        private readonly SoundPlayer cellOpen; // «ячейка открыта» (вариант 22)

        public AudioNotifier()
        {
            beep = new SoundPlayer(Path.Combine("media", "beep.wav"));
            error = new SoundPlayer(Path.Combine("media", "error.wav"));
            welcome = new SoundPlayer(Path.Combine("media", "welcome.wav"));
            cellOpen = new SoundPlayer(Path.Combine("media", "cell_open.wav"));
        }

        /// <summary>Сигнал успешной операции (ввод кода, выбор ячейки).</summary>
        public void PlayBeep()
        {
            Play(beep);
        }

        /// <summary>Сигнал ошибки (неверный код, не та ячейка).</summary>
        public void PlayError()
        {
            Play(error);
        }

        /// <summary>Приветствие при запуске терминала.</summary>
        public void PlayWelcome()
        {
            Play(welcome);
        }

        /// <summary>Сообщение «ячейка открыта» — обязательное аудио варианта 22.</summary>
        public void PlayCellOpen()
        {
            Play(cellOpen);
        }

        // Безопасное воспроизведение: если файл недоступен, терминал
        // продолжает работать без звука, а не падает с ошибкой.
        private static void Play(SoundPlayer player)
        {
            try
            {
                player.Play();
            }
            catch
            {
                // Звук — вспомогательная функция терминала; молча продолжаем
            }
        }
    }
}
