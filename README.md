# Терминал выдачи заказов «Городская Доставка»

Практическая работа «Разработка программного продукта с графическим
интерфейсом и Git», дисциплина «Разработка программных модулей».

- **Тема (вариант 22):** Терминал выдачи заказов «Городская Доставка» (пункт выдачи).
- **Актёры Use Case:** получатель, оператор ПВЗ, курьер.
- **Обязательные модули варианта:** ввод кода получения, выбор ячейки,
  открытие; анимация — подсветка ячейки на схеме; текст — условия хранения;
  аудио — «ячейка открыта».
- **Среда разработки:** Visual Studio 2022, язык C#, технология WPF
  (.NET 8, Windows Presentation Foundation).
- **Автор:** (Фамилия Имя Отчество), группа ИСП-3, 3 курс, специальность
  09.02.07 «Информационные системы и программирование».

## Описание программы

Киоск-приложение терминала самовыдачи заказов. После запуска открывается
**главное меню** с выбором роли: «Получить заказ» (режим получателя),
«Сдать заказ» (режим курьера) и «Условия хранения» (справка).

- **Режим получателя** (отдельный экран): ввод кода из СМС, проверка кода,
  подсветка ячейки на схеме, открытие ячейки с анимацией дверцы и звуком
  «Ячейка открыта», подтверждение выдачи; клик по ячейке вне выдачи —
  информация оператору, правый клик — открытие/закрытие оператором.
- **Режим курьера** (отдельный экран): выбор свободной ячейки на схеме,
  ввод кода нового заказа, размещение и автоматическое закрытие ячейки.
- **Условия хранения** (отдельный экран): текстовый документ из папки help.

Демонстрационные коды получения: **123456**, **246810**, **135790**.

## Инструкция запуска

1. Открыть решение `OrderTerminal.sln` в Visual Studio 2022
   (рабочая нагрузка «Разработка классических приложений .NET»).
2. Собрать решение (Ctrl+Shift+B) и запустить (F5).
3. Папки `media` (звуки) и `help` (документы) копируются в каталог
   программы автоматически при сборке; программа использует относительные
   пути и работает на любом компьютере.

Управление: Enter — найти заказ / открыть ячейку / подтвердить выдачу /
разместить заказ, Delete — отмена, F1 — условия хранения (Esc или
повторное F1 — назад), Esc — назад или в главное меню, клик по ячейке —
выбор, правый клик — открытие/закрытие оператором.

## Структура репозитория

```
OrderTerminal/
├── README.md            — описание проекта (этап 8)
├── .gitignore           — без bin/, obj/, .vs/
├── docs/                — диаграммы: Use Case, UML, алгоритм, схема взаимодействия
├── help/                — текстовые документы (этап 6)
│   ├── instruction.txt  — инструкция получателя
│   └── storage_rules.txt — условия хранения заказов (вариант 22)
├── media/               — звуковые сигналы (этап 7)
│   ├── beep.wav         — успешная операция
│   ├── error.wav        — ошибка
│   ├── welcome.wav      — приветствие
│   └── cell_open.wav    — «ячейка открыта» (вариант 22)
└── src/OrderTerminal/   — исходный код
    ├── Model/           — Order, OrderItem, Cell (модели)
    ├── Control/         — OrderController, CellController (бизнес-логика, этап 2)
    ├── Modules/         — AnimationModule (этап 5), StorageRulesService (этап 6),
    │                      AudioNotifier (этап 7)
    ├── MainForm.xaml    — главное меню и экраны режимов (этап 1.2)
    └── MainForm.xaml.cs — обработчики, клавиатура, связывание (этапы 2–4)
```

## Соответствие этапам методических указаний

| Этап | Реализация |
|------|-------------|
| 1.1 Use Case и UML | диаграммы в `docs/` (13 вариантов использования, 3 актёра, include и extend; 9 классов по UML-схеме: MainForm, OrderController, CellController, StorageRulesService, Order, OrderItem, Cell, AnimationModule, AudioNotifier) |
| 1.2 Интерфейс | `MainForm.xaml`: главное меню (выбор режима) + отдельные экраны получателя и курьера; поля `tbCode`/`tbCourierCode`, кнопки, списки `lbOrders`, схемы `picSchemeR`/`picSchemeC`, окна выдачи `picCellR`/`picCellC`, документ `rtfDoc`, статус `lblStatus` |
| 2 Обработчики | `FindOrder`, `OpenCurrentCell`, `ConfirmPickupAndClose`, `PlaceOrder` — логика в `OrderController` и `CellController` |
| 3 Клавиатура | `MainForm_PreviewKeyDown`: Enter, Delete, F1, Esc; `code_PreviewTextInput` — только цифры |
| 4 Связывание | подписка `+=` в конструкторе формы; таблица связей ниже |
| 5 Анимация | мигающая подсветка ячейки (`tmrHighlight`), движение дверцы (`tmrDoor`) на обоих экранах, остановка по завершении |
| 6 Текст | два документа из `help/` (условия хранения + инструкция), F1/кнопка открывают, повторное нажатие/Esc закрывает |
| 7 Аудио | четыре сигнала из `media/`, относительные пути |
| 8 Git | история коммитов по этапам, README.md, .gitignore, docs/, media/, help/ |

