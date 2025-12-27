module Task2

open System
open System.IO

let task2 filePath =
    // Читаем весь текст и приводим к нижнему регистру
    let text = File.ReadAllText(filePath).ToLower()

    // Определяем русские гласные
    let vowels = ['а'; 'е'; 'ё'; 'и'; 'о'; 'у'; 'ы'; 'э'; 'ю'; 'я']

    // Фильтруем только гласные из текста
    let vowelLetters =
        text
        |> Seq.filter (fun ch -> vowels |> List.contains ch)

    // Считаем количество каждой гласной (оптимизированная версия)
    let vowelCounts =
        vowels
        |> List.map (fun vowel ->
            let count = vowelLetters |> Seq.filter (fun ch -> ch = vowel) |> Seq.length
            (vowel, count))

    // Выводим результат
    printfn "Количество каждой из гласных:"
    for (vowel, count) in vowelCounts do
        printfn "%c — %d" vowel count

    // Возвращаем результаты для возможного дальнейшего использования
    vowelCounts