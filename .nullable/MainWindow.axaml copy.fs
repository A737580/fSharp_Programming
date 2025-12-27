namespace avaloniaApp_fsharp_schedule

open System
open System.Collections.ObjectModel
open System.Globalization
open Avalonia
open Avalonia.Controls
open Avalonia.Markup.Xaml
open Avalonia.Interactivity

type WeekType =
    | Upper
    | Lower
    | Both

type ClassType =
    | Lecture
    | Practice

type ExamType =
    | Exam
    | DifferentiatedCredit
    | Credit

// --- Новая функция преобразования в строку ---
module ExamTypeHelper =
    let toString = function
        | Exam -> "Экзамен"
        | DifferentiatedCredit -> "Зачёт с оценкой"
        | Credit -> "Зачёт"

module ScheduleHelpers =
    let getWeekType (date: DateTime) =
        let cal = CultureInfo.CurrentCulture.Calendar
        let weekNum = cal.GetWeekOfYear(date, CalendarWeekRule.FirstDay, DayOfWeek.Monday)
        if weekNum % 2 = 0 then WeekType.Lower else WeekType.Upper

    let getDayOfWeekName (date: DateTime) =
        match date.DayOfWeek with
        | DayOfWeek.Monday -> "Понедельник"
        | DayOfWeek.Tuesday -> "Вторник"
        | DayOfWeek.Wednesday -> "Среда"
        | DayOfWeek.Thursday -> "Четверг"
        | DayOfWeek.Friday -> "Пятница"
        | DayOfWeek.Saturday -> "Суббота"
        | DayOfWeek.Sunday -> "Воскресенье"
        | _ -> "Неизвестный день"

type ClassItem = {
    Time: string
    WeekType: WeekType
    Classroom: string
    Group: string
    Subject: string
    ClassType: ClassType
    Teacher: string
    ExamType: ExamType
}
with
    member this.ExamTypeString = ExamTypeHelper.toString this.ExamType  // 👈 добавлено свойство

type DaySchedule = {
    DayOfWeek: string
    Classes: ClassItem list
}

type GroupSchedule = {
    GroupName: string
    Days: DaySchedule list
}
with
    static member createSampleSchedule() =
        let makeClass time week subj room teacher exam =
            {
                Time = time
                WeekType = week
                Classroom = room
                Group = "20490"
                Subject = subj
                ClassType = Lecture
                Teacher = teacher
                ExamType = exam
            }

        {
            GroupName = "20490"
            Days = [
                { DayOfWeek = "Понедельник"; Classes = [
                    makeClass "08:30–10:00" Both "Математический анализ" "У 315" "Иванова М.П." Exam
                    makeClass "10:10–11:40" Upper "Физика" "У 201" "Петров И.А." DifferentiatedCredit
                    makeClass "11:50–13:20" Both "Инженерная графика" "У 108" "Сидоров Н.Н." Credit
                ]}
                { DayOfWeek = "Вторник"; Classes = [
                    makeClass "09:00–10:30" Lower "Программирование" "К 220" "Смирнов В.В." Exam
                    makeClass "10:40–12:10" Both "История" "У 405" "Кузнецова А.А." Credit
                ]}
                { DayOfWeek = "Среда"; Classes = [
                    makeClass "08:30–10:00" Both "Философия" "У 314" "Петрова С.В." Exam
                    makeClass "10:10–11:40" Upper "Электротехника" "У 415" "Мохов А.Г." DifferentiatedCredit
                ]}
                { DayOfWeek = "Четверг"; Classes = [
                    makeClass "08:30–10:00" Both "Инженерная психология" "У 167" "Громов П.П." Exam
                    makeClass "10:10–11:40" Lower "Теория вероятностей" "У 314" "Фомина Л.А." Credit
                    makeClass "11:50–13:20" Both "Физкультура" "Спортзал" "Отдел физвоспитания" Credit
                ]}
                { DayOfWeek = "Пятница"; Classes = [
                    makeClass "09:00–10:30" Both "Математическая логика" "У 220" "Миронов К.Е." Exam
                    makeClass "10:40–12:10" Upper "Программирование" "К 201" "Смирнов В.В." DifferentiatedCredit
                ]}
                { DayOfWeek = "Суббота"; Classes = [
                    makeClass "09:00–10:30" Both "Проектирование систем" "К 401" "Дьяконов А.С." Exam
                ]}
            ]
        }

type MainWindow() as this =
    inherit Window()

    let schedule = GroupSchedule.createSampleSchedule()
    let mutable currentDayIndex = 0
    let mutable currentWeekType = WeekType.Upper
    let lessons = ObservableCollection<ClassItem>()

    let mutable dateLabel: TextBlock = null
    let mutable fullDateLabel: TextBlock = null
    let mutable scheduleList: ItemsControl = null
    let mutable btnPrev: Button = null
    let mutable btnNext: Button = null

    do
        this.InitializeComponent()

        fullDateLabel <- this.FindControl<TextBlock>("FullDateLabel")
        dateLabel <- this.FindControl<TextBlock>("DateLabel")
        scheduleList <- this.FindControl<ItemsControl>("ScheduleList")
        btnPrev <- this.FindControl<Button>("PrevButton")
        btnNext <- this.FindControl<Button>("NextButton")

        scheduleList.ItemsSource <- lessons

        let today = DateTime.Now
        currentWeekType <- ScheduleHelpers.getWeekType today
        let todayName = ScheduleHelpers.getDayOfWeekName today

        match schedule.Days |> List.tryFindIndex (fun d -> d.DayOfWeek = todayName) with
        | Some i -> currentDayIndex <- i
        | None -> currentDayIndex <- 0

        btnPrev.Click.Add(fun _ -> this.ChangeDay(-1))
        btnNext.Click.Add(fun _ -> this.ChangeDay(1))

        this.UpdateScheduleDisplay()

    member private this.InitializeComponent() =
#if DEBUG
        this.AttachDevTools()
#endif
        AvaloniaXamlLoader.Load(this)

    member private this.ChangeDay(delta: int) =
        let total = schedule.Days.Length
        currentDayIndex <- (currentDayIndex + delta + total) % total

        if schedule.Days.[currentDayIndex].DayOfWeek = "Воскресенье" then
            currentDayIndex <- (currentDayIndex + delta + total) % total

        if currentDayIndex = 0 && delta <> 0 then
            currentWeekType <- match currentWeekType with
                               | Upper -> Lower
                               | Lower -> Upper
                               | Both -> Upper
        this.UpdateScheduleDisplay()

    member private this.UpdateScheduleDisplay() =
        lessons.Clear()

        if currentDayIndex >= 0 && currentDayIndex < schedule.Days.Length then
            let day = schedule.Days.[currentDayIndex]
            let filtered =
                day.Classes
                |> List.filter (fun c ->
                    match c.WeekType, currentWeekType with
                    | Both, _ -> true
                    | Upper, Upper -> true
                    | Lower, Lower -> true
                    | _ -> false)

            for c in filtered do
                lessons.Add(c)

            let now = DateTime.Now.AddDays(float currentDayIndex)
            let dayName = day.DayOfWeek
            let weekName = match currentWeekType with | Upper -> "верхняя" | Lower -> "нижняя" | Both -> "обе"
            let monthName = now.ToString("MMMM", CultureInfo("ru-RU"))
            let fullDate = $"{now.Day} {monthName} {now.Year} года, {dayName}, {weekName} неделя"
            fullDateLabel.Text <- fullDate
            dateLabel.Text <- $"{dayName}"
        else
            dateLabel.Text <- "Нет данных"
            fullDateLabel.Text <- ""
