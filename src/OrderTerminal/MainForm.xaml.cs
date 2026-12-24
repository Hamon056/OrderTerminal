using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using OrderTerminal.Control;
using OrderTerminal.Model;
using OrderTerminal.Modules;

namespace OrderTerminal
{
    /// <summary>
    /// Главная форма терминала выдачи заказов «Городская Доставка» (вариант 22).
    /// Четыре экрана: главное меню, режим получателя, режим курьера,
    /// просмотр документов. Методы формы — по UML-схеме: ShowMainMenu,
    /// OpenRecipientMode, OpenCourierMode, ShowStorageRules, UpdateCellDisplay.
    /// Интерфейс — этап 1.2, обработчики — этап 2, клавиатура — этап 3,
    /// связывание — этап 4, анимация — этап 5, документы — этап 6, аудио — этап 7.
    /// </summary>
    public partial class MainForm : Window
    {
        // Контроллеры (UML-схема: MainForm использует OrderController и CellController)
        private readonly OrderController orderController = new OrderController();
        private readonly CellController cellController = new CellController();

        // Модули терминала
        private readonly StorageRulesService rulesService = new StorageRulesService(); // этап 6
        private readonly AudioNotifier audio = new AudioNotifier();                    // этап 7
        private readonly AnimationModule animationR;  // анимация экрана получателя (этап 5)
        private readonly AnimationModule animationC;  // анимация экрана курьера (этап 5)

        // Состояние экрана получателя
        private Order currentOrder;  // заказ, найденный по коду
        private bool pickingCell;    // идёт выбор ячейки на схеме
        private int openedCellR;      // открытая ячейка получателя (0 — нет)

        // Состояние экрана курьера
        private int chosenCellC;     // выбранная ячейка курьера (0 — нет)

        // Экран, с которого открыт документ (для возврата по Esc)
        private Grid prevPanel;

        public MainForm()
        {
            InitializeComponent();
            animationR = new AnimationModule(rectDoorR);
            animationC = new AnimationModule(rectDoorC);

            // Схемы пункта выдачи: 12 ячеек-кнопок на каждом экране (этап 1.2)
            BuildScheme(picSchemeR, schemeRCell_Click, schemeRCell_MouseRightButtonUp);
            BuildScheme(picSchemeC, schemeCCell_Click, null);
            SyncCells();        // заказы, ожидающие получения, занимают ячейки
            UpdateCellDisplay();

            // Этап 4 — связывание обработчиков с элементами интерфейса.
            // Подписка выполняется оператором += программно (в конструкторе формы).
            PreviewKeyDown += MainForm_PreviewKeyDown;              // клавиатура (этап 3)
            Loaded += MainForm_Loaded;                               // загрузка формы
            // главное меню
            btnRecipient.Click += btnRecipient_Click;                // режим получателя
            btnCourierMenu.Click += btnCourierMenu_Click;            // режим курьера
            btnRulesMenu.Click += btnRulesMenu_Click;                // условия хранения
            btnExit.Click += btnExit_Click;                          // завершение работы
            // экран получателя
            tbCode.PreviewTextInput += code_PreviewTextInput;       // только цифры
            btnFind.Click += btnFind_Click;                          // найти заказ
            btnConfirmPickup.Click += btnConfirmPickup_Click;        // подтвердить выдачу
            btnCancelR.Click += btnCancelR_Click;                   // отмена
            btnHelp.Click += btnHelp_Click;                          // инструкция
            btnMenuR.Click += btnMenuR_Click;                         // главное меню
            animationR.DoorOpened += animationR_DoorOpened;         // дверца открылась
            // экран курьера
            tbCourierCode.PreviewTextInput += code_PreviewTextInput; // только цифры
            btnPlace.Click += btnPlace_Click;                        // разместить заказ
            btnCancelC.Click += btnCancelC_Click;                     // отмена
            btnMenuC.Click += btnMenuC_Click;                         // главное меню
            animationC.DoorOpened += animationC_DoorOpened;          // дверца открылась
            // экран документов
            btnMenuD.Click += btnMenuD_Click;                         // назад
        }

        // Загрузка формы: приветственное аудио (этап 7)
        private void MainForm_Loaded(object sender, RoutedEventArgs e)
        {
            audio.PlayWelcome();
        }

