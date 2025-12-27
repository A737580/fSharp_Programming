namespace avaloniaApp_fsharp_calculator

open System
open Avalonia

module Program =

    [<CompiledName "BuildAvaloniaApp">] 
    let buildAvaloniaApp () = 
        AppBuilder
            .Configure<App>() // Указывает, какой класс использовать как точку входа приложения (App)
            .UsePlatformDetect() // Автоматически определяет платформу (Windows, Linux, macOS)
            .WithInterFont() // Подключает шрифт Inter (для красивого UI)
            .LogToTrace(areas = Array.empty) // Включает логирование (пустой массив — логировать всё)

    [<EntryPoint; STAThread>] // Это точка входа программы, STAThread нужен для GUI
    let main argv =
        buildAvaloniaApp().StartWithClassicDesktopLifetime(argv) // Запускает приложение как десктопное