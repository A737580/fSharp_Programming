module Task1

open System
open System.IO

let task1 filePath =
    // Читаем весь текст
    let text = File.ReadAllText(filePath)

    // Разделяем на слова (по пробелам и пунктуации)
    let words =
        text.Split([|' '; '\n'; '\r'; '\t'; '.'; ','; ';'; ':'; '!'; '?'; '('; ')'; '['; ']'; '{'; '}'; '"'; '\''|],
                   StringSplitOptions.RemoveEmptyEntries)

    // Берём каждое второе слово (индексация с 0 → слова с нечётными индексами)
    let everySecondWord =
        words
        // создаем кортежи индекс, слово
        |> Array.mapi (fun i w -> i, w)
        // берем каждое второе слово, смотрим по индексам
        |> Array.choose (fun (i, w) -> if i % 2 = 1 then Some w else None)

    // Объединяем все вторые слова в одну строку
    let joinedWords = String.Join(" ", everySecondWord)

    printfn "Каждое второе слово:\n%s\n" joinedWords

    // Находим все буквы в этих словах
    let letters =
        joinedWords.ToLower()
        |> Seq.filter Char.IsLetter

    // Считаем частоту каждой буквы
    let letterCounts =
        letters
        |> Seq.countBy id
        |> Seq.sortByDescending snd
        |> Seq.toList

    // Находим самую частую букву (если есть)
    match letterCounts with
    | [] -> printfn "Букв не найдено."
    // Берем голову списка , это и будет самая частовстречаемая буква.
    | (ch, count)::_ -> printfn "Самая частая буква: '%c' (встречается %d раз)" ch count