## Классы по UML-схеме

| Класс | Назначение |
|-------|------------|
| `MainForm` | главная форма: меню и экраны режимов; методы `ShowMainMenu`, `OpenRecipientMode`, `OpenCourierMode`, `ShowStorageRules`, `UpdateCellDisplay` |
| `OrderController` | заказы: `CheckCode`, `GetOrderCell`, `ConfirmPickup`, `RegisterOrder` |
| `CellController` | ячейки: `OpenCell`, `CloseCell`, `GetCellStatus`, `HighlightCell` |
| `Order` | модель заказа: `Code`, `CellNumber`, `IsIssued` |
| `Cell` | модель ячейки: `Number`, `IsOpen`, `IsOccupied`, `Open()`, `Close()` |
| `StorageRulesService` | текстовые документы: `GetStorageRules`, `GetInstruction` |
| `AnimationModule` | анимация: подсветка ячейки, движение дверцы |
| `AudioNotifier` | аудиосигналы терминала |
| `OrderItem` | позиция заказа (состав) |

## Таблица связей (этап 4)

| Элемент | Событие | Обработчик | Назначение |
|---------|---------|------------|------------|
| MainForm | PreviewKeyDown | MainForm_PreviewKeyDown | горячие клавиши Enter, Delete, F1, Esc |
| MainForm | Loaded | MainForm_Loaded | приветственное аудио |
| btnRecipient | Click | btnRecipient_Click | режим получателя |
| btnCourierMenu | Click | btnCourierMenu_Click | режим курьера |
| btnRulesMenu | Click | btnRulesMenu_Click | условия хранения |
| btnExit | Click | btnExit_Click | завершение работы |
| tbCode | PreviewTextInput | code_PreviewTextInput | только цифры в поле кода |
| btnFind | Click | btnFind_Click | поиск заказа по коду |
| btnConfirmPickup | Click | btnConfirmPickup_Click | подтверждение выдачи |
| btnCancelR | Click | btnCancelR_Click | отмена операции |
| btnHelp | Click | btnHelp_Click | инструкция получателя |
| btnMenuR | Click | btnMenuR_Click | возврат в главное меню |
| ячейки схемы получателя | Click | schemeRCell_Click | выбор ячейки / информация оператору |
| ячейки схемы получателя | MouseRightButtonUp | schemeRCell_MouseRightButtonUp | открытие/закрытие оператором |
| animationR | DoorOpened | animationR_DoorOpened | дверца ячейки открылась |
| tbCourierCode | PreviewTextInput | code_PreviewTextInput | только цифры в поле кода |
| btnPlace | Click | btnPlace_Click | размещение заказа |
| btnCancelC | Click | btnCancelC_Click | отмена выбора ячейки |
| btnMenuC | Click | btnMenuC_Click | возврат в главное меню |
| ячейки схемы курьера | Click | schemeCCell_Click | выбор свободной ячейки |
| animationC | DoorOpened | animationC_DoorOpened | дверца ячейки открылась |
| btnMenuD | Click | btnMenuD_Click | возврат с экрана документа |
| tmrHighlight (AnimationModule) | Tick | tmrHighlight_Tick | мигание подсветки ячейки |
| tmrDoor (AnimationModule) | Tick | tmrDoor_Tick | движение дверцы ячейки |

## Публикация в Git (этап 8)

```bash
git init
git add .
git commit -m "Этап 1.1: диаграммы Use Case и UML"
git commit -m "Этап 1.2: главное меню и экраны режимов терминала"
git commit -m "Этап 2: контроллеры заказов и ячеек"
git commit -m "Этап 3: обработка клавиатуры"
git commit -m "Этап 4: связывание обработчиков"
git commit -m "Этапы 5–7: модули анимации, текста и аудио"
git commit -m "Этап 8: README и публикация"
git remote add origin https://github.com/<логин>/order-terminal.git
git push -u origin main
```

Каждый этап — отдельный коммит с осмысленным сообщением; репозиторий
публичный, открывается по ссылке без авторизации.