        // ---------------------------------------------------------------------
        // Переключение экранов — методы по UML-схеме MainForm.
        // ---------------------------------------------------------------------

        /// <summary>Показать главное меню (выбор режима работы).</summary>
        public void ShowMainMenu()
        {
            ResetOperations();
            SwitchPanel(menuPanel, "Главное меню");
        }

        /// <summary>Открыть режим получателя (ввод кода и выдача заказа).</summary>
        public void OpenRecipientMode()
        {
            ResetOperations();
            SwitchPanel(recipientPanel, "Режим получателя");
            SetStatus("Введите код получения из СМС и нажмите «Найти заказ» (Enter).");
            tbCode.Focus();
        }

        /// <summary>Открыть режим курьера (сдача заказа в ячейку).</summary>
        public void OpenCourierMode()
        {
            ResetOperations();
            SwitchPanel(courierPanel, "Режим курьера");
            SetStatus("Выберите свободную ячейку на схеме и введите код заказа.");
            tbCourierCode.Focus();
        }

        /// <summary>Показать условия хранения заказов (документ этапа 6).</summary>
        public void ShowStorageRules()
        {
            ShowDocument(rulesService.GetStorageRules(), "Условия хранения заказов");
        }

        /// <summary>Показать инструкцию получателя (второй документ этапа 6).</summary>
        public void ShowInstruction()
        {
            ShowDocument(rulesService.GetInstruction(), "Инструкция получателя");
        }

        /// <summary>Обновить отображение ячеек на схемах и занятость в меню.</summary>
        public void UpdateCellDisplay()
        {
            foreach (Button button in picSchemeR.Children.OfType<Button>())
            {
                button.Background = AnimationModule.BrushForCell((Cell)button.Tag);
            }
            foreach (Button button in picSchemeC.Children.OfType<Button>())
            {
                button.Background = AnimationModule.BrushForCell((Cell)button.Tag);
            }
            lblOccupancyMenu.Text = "Занятость пункта выдачи: " + cellController.GetOccupancy();
        }

        // Показ одного экрана; текущий режим — в шапке
        private void SwitchPanel(Grid panel, string modeTitle)
        {
            menuPanel.Visibility = Visibility.Collapsed;
            recipientPanel.Visibility = Visibility.Collapsed;
            courierPanel.Visibility = Visibility.Collapsed;
            rulesPanel.Visibility = Visibility.Collapsed;
            panel.Visibility = Visibility.Visible;
            lblMode.Text = modeTitle;
        }

        // Текущий видимый экран-режим (кроме экрана документов)
        private Grid CurrentPanel()
        {
            if (recipientPanel.Visibility == Visibility.Visible) return recipientPanel;
            if (courierPanel.Visibility == Visibility.Visible) return courierPanel;
            return menuPanel;
        }

        // Возврат с экрана документов на предыдущий экран
        private void BackFromRules()
        {
            Grid back = prevPanel ?? menuPanel;
            prevPanel = null;
            if (back == recipientPanel)
            {
                SwitchPanel(recipientPanel, "Режим получателя");
                SetStatus("Введите код получения из СМС и нажмите «Найти заказ» (Enter).");
            }
            else if (back == courierPanel)
            {
                SwitchPanel(courierPanel, "Режим курьера");
                SetStatus("Выберите свободную ячейку на схеме и введите код заказа.");
            }
            else
            {
                SwitchPanel(menuPanel, "Главное меню");
                SetStatus("Выберите режим работы терминала.");
            }
        }

        // Полный сброс текущих операций при смене экрана
        private void ResetOperations()
        {
            CancelRecipient();
            CancelCourier();
        }

        // ---------------------------------------------------------------------
        // Этап 3 — обработчики событий клавиатуры: Enter, Delete, F1, Escape.
        // ---------------------------------------------------------------------
        private void MainForm_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter: // подтверждение: найти заказ / открыть ячейку / разместить
                    if (recipientPanel.Visibility == Visibility.Visible)
                    {
                        if (openedCellR > 0)
                        {
                            ConfirmPickupAndClose();
                        }
                        else if (pickingCell)
                        {
                            OpenCurrentCell();
                        }
                        else
                        {
                            FindOrder();
                        }
                        e.Handled = true;
                    }
                    else if (courierPanel.Visibility == Visibility.Visible)
                    {
                        PlaceOrder();
                        e.Handled = true;
                    }
                    break;

