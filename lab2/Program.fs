open System

// ============================================================================
// 1. Функции, возвращающие кортеж: вариант с кортежем и с каррированием
// ============================================================================
module TupleFunctions =
    /// Вариант №1 – принимает параметры в виде кортежа
    let sumTuple (a, b) =
        let s = a + b
        let m = a * b
        (s, m)

    /// Вариант №2 – каррированный вариант
    let sumCurried a b =
        let s = a + b
        let m = a * b
        (s, m)


// ============================================================================
// 2. Рекурсивная функция: сумма целых чисел в диапазоне
// ============================================================================
module Recursion =
    /// Обычная рекурсия (не хвостовая)
    let rec sumRange a b =
        if a > b then 0
        else a + sumRange (a + 1) b


// ============================================================================
// 3. Хвостовая рекурсия
// ============================================================================
module TailRecursion =
    /// Хвостовая рекурсия
    let sumRangeTR a b =
        let rec loop current b acc =
            if current > b then acc
            else loop (current + 1) b (acc + current)
        loop a b 0


// ============================================================================
// 4. Конечный автомат из трёх состояний (взаимно-рекурсивные функции)
// ============================================================================
module FiniteStateMachine =
    let rec state1 x =
        printfn "%i - (+1) %i" x (x + 1)
        let xn = x + 1
        if xn > 3 then state2 xn
        else state1 xn

    and state2 x =
        printfn "%i - (^2) %i" x (x * x)
        let xn = x + 1
        if xn > 6 then state3 xn
        else state2 xn

    and state3 x =
        printfn "%i - (^3) %i" x (x * x * x)
        let xn = x + 1
        if xn <= 10 then state3 xn


// ============================================================================
// 5. Функция, принимающая 3 числа и лямбда-выражение:
//    - в виде кортежа
//    - в виде каррированной функции
// ============================================================================
module FuncAsArgument =

    /// Принимает три числа и функцию от кортежа
    let applyTuple (a, b, c) funcTuple =
        funcTuple (a, b, c)

    /// Принимает три числа и каррированную функцию
    let applyCurried a b c funcCurried =
        funcCurried a b c


// ============================================================================
// MAIN — демонстрация
// ============================================================================
[<EntryPoint>]
let main argv =

    printfn "=== 1. Функции, возвращающие кортеж ==="
    let t1 = TupleFunctions.sumTuple (2, 5)
    let t2 = TupleFunctions.sumCurried 2 5
    printfn "sumTuple -> %A" t1
    printfn "sumCurried -> %A" t2

    printfn "\n=== 2. Рекурсия: сумма диапазона ==="
    printfn "sumRange 1..5 = %d" (Recursion.sumRange 1 5)

    printfn "\n=== 3. Хвостовая рекурсия ==="
    printfn "sumRangeTR 1..5 = %d" (TailRecursion.sumRangeTR 1 5)

    printfn "\n=== 4. Конечный автомат ==="
    FiniteStateMachine.state1 1

    printfn "\n=== 5. Функции с передачей функции ==="

    let lambdaTuple = fun (a, b, c) -> a + b + c
    let lambdaCurried = fun a b c -> a + b + c

    let res1 = FuncAsArgument.applyTuple (1, 2, 3) lambdaTuple
    let res2 = FuncAsArgument.applyCurried 1 2 3 lambdaCurried

    printfn "sum tuple-lambda = %d" res1
    printfn "sum curried-lambda = %d" res2

    0
