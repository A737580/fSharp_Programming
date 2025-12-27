open System

// ============================================================================
// 1. Обобщённая функция, принимающая 3 параметра и возвращающая кортеж
//    + модификация, чтобы типы стали int, float, string
// ============================================================================
module TupleGeneric =

    /// Обобщённая функция: принимает три параметра любых типов
    let makeTuple a b c = (a, b, c)

    /// Модификация: выражения в теле заставляют компилятор вывести типы
    let makeForced =
        fun a b c ->
            let a2 = a + 1          // => a: int
            let b2 = b + 1.0        // => b: float
            let c2 = c + "!"        // => c: string
            (a2, b2, c2)


// ============================================================================
// 2. Двухэтапное создание функций для сложения 3 значений разных типов
// ============================================================================

module MultiAdd =
    /// Этап 1 — полностью обобщённая функция (не накладывает ограничений)
    let sum_generic f (a, b, c) = f a b c

    /// Этап 2 — уточнение типов
    let sum_int    = sum_generic (fun a b c -> a + b + c)
    let sum_float  = sum_generic (fun a b c -> a + b + c)
    let sum_string = sum_generic (fun a b c -> a + b + c)


// ============================================================================
// 3. list comprehension: чётные элементы [1..10], возвращаем кортежи
// ============================================================================
module ListComprehension =

    let evenTuples =
        [ for x in 1..10 do
            if x % 2 = 0 then
                yield (x, x*x, x*x*x) ]


// ============================================================================
// 4. Два варианта функции, работающей со списком через Head/Tail
// ============================================================================

module Squares =

    /// Вариант №1 — через if
    let rec squares_if lst =
        if lst = [] then []
        else
            let h = lst.Head
            let t = lst.Tail
            (h*h) :: squares_if t

    /// Вариант №2 — сопоставление с образцом
    let rec squares_match = function
        | [] -> []
        | h :: t -> (h*h) :: squares_match t


// ============================================================================
// 5. Три комбинации map/sort/filter/fold/zip/etc.
// ============================================================================

module Combinations =

    let source = [1;2;3;4;5;6;7;8;9;10]

    // 1) Комбинация, заканчивающаяся агрегирующей функцией
    let combination1 =
        source
        |> List.map (fun x -> x * 2)
        |> List.filter (fun x -> x % 3 <> 0)
        |> List.sort
        |> List.sum   // агрегирование

    // 2) То же самое, но концовка через fold
    let combination2 =
        source
        |> List.map (fun x -> x * 2)
        |> List.filter (fun x -> x % 3 <> 0)
        |> List.sort
        |> List.fold (fun acc elem -> acc + elem) 0

    // 3) Комбинация, заканчивающаяся zip
    let combination3 =
        let left =
            source
            |> List.map (fun x -> x * 2)

        let right =
            source
            |> List.map (fun x -> x + 100)

        List.zip left right


// ============================================================================
// 6. Те же комбинации, но оформленные оператором потока |> 
// ============================================================================

module CombinationsPipe =

    let source = [1..10]

    let combo1 =
        source
        |> List.map (fun x -> x + 1)
        |> List.filter (fun x -> x % 2 = 0)
        |> List.sum

    let combo2 =
        source
        |> List.map (fun x -> x + 1)
        |> List.filter (fun x -> x % 2 = 0)
        |> List.fold (fun acc v -> acc + v) 0

    let combo3 =
        let left =
            source |> List.map (fun x -> x * 2)
        let right =
            source |> List.map (fun x -> x * x)

        left |> List.zip right


// ============================================================================
// 7. То же самое через оператор композиции функций >> 
// ============================================================================

module Compositions =

    let mapPlus1 = List.map (fun x -> x + 1)
    let onlyEven = List.filter (fun x -> x % 2 = 0)
    let sumAll   = List.sum
    let foldSum  = List.fold (fun s x -> s + x) 0

    /// Комбинации через композицию функций
    let f1 = mapPlus1 >> onlyEven >> sumAll
    let f2 = mapPlus1 >> onlyEven >> foldSum

    let f3 =
        fun lst ->
            let left  = lst |> List.map (fun x -> x + 1)
            let right = lst |> List.map (fun x -> x * 10)
            List.zip left right


// ============================================================================
// MAIN – демонстрация
// ============================================================================
[<EntryPoint>]
let main argv =

    printfn "=== 1. Обобщённая и принудительная типизация ==="
    printfn "%A" (TupleGeneric.makeTuple 1 "A" 3.14)
    printfn "%A" (TupleGeneric.makeForced 5 2.0 "Hello")

    printfn "\n=== 2. Многоэтапные sum-функции ==="
    printfn "int sum   = %d" (MultiAdd.sum_int (1,2,3))
    printfn "float sum = %f" (MultiAdd.sum_float (1.0,2.0,3.0))
    printfn "string sum= %s" (MultiAdd.sum_string ("a","b","c"))

    printfn "\n=== 3. list comprehension ==="
    printfn "%A" ListComprehension.evenTuples

    printfn "\n=== 4. Squares — Head/Tail ==="
    printfn "%A" (Squares.squares_if [1..5])
    printfn "%A" (Squares.squares_match [1..5])

    printfn "\n=== 5. Три комбинации ==="
    printfn "comb1 sum = %d" Combinations.combination1
    printfn "comb2 fold= %d" Combinations.combination2
    printfn "comb3 zip = %A" Combinations.combination3

    printfn "\n=== 6. Комбинации с |> ==="
    printfn "pipe1 = %d" CombinationsPipe.combo1
    printfn "pipe2 = %d" CombinationsPipe.combo2
    printfn "pipe3 = %A" CombinationsPipe.combo3

    printfn "\n=== 7. Комбинации с >> ==="
    printfn "compose1 = %d" (Compositions.f1 [1..10])
    printfn "compose2 = %d" (Compositions.f2 [1..10])
    printfn "compose3 = %A" (Compositions.f3 [1..10])

    0