                case Key.Delete: // отмена операции и очистка ввода
                    if (recipientPanel.Visibility == Visibility.Visible)
                    {
                        CancelRecipient();
                        SetStatus("Ввод отменён. Введите код получения из СМС.");
                        tbCode.Focus();
                        e.Handled = true;
                    }
                    else if (courierPanel.Visibility == Visibility.Visible)
                    {
                        CancelCourier();
                        SetStatus("Выбор отменён. Выберите свободную ячейку на схеме.");
                        tbCourierCode.Focus();
                        e.Handled = true;
                    }
                    break;

                case Key.F1: // условия хранения (этап 6); повторное нажатие закрывает
                    if (rulesPanel.Visibility == Visibility.Visible)
                    {
                        BackFromRules();
                    }
                    else
                    {
                        prevPanel = CurrentPanel();
                        ShowStorageRules();
                    }
                    e.Handled = true;
                    break;

                case Key.Escape: // назад: закрыть документ, отменить операцию, меню
                    if (rulesPanel.Visibility == Visibility.Visible)
                    {
                        BackFromRules();
                    }
                    else if (recipientPanel.Visibility == Visibility.Visible)
                    {
                        if (pickingCell || openedCellR > 0)
                        {
                            CancelRecipient();
                            SetStatus("Операция отменена. Введите код получения из СМС.");
                        }
                        else
                        {
                            ShowMainMenu();
                            SetStatus("Выберите режим работы терминала.");
                        }
                    }
                    else if (courierPanel.Visibility == Visibility.Visible)
                    {
                        if (chosenCellC > 0)
                        {
                            CancelCourier();
                            SetStatus("Выбор отменён. Выберите свободную ячейку на схеме.");
                        }
                        else
                        {
                            ShowMainMenu();
                            SetStatus("Выберите режим работы терминала.");
                        }
                    }
                    e.Handled = true;
                    break;
            }
        }

        // В поля кода разрешён ввод только цифр (проверка посимвольного ввода)
        private void code_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true; // символ не цифра — ввод отклонён
                    return;
                }
            }
        }

        // ---------------------------------------------------------------------
        // Главное меню — обработчики кнопок.
        // ---------------------------------------------------------------------

        private void btnRecipient_Click(object sender, RoutedEventArgs e)
        {
            audio.PlayBeep();
            OpenRecipientMode();
        }

        private void btnCourierMenu_Click(object sender, RoutedEventArgs e)
        {
            audio.PlayBeep();
            OpenCourierMode();
        }

        private void btnRulesMenu_Click(object sender, RoutedEventArgs e)
        {
            audio.PlayBeep();
            prevPanel = menuPanel;
            ShowStorageRules();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close(); // завершение работы терминала
        }

        // ---------------------------------------------------------------------
        // Экран получателя: поиск заказа, подсветка и открытие ячейки,
        // подтверждение выдачи (этап 2 — логика предметной области).
        // ---------------------------------------------------------------------

        private void btnFind_Click(object sender, RoutedEventArgs e)
        {
            FindOrder();
            tbCode.Focus();
        }

        // Ввод кода получения: проверка кода и подсветка ячейки на схеме
        private void FindOrder()
        {
            string code = tbCode.Text.Trim();
            if (code.Length != 6)
            {
                audio.PlayError();
                SetStatus("Код состоит из 6 цифр. Повторите ввод.");
                return;
            }

            if (!orderController.CheckCode(code)) // UML: проверка кода
            {
                audio.PlayError();
                CancelRecipient();
                SetStatus("Неверный код. Проверьте цифры из СМС и повторите ввод.");
                return;
            }

            CancelRecipient(); // сброс прошлой операции, если была
            currentOrder = orderController.FindOrder(code);
            pickingCell = true;
            audio.PlayBeep();

            // Состав заказа — в список
            lbOrders.Items.Clear();
            lbOrders.Items.Add("Получатель: " + currentOrder.Recipient);
            foreach (OrderItem item in currentOrder.Items)
            {
                lbOrders.Items.Add(item);
            }
            lbOrders.Items.Add("Ячейка хранения: № " + currentOrder.CellNumber);

            // Поиск ячейки и её подсветка (UML + блок-схема, этап 5)
            int cellNumber = orderController.GetOrderCell(code);
            cellController.HighlightCell(cellNumber);
            UpdateCellDisplay();
            animationR.StartHighlight(GetSchemeButton(picSchemeR, cellNumber));

            lblDoorR.Text = "Ячейка № " + cellNumber;
            SetStatus("Заказ найден. Выберите подсвеченную ячейку № " +
                      cellNumber + " — клик по ней или Enter.");
            tbCode.Clear();
        }

        // Открытие ячейки получателя: анимация дверцы + аудио «ячейка открыта»
        private void OpenCurrentCell()
        {
            pickingCell = false;
            int cellNumber = currentOrder.CellNumber;

            cellController.ClearHighlight();
            animationR.StopHighlight();
            cellController.OpenCell(cellNumber);  // UML: открыть ячейку
            openedCellR = cellNumber;
            UpdateCellDisplay();

            audio.PlayCellOpen();                  // «ячейка открыта» (вариант 22)
            lblDoorR.Text = "Ячейка № " + cellNumber + " открывается…";
            animationR.OpenDoor();                 // движение дверцы (этап 5)

            btnConfirmPickup.IsEnabled = true;
            SetStatus("Ячейка № " + cellNumber +
                      " открыта. Заберите заказ и нажмите «Подтвердить выдачу» (Enter).");
        }

        private void btnConfirmPickup_Click(object sender, RoutedEventArgs e)
        {
            ConfirmPickupAndClose();
        }

        // Подтверждение выдачи: обновление статуса заказа и закрытие ячейки
        private void ConfirmPickupAndClose()
        {
            if (currentOrder == null || openedCellR == 0)
            {
                return;
            }

            orderController.ConfirmPickup(currentOrder.Code); // UML: подтвердить выдачу
            cellController.CloseCell(openedCellR);            // UML: закрыть ячейку
            cellController.ReleaseCell(openedCellR);          // ячейка освобождена
            openedCellR = 0;
            btnConfirmPickup.IsEnabled = false;
            animationR.ResetDoor();
            lblDoorR.Text = "Закрыто";
            lbOrders.Items.Clear();
            tbCode.Clear();
            currentOrder = null;
            UpdateCellDisplay();

            audio.PlayBeep();
            ShowMainMenu();
            SetStatus("Заказ успешно выдан. Выберите режим работы терминала.");
        }

        private void btnCancelR_Click(object sender, RoutedEventArgs e)
        {
            CancelRecipient();
            SetStatus("Операция отменена. Введите код получения из СМС.");
            tbCode.Focus();
        }

        private void btnHelp_Click(object sender, RoutedEventArgs e)
        {
            prevPanel = recipientPanel;
            ShowInstruction(); // документ 2 (этап 6)
        }

        private void btnMenuR_Click(object sender, RoutedEventArgs e)
        {
            ShowMainMenu();
            SetStatus("Выберите режим работы терминала.");
        }

        // Отмена операции получателя (дверца закрывается, заказ остаётся в ячейке)
        private void CancelRecipient()
        {
            if (pickingCell)
            {
                cellController.ClearHighlight();
                animationR.StopHighlight();
            }
            if (openedCellR > 0)
            {
                cellController.CloseCell(openedCellR);
                animationR.ResetDoor();
                lblDoorR.Text = "Закрыто";
                btnConfirmPickup.IsEnabled = false;
            }
            pickingCell = false;
            currentOrder = null;
            openedCellR = 0;
            lbOrders.Items.Clear();
            tbCode.Clear();
            UpdateCellDisplay();
        }

        // ---------------------------------------------------------------------
        // Экран курьера: выбор ячейки и размещение заказа.
        // ---------------------------------------------------------------------

        private void btnPlace_Click(object sender, RoutedEventArgs e)
        {
            PlaceOrder();
        }

        // Размещение заказа: регистрация, закрытие ячейки, обновление состояния
        private void PlaceOrder()
        {
            if (chosenCellC == 0)
            {
                audio.PlayError();
                SetStatus("Сначала выберите свободную ячейку на схеме.");
                return;
            }

            string code = tbCourierCode.Text.Trim();
            if (code.Length != 6)
            {
                audio.PlayError();
                SetStatus("Код заказа состоит из 6 цифр. Повторите ввод.");
                return;
            }

            if (!orderController.RegisterOrder(code, chosenCellC))
            {
                audio.PlayError();
                SetStatus("Этот код уже ожидает получения. Введите другой код заказа.");
                return;
            }

            cellController.OccupyCell(chosenCellC); // ячейка занята заказом
            cellController.CloseCell(chosenCellC);  // UML: закрыть ячейку
            int placed = chosenCellC;
            chosenCellC = 0;
            btnPlace.IsEnabled = false;
            tbCourierCode.Clear();
            animationC.ResetDoor();
            lblDoorC.Text = "Закрыто";
            lblChosenCell.Text = "Не выбрана";
            UpdateCellDisplay();

            audio.PlayBeep();
            ShowMainMenu();
            SetStatus("Заказ " + code + " размещён в ячейке № " + placed +
                      ". Выберите режим работы терминала.");
        }

        private void btnCancelC_Click(object sender, RoutedEventArgs e)
        {
            CancelCourier();
            SetStatus("Выбор отменён. Выберите свободную ячейку на схеме.");
            tbCourierCode.Focus();
        }

        private void btnMenuC_Click(object sender, RoutedEventArgs e)
        {
            ShowMainMenu();
            SetStatus("Выберите режим работы терминала.");
        }

        // Отмена выбора курьера: ячейка закрывается и освобождается
        private void CancelCourier()
        {
            if (chosenCellC > 0)
            {
                cellController.CloseCell(chosenCellC);
                cellController.ReleaseCell(chosenCellC);
                animationC.ResetDoor();
                lblDoorC.Text = "Закрыто";
                lblChosenCell.Text = "Не выбрана";
                chosenCellC = 0;
                btnPlace.IsEnabled = false;
            }
            tbCourierCode.Clear();
            UpdateCellDisplay();
        }

        // ---------------------------------------------------------------------
        // Схема пункта выдачи: построение и обработчики ячеек.
        // ---------------------------------------------------------------------

        // Построение схемы: 12 ячеек-кнопок с номерами
        private void BuildScheme(UniformGrid scheme, RoutedEventHandler click,
                                  MouseButtonEventHandler rightClick)
        {
            foreach (Cell cell in cellController.Cells)
            {
                var panel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                panel.Children.Add(new TextBlock
                {
                    Text = cell.Number.ToString(),
                    FontSize = 26,
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center
                });

                var button = new Button
                {
                    Tag = cell,
                    Content = panel,
                    Margin = new Thickness(6),
                    FontSize = 20,
                    Cursor = Cursors.Hand,
                    Background = AnimationModule.BrushForCell(cell)
                };

                // Этап 4 — связывание обработчиков ячеек схемы
                button.Click += click;
                if (rightClick != null)
                {
                    button.MouseRightButtonUp += rightClick; // служебные действия оператора
                }
                scheme.Children.Add(button);
            }
        }

        // Поиск кнопки ячейки на схеме по номеру
        private Button GetSchemeButton(UniformGrid scheme, int cellNumber)
        {
            return scheme.Children.OfType<Button>()
                .First(b => ((Cell)b.Tag).Number == cellNumber);
        }

        // Клик по ячейке на экране получателя: выбор ячейки или информация оператору
        private void schemeRCell_Click(object sender, RoutedEventArgs e)
        {
            var cell = (Cell)((Button)sender).Tag;

            if (pickingCell && currentOrder != null)
            {
                if (cell.Number == currentOrder.CellNumber)
                {
                    OpenCurrentCell(); // выбор ячейки получателем
                }
                else
                {
                    audio.PlayError();
                    SetStatus("Это не ваша ячейка. Ваш заказ — в ячейке № " +
                              currentOrder.CellNumber + ".");
                }
            }
            else
            {
                // Роль оператора ПВЗ: просмотр статуса ячейки
                audio.PlayBeep();
                SetStatus("Оператор: " + cellController.GetCellInfo(cell.Number));
            }
            tbCode.Focus();
        }

        // Правый клик по ячейке — оператор открывает/закрывает ячейку вручную
        private void schemeRCell_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            var cell = (Cell)((Button)sender).Tag;
            if (cell.IsOpen)
            {
                cellController.CloseCell(cell.Number);
                audio.PlayBeep();
                SetStatus("Оператор: ячейка № " + cell.Number + " закрыта.");
            }
            else
            {
                cellController.OpenCell(cell.Number);
                audio.PlayCellOpen();
                SetStatus("Оператор: ячейка № " + cell.Number + " открыта принудительно.");
            }
            UpdateCellDisplay();
            e.Handled = true;
        }

        // Клик по ячейке на экране курьера: выбор свободной ячейки
        private void schemeCCell_Click(object sender, RoutedEventArgs e)
        {
            var cell = (Cell)((Button)sender).Tag;

            if (chosenCellC == cell.Number)
            {
                return; // ячейка уже выбрана
            }
            if (cell.IsOccupied)
            {
                // Блок-схема: ячейка занята — возврат к выбору
                audio.PlayError();
                SetStatus("Ячейка № " + cell.Number + " занята. Выберите свободную (серую) ячейку.");
                return;
            }
            if (cell.IsOpen)
            {
                audio.PlayError();
                SetStatus("Ячейка № " + cell.Number + " открыта. Выберите другую.");
                return;
            }

            if (chosenCellC > 0) // предыдущую выбранную — закрыть и освободить
            {
                cellController.CloseCell(chosenCellC);
                cellController.ReleaseCell(chosenCellC);
                animationC.ResetDoor();
            }

            chosenCellC = cell.Number;
            cellController.OpenCell(cell.Number); // открытие ячейки
            UpdateCellDisplay();

            audio.PlayCellOpen();
            lblChosenCell.Text = "Ячейка № " + cell.Number;
            lblDoorC.Text = "Ячейка № " + cell.Number + " открывается…";
            animationC.OpenDoor(); // движение дверцы (этап 5)
            btnPlace.IsEnabled = true;
            SetStatus("Ячейка № " + cell.Number +
                      " открыта. Введите код заказа (6 цифр) и нажмите «Разместить» (Enter).");
            tbCourierCode.Focus();
        }

        // ---------------------------------------------------------------------
        // Этап 6 — экран просмотра текстовых документов.
        // ---------------------------------------------------------------------

        private void btnMenuD_Click(object sender, RoutedEventArgs e)
        {
            BackFromRules();
        }

        // Показ документа в панели просмотра (полный текст с переносами строк)
        private void ShowDocument(string text, string title)
        {
            var document = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 13,
                PagePadding = new Thickness(6)
            };

            // Каждая строка файла — отдельный абзац: документ отображается
            // полностью, включая переносы строк (требование этапа 6)
            foreach (string line in text.Split('\n'))
            {
                document.Blocks.Add(new Paragraph(new Run(line.TrimEnd('\r')))
                {
                    Margin = new Thickness(0)
                });
            }

            rtfDoc.Document = document;
            lblDocTitle.Text = title;
            SwitchPanel(rulesPanel, "Документ");
            SetStatus(title + ". Esc — вернуться назад.");
        }

        // ---------------------------------------------------------------------
        // Вспомогательные методы.
        // ---------------------------------------------------------------------

        // Заказы, ожидающие получения, занимают свои ячейки
        private void SyncCells()
        {
            foreach (Order order in orderController.GetActiveOrders())
            {
                cellController.OccupyCell(order.CellNumber);
            }
        }

        // Обновление строки статуса
        private void SetStatus(string text)
        {
            lblStatus.Text = text;
        }

        // Дверца ячейки получателя открылась полностью (событие этапа 5)
        private void animationR_DoorOpened(object sender, EventArgs e)
        {
            if (openedCellR > 0)
            {
                lblDoorR.Text = "Открыто — заберите заказ";
            }
        }

        // Дверца ячейки курьера открылась полностью (событие этапа 5)
        private void animationC_DoorOpened(object sender, EventArgs e)
        {
            if (chosenCellC > 0)
            {
                lblDoorC.Text = "Открыто — положите заказ";
            }
        }
    }
}
