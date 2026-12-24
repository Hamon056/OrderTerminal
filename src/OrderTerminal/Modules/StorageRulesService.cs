using System.IO;

namespace OrderTerminal.Modules
{
    /// <summary>
    /// Сервис текстовых документов (UML-схема, этап 6): возвращает тексты
    /// условий хранения заказов и инструкции получателя из папки help,
    /// лежащей рядом с программой. Относительный путь работает на любом
    /// компьютере; изменение текста не требует перекомпиляции.
    /// </summary>
    public class StorageRulesService
    {
        private readonly string helpFolder = "help"; // папка с документами

        /// <summary>Условия хранения заказов — обязательный текст варианта 22.</summary>
        public string GetStorageRules()
        {
            return LoadDocument("storage_rules.txt");
        }

        /// <summary>Инструкция получателя (второй документ этапа 6).</summary>
        public string GetInstruction()
        {
            return LoadDocument("instruction.txt");
        }

        /// <summary>Загрузка документа из папки help (переносы строк сохраняются).</summary>
        private string LoadDocument(string fileName)
        {
            string path = Path.Combine(helpFolder, fileName);
            return File.Exists(path)
                ? File.ReadAllText(path)
                : "Документ не найден: " + path;
        }
    }
}
