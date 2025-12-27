// Пространство имён — как "папка" для кода
namespace avaloniaApp_fsharp_calculator

// Подключаем нужные библиотеки
open Avalonia
open Avalonia.Controls
open Avalonia.Markup.Xaml
open Avalonia.Interactivity
open System
open System.Globalization

// Определяем класс окна приложения (главного окна)
type MainWindow() as this =
    inherit Window()   // Наследуемся от базового класса Avalonia Window

    // --- Переменные (состояние калькулятора) ---
    let mutable display: TextBox = null               // Поле ввода/вывода чисел
    let mutable operationDisplay: TextBlock = null    // Отображение текущей операции (например, "5 +")
    let mutable toggleModeButton: Button = null       // Кнопка переключения режима "Инж./Стд."
    let mutable scientificPanel: Grid = null          // Панель для инженерных кнопок
    let mutable currentInput = "0"                    // Текущее введённое число (в строке)
    let mutable operator = ""                         // Текущий оператор (+, -, ×, ÷, xʸ, ...)
    let mutable previousValue = 0.0                   // Предыдущее число (первый операнд)
    let mutable isNewInput = true                     // Флаг: начинаем ли ввод нового числа
    let mutable isScientificMode = false              // Флаг: активен ли инженерный режим

    // --- Вспомогательная функция: преобразует строку в число (Double) ---
    let parseNumber (s: string) : double =
        if String.IsNullOrWhiteSpace(s) then 0.0
        elif s = "Error" then Double.NaN
        else
            // Заменяем запятую на точку для корректного парсинга
            let normalized = s.Replace(',', '.')
            Double.Parse(normalized, CultureInfo.InvariantCulture)

    // --- Вспомогательная функция: форматирует число в строку с запятой ---
    let formatNumber (v: double) : string =
        if Double.IsNaN(v) then "Error"
        else v.ToString("G", CultureInfo.InvariantCulture).Replace('.', ',')

    // Конструктор окна
    do
        this.InitializeComponent()
        #if DEBUG
        this.AttachDevTools()  // подключаем DevTools при отладке
        #endif

    // --- Инициализация элементов интерфейса (привязка XAML элементов) ---
    member private this.InitializeComponent() =
        AvaloniaXamlLoader.Load(this)  // Загружаем XAML
        // Находим элементы по их x:Name из XAML
        display <- this.FindControl<TextBox>("Display")
        operationDisplay <- this.FindControl<TextBlock>("OperationDisplay")
        toggleModeButton <- this.FindControl<Button>("ToggleModeButton")
        scientificPanel <- this.FindControl<Grid>("ScientificPanel")
        // Добавляем обработчик клика для переключателя режима
        toggleModeButton.Click.Add(fun _ -> this.OnToggleModeClick())
        // Обновляем начальные значения на экране
        this.UpdateDisplay(currentInput)
        this.UpdateOperationDisplay()

    // --- Обновление основного дисплея (текущего числа) ---
    member private this.UpdateDisplay(value: string) =
        display.Text <- value

    // --- Обновление отображения текущей операции ---
    member private this.UpdateOperationDisplay() =
        operationDisplay.Text <- 
            if operator <> "" then $"{formatNumber previousValue} {operator}" else ""

    // --- Переключение между стандартным и инженерным режимами ---
    member private this.OnToggleModeClick() =
        isScientificMode <- not isScientificMode
        scientificPanel.IsVisible <- isScientificMode
        toggleModeButton.Content <- if isScientificMode then "Стд." else "Инж."

    // --- Обработка кликов по цифрам ---
    member private this.OnDigitClick(content: string) =
        if currentInput = "Error" then
            currentInput <- content
        elif isNewInput || currentInput = "0" then
            currentInput <- content
        else
            currentInput <- currentInput + content
        isNewInput <- false
        this.UpdateDisplay(currentInput)

    // --- Обработка нажатия операторов (+, -, ×, ÷, xʸ, ...) ---
    member private this.OnOperatorClick(op: string) =
        if currentInput <> "Error" then
            // Если уже было введено число — сохраняем его как previousValue
            if not isNewInput then
                if operator <> "" then this.Calculate()  // Если есть старый оператор — сразу считаем
                previousValue <- parseNumber currentInput
            operator <- op
            isNewInput <- true
            this.UpdateOperationDisplay()

    // --- Нажатие на "=" ---
    member private this.OnEqualsClick() =
        if operator <> "" && currentInput <> "Error" then
            this.Calculate()
            operator <- ""  // Сбрасываем оператор
            isNewInput <- true
            this.UpdateOperationDisplay()

    // --- Очистка всего ("AC") ---
    member private this.OnClearClick() =
        currentInput <- "0"
        operator <- ""
        previousValue <- 0.0
        isNewInput <- true
        this.UpdateDisplay("0")
        this.UpdateOperationDisplay()

    // --- Удаление последнего символа ("⌫") ---
    member private this.OnBackspaceClick() =
        if currentInput = "Error" then
            currentInput <- "0"
            isNewInput <- true
        elif not isNewInput && currentInput.Length > 0 then
            currentInput <- currentInput.Substring(0, currentInput.Length - 1)
            if currentInput = "" || currentInput = "-" then
                currentInput <- "0"
                isNewInput <- true
            this.UpdateDisplay(currentInput)

    // --- Основная функция вычислений ---
    member private this.Calculate() =
        try
            let currentValue = parseNumber currentInput
            // Вычисляем результат в зависимости от оператора
            let result =
                match operator with
                | "+" -> previousValue + currentValue
                | "-" -> previousValue - currentValue
                | "×" -> previousValue * currentValue
                | "÷" -> if currentValue <> 0.0 then previousValue / currentValue else Double.NaN
                | "xʸ" -> previousValue ** currentValue           // Возведение в степень
                | "ʸ√x" -> if currentValue <> 0.0 then previousValue ** (1.0 / currentValue) else Double.NaN
                | _ -> currentValue
            // Обновляем текущее значение
            currentInput <- formatNumber result
            if not (Double.IsNaN result) then previousValue <- result
            this.UpdateDisplay(currentInput)
        with
        | _ ->
            currentInput <- "Error"
            this.UpdateDisplay("Error")

    // --- Обработка запятой (дробной части) ---
    member private this.OnDecimalClick() =
        if currentInput = "Error" || isNewInput then
            currentInput <- "0,"
            isNewInput <- false
        elif not (currentInput.Contains(",")) then
            currentInput <- currentInput + ","
        this.UpdateDisplay(currentInput)

    // --- Применение инженерных операций к текущему числу ---
    member private this.ApplyScientificOp(op: string) =
        let v = parseNumber currentInput
        let result =
            match op with
            // Арифметические/функциональные операции
            | "1/x" -> if v <> 0.0 then 1.0 / v else Double.NaN
            | "x²" -> v ** 2.0
            | "x³" -> v ** 3.0
            | "xʸ" ->
                previousValue <- v      // Запоминаем как первый операнд
                operator <- "xʸ"        // Ждём второй операнд
                isNewInput <- true
                this.UpdateOperationDisplay()
                Double.NaN
            | "x!" ->                   // Факториал
                let rec fact n = if n <= 1.0 then 1.0 else n * fact (n - 1.0)
                if v >= 0.0 && v = floor v then fact v else Double.NaN
            | "√" -> if v >= 0.0 then sqrt v else Double.NaN
            | "ʸ√x" ->
                previousValue <- v
                operator <- "ʸ√x"
                isNewInput <- true
                this.UpdateOperationDisplay()
                Double.NaN
            // Логарифмы
            | "lg" -> if v > 0.0 then log10 v else Double.NaN
            | "ln" -> if v > 0.0 then log v else Double.NaN
            // Тригонометрия (в градусах)
            | "sin" -> sin (v * Math.PI / 180.0)
            | "cos" -> cos (v * Math.PI / 180.0)
            | "tan" -> tan (v * Math.PI / 180.0)
            // Гиперболические функции
            | "sinh" -> sinh v
            | "cosh" -> cosh v
            | "tanh" -> tanh v
            // Экспонента
            | "eˣ" -> Math.Exp v
            // Константы и генератор случайного числа
            | "rand" -> Random().NextDouble()
            | "π" -> Math.PI
            | "E" -> Math.E
            | "φ" -> 1.6180339887
            | _ -> Double.NaN

        // Если операция вернула конкретное число — показываем результат
        if not (Double.IsNaN(result)) then
            currentInput <- formatNumber result
            previousValue <- result
            isNewInput <- true
            this.UpdateDisplay(currentInput)

    // --- Главный обработчик кликов по кнопкам ---
    member private this.ButtonClick(sender: obj, e: RoutedEventArgs) =
        let button = sender :?> Button                   // Приводим sender к типу Button
        let content = button.Content :?> string           // Получаем текст кнопки
        match content with
        // Управляющие кнопки
        | "AC" -> this.OnClearClick()
        | "⌫" -> this.OnBackspaceClick()
        // Цифры
        | "0" | "1" | "2" | "3" | "4" | "5" | "6" | "7" | "8" | "9" -> this.OnDigitClick(content)
        // Запятая
        | "," -> this.OnDecimalClick()
        // Базовые арифметические операции
        | "+" | "-" | "×" | "÷" -> this.OnOperatorClick(content)
        // Равно
        | "=" -> this.OnEqualsClick()
        // Смена знака
        | "±" ->
            if currentInput <> "0" && currentInput <> "Error" then
                if currentInput.StartsWith("-") then currentInput <- currentInput.Substring(1)
                else currentInput <- "-" + currentInput
                isNewInput <- false
                this.UpdateDisplay(currentInput)
        // Процент
        | "%" ->
            try
                let v = parseNumber currentInput / 100.0
                currentInput <- formatNumber v
                this.UpdateDisplay(currentInput)
                isNewInput <- false
            with _ -> this.UpdateDisplay("Error")
        // Инженерные операции
        | "1/x" | "x²" | "x³" | "xʸ" | "x!" | "√" | "ʸ√x" 
        | "lg" | "ln" | "sin" | "cos" | "tan" 
        | "sinh" | "cosh" | "tanh" | "eˣ" 
        | "rand" | "π" | "E" | "φ" ->
            this.ApplyScientificOp(content)
        | _ -> ()
