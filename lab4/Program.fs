open System

// ============================================================================
// ЧАСТЬ 1 — Классы, интерфейсы, наследование
// ============================================================================

// -----------------------------
//  Интерфейс IPrint
// -----------------------------
type IPrint =
    abstract member Print : unit -> unit


// -----------------------------
//  Абстрактный класс геометрической фигуры
// -----------------------------
[<AbstractClass>]
type GeometricFigure() =
    abstract member Area : unit -> float
    override this.ToString() = "Geometric figure"


// -----------------------------
//  Прямоугольник
// -----------------------------
type Rectangle(width: float, height: float) =
    inherit GeometricFigure()

    member val Width = width with get, set
    member val Height = height with get, set

    override this.Area() = this.Width * this.Height

    interface IPrint with
        member this.Print() =
            printfn "%s" (this.ToString())

    override this.ToString() =
        sprintf "Прямоугольник: ширина=%.2f, высота=%.2f, площадь=%.2f"
                this.Width this.Height (this.Area())


// -----------------------------
//  Квадрат (наследуется от прямоугольника)
// -----------------------------
type Square(side: float) =
    inherit Rectangle(side, side)

    interface IPrint with
        member this.Print() =
            printfn "%s" (this.ToString())

    override this.ToString() =
        sprintf "Квадрат: сторона=%.2f, площадь=%.2f"
                (base.Width) (this.Area())


// -----------------------------
//  Круг
// -----------------------------
type Circle(radius: float) =
    inherit GeometricFigure()

    member val Radius = radius with get, set

    override this.Area() = Math.PI * this.Radius * this.Radius

    interface IPrint with
        member this.Print() =
            printfn "%s" (this.ToString())

    override this.ToString() =
        sprintf "Круг: радиус=%.2f, площадь=%.2f"
                this.Radius (this.Area())



// ============================================================================
// ЧАСТЬ 2 — Алгебраический тип (Discriminated Union) и pattern matching
// ============================================================================

// DU-тип: геометрическая фигура
type FigureDU =
    | RectangleDU of width: float * height: float
    | SquareDU of side: float
    | CircleDU of radius: float

// Функция вычисления площади через pattern matching
let areaDU fig =
    match fig with
    | RectangleDU (w, h) -> w * h
    | SquareDU s -> s * s
    | CircleDU r -> Math.PI * r * r



// ============================================================================
// MAIN — демонстрация работы
// ============================================================================
[<EntryPoint>]
let main argv =

    printfn "=== Часть 1: Классы и интерфейсы ==="

    let rect = Rectangle(3.0, 4.0)
    let sq = Square(5.0)
    let circ = Circle(2.5)

    let figures : IPrint list = [ rect :> IPrint; sq :> IPrint; circ :> IPrint ]

    for f in figures do
        f.Print()

    printfn "\n=== Часть 2: DU-типы и сопоставление с образцом ==="

    let duFigures = [
        RectangleDU(3.0, 4.0)
        SquareDU(5.0)
        CircleDU(2.5)
    ]

    for f in duFigures do
        printfn "%A -> площадь = %.3f" f (areaDU f)

    0
