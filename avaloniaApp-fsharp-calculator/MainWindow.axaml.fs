namespace avaloniaApp_fsharp_calculator

open Avalonia
open Avalonia.Controls
open Avalonia.Markup.Xaml
open Avalonia.Interactivity
open System
open System.Globalization

type MainWindow() as this =
    inherit Window()

    let mutable display: TextBox = null
    let mutable operationDisplay: TextBlock = null
    let mutable toggleModeButton: Button = null
    let mutable scientificPanel: Grid = null
    let mutable currentInput = "0"
    let mutable operator = ""
    let mutable previousValue = 0.0
    let mutable isNewInput = true
    let mutable isScientificMode = false

    // --- Парсинг / форматирование чисел ---
    let parseNumber (s: string) : double =
        if String.IsNullOrWhiteSpace(s) then 0.0
        elif s = "Error" then Double.NaN
        else
            let normalized = s.Replace(',', '.')
            Double.Parse(normalized, CultureInfo.InvariantCulture)

    let formatNumber (v: double) : string =
        if Double.IsNaN(v) then "Error"
        else v.ToString("G", CultureInfo.InvariantCulture).Replace('.', ',')

    do
        this.InitializeComponent()
        #if DEBUG
        this.AttachDevTools()
        #endif

    member private this.InitializeComponent() =
        AvaloniaXamlLoader.Load(this)
        display <- this.FindControl<TextBox>("Display")
        operationDisplay <- this.FindControl<TextBlock>("OperationDisplay")
        toggleModeButton <- this.FindControl<Button>("ToggleModeButton")
        scientificPanel <- this.FindControl<Grid>("ScientificPanel")
        toggleModeButton.Click.Add(fun _ -> this.OnToggleModeClick())
        this.UpdateDisplay(currentInput)
        this.UpdateOperationDisplay()

    member private this.UpdateDisplay(value: string) =
        display.Text <- value

    member private this.UpdateOperationDisplay() =
        operationDisplay.Text <- 
            if operator <> "" then $"{formatNumber previousValue} {operator}" else ""

    member private this.OnToggleModeClick() =
        isScientificMode <- not isScientificMode
        scientificPanel.IsVisible <- isScientificMode
        toggleModeButton.Content <- if isScientificMode then "Стд." else "Инж."

    member private this.OnDigitClick(content: string) =
        if currentInput = "Error" then
            currentInput <- content
        elif isNewInput || currentInput = "0" then
            currentInput <- content
        else
            currentInput <- currentInput + content
        isNewInput <- false
        this.UpdateDisplay(currentInput)

    member private this.OnOperatorClick(op: string) =
        if currentInput <> "Error" then
            if not isNewInput then
                if operator <> "" then this.Calculate()
                previousValue <- parseNumber currentInput
            operator <- op
            isNewInput <- true
            this.UpdateOperationDisplay()

    member private this.OnEqualsClick() =
        if operator <> "" && currentInput <> "Error" then
            this.Calculate()
            operator <- ""
            isNewInput <- true
            this.UpdateOperationDisplay()

    member private this.OnClearClick() =
        currentInput <- "0"
        operator <- ""
        previousValue <- 0.0
        isNewInput <- true
        this.UpdateDisplay("0")
        this.UpdateOperationDisplay()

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

    // Основные операции + интеграция инженерных бинарных
    member private this.Calculate() =
        try
            let currentValue = parseNumber currentInput
            let result =
                match operator with
                | "+" -> previousValue + currentValue
                | "-" -> previousValue - currentValue
                | "×" -> previousValue * currentValue
                | "÷" -> if currentValue <> 0.0 then previousValue / currentValue else Double.NaN
                | "xʸ" -> previousValue ** currentValue
                | "ʸ√x" -> if currentValue <> 0.0 then previousValue ** (1.0 / currentValue) else Double.NaN
                | _ -> currentValue
            currentInput <- formatNumber result
            if not (Double.IsNaN result) then previousValue <- result
            this.UpdateDisplay(currentInput)
        with
        | _ ->
            currentInput <- "Error"
            this.UpdateDisplay("Error")

    member private this.OnDecimalClick() =
        if currentInput = "Error" || isNewInput then
            currentInput <- "0,"
            isNewInput <- false
        elif not (currentInput.Contains(",")) then
            currentInput <- currentInput + ","
        this.UpdateDisplay(currentInput)

    // Инженерные операции
    member private this.ApplyScientificOp(op: string) =
        let v = parseNumber currentInput
        let result =
            match op with
            | "1/x" -> if v <> 0.0 then 1.0 / v else Double.NaN
            | "x²" -> v ** 2.0
            | "x³" -> v ** 3.0
            | "xʸ" ->
                previousValue <- v
                operator <- "xʸ"
                isNewInput <- true
                this.UpdateOperationDisplay()
                Double.NaN
            | "x!" ->
                let rec fact n = if n <= 1.0 then 1.0 else n * fact (n - 1.0)
                if v >= 0.0 && v = floor v then fact v else Double.NaN
            | "√" -> if v >= 0.0 then sqrt v else Double.NaN
            | "ʸ√x" ->
                previousValue <- v
                operator <- "ʸ√x"
                isNewInput <- true
                this.UpdateOperationDisplay()
                Double.NaN
            | "lg" -> if v > 0.0 then log10 v else Double.NaN
            | "ln" -> if v > 0.0 then log v else Double.NaN
            | "sin" -> sin (v * Math.PI / 180.0)
            | "cos" -> cos (v * Math.PI / 180.0)
            | "tan" -> tan (v * Math.PI / 180.0)
            | "sinh" -> sinh v
            | "cosh" -> cosh v
            | "tanh" -> tanh v
            | "eˣ" -> Math.Exp v
            | "rand" -> Random().NextDouble()
            | "π" -> Math.PI
            | "E" -> Math.E
            | "φ" -> 1.6180339887
            | _ -> Double.NaN

        if not (Double.IsNaN(result)) then
            currentInput <- formatNumber result
            previousValue <- result
            isNewInput <- true
            this.UpdateDisplay(currentInput)

    member private this.ButtonClick(sender: obj, e: RoutedEventArgs) =
        let button = sender :?> Button
        let content = button.Content :?> string
        match content with
        | "AC" -> this.OnClearClick()
        | "⌫" -> this.OnBackspaceClick()
        | "0" | "1" | "2" | "3" | "4" | "5" | "6" | "7" | "8" | "9" -> this.OnDigitClick(content)
        | "," -> this.OnDecimalClick()
        | "+" | "-" | "×" | "÷" -> this.OnOperatorClick(content)
        | "=" -> this.OnEqualsClick()
        | "±" ->
            if currentInput <> "0" && currentInput <> "Error" then
                if currentInput.StartsWith("-") then currentInput <- currentInput.Substring(1)
                else currentInput <- "-" + currentInput
                isNewInput <- false
                this.UpdateDisplay(currentInput)
        | "%" ->
            try
                let v = parseNumber currentInput / 100.0
                currentInput <- formatNumber v
                this.UpdateDisplay(currentInput)
                isNewInput <- false
            with _ -> this.UpdateDisplay("Error")
        // Все инженерные операции
        | "1/x" | "x²" | "x³" | "xʸ" | "x!" | "√" | "ʸ√x" 
        | "lg" | "ln" | "sin" | "cos" | "tan" 
        | "sinh" | "cosh" | "tanh" | "eˣ" 
        | "rand" | "π" | "E" | "φ" ->
            this.ApplyScientificOp(content)
        | _ -> ()
