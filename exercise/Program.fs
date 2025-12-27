open Task1
open Task2

[<EntryPoint>]
let main argv =
    // Просто вызываем анализ файла
    let result1 = task1 "input_1.txt"
    let result2 = task2 "input_2.txt"
    0
