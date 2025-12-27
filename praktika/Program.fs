// Описание структуры бинарного дерева
type Tree =
    | Empty
    | Node of int * Tree * Tree

// Вставка элемента в дерево поиска (BST)
let rec insert value tree =
    match tree with
    | Empty ->
        // Если дерево пустое — создаём узел
        Node(value, Empty, Empty)

    | Node(v, left, right) ->
        if value < v then
            // Идём в левое поддерево, создаём новый узел
            Node(v, insert value left, right)
        else
            // Идём в правое поддерево
            Node(v, left, insert value right)


// Построение последовательности деревьев
let buildTrees list =
    
    // Вспомогательная рекурсивная функция
    let rec build remaining currentTree acc =
        match remaining with
        | [] ->
            // Возвращаем список деревьев в правильном порядке
            List.rev acc

        | x :: xs ->
            // Вставляем новый элемент
            let newTree = insert x currentTree
            // Рекурсивно строим дальше
            build xs newTree (newTree :: acc)

    // Начинаем со списка деревьев, содержащего пустое дерево
    let initial = [Empty]

    match list with
    | [] -> initial
    | _  ->
        let restTrees = build list Empty []
        Empty :: restTrees


// Функция для вывода дерева в строку 
let rec treeToString tree =
    match tree with
    | Empty -> "."
    | Node(v, left, right) ->
        "(" + treeToString left + " " + string v + " " + treeToString right + ")"

// Печать всех деревьев
let printTrees trees =
    let rec loop items index =
        match items with
        | [] -> ()
        | t :: ts ->
            printfn "Tree %d: %s" index (treeToString t)
            loop ts (index + 1)

    loop trees 0

[<EntryPoint>]
let main argv =

    let input = [3; 1; 4; 2; 7 ; 6; 3; 4; 5 ; 6; 7;]

    let result = buildTrees input

    printTrees result

    0




