namespace avaloniaApp_fsharp_schedule

open System
open System.Collections.ObjectModel
open System.Globalization
open System.IO
open Avalonia
open Avalonia.Controls
open Avalonia.Markup.Xaml
open Avalonia.Interactivity
open System.Text.Json

// === Типы данных ===
type WeekType = Upper | Lower | Both
type ClassType = Lecture | Practice
type ExamType = Exam | Credit | DifferentiatedCredit

type ClassItem = {
    Time: string
    WeekType: WeekType
    Classroom: string
    Group: string
    Subject: string
    ClassType: ClassType
    Teacher: string
    ExamType: ExamType
} with
    member this.ExamTypeString =
        match this.ExamType with
        | Exam -> "Экзамен"
        | Credit -> "Зачёт"
        | DifferentiatedCredit -> "Дифференцированный зачёт"

    member this.ClassTypeString =
        match this.ClassType with
        | Lecture -> "Лекция"
        | Practice -> "Практика"

type DaySchedule = {
    DayOfWeek: string
    Classes: ClassItem list
}

type GroupSchedule = {
    GroupName: string
    Days: DaySchedule list
}

// === Вспомогательные функции ===
module ScheduleHelpers =
    let weekReversed = true // если true — меняем местами

    let getWeekType (date: DateTime) =
        let weekNum =
            CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstDay, DayOfWeek.Monday)
        let isEven = weekNum % 2 = 0
        match weekReversed, isEven with
        | true, true -> Upper
        | true, false -> Lower
        | false, true -> Lower
        | false, false -> Upper

    let getWeekName = function
        | Upper -> "Верхняя"
        | Lower -> "Нижняя"
        | Both -> "Обе"

    let getDayOfWeekName (date: DateTime) =
        match date.DayOfWeek with
        | DayOfWeek.Monday -> "Понедельник"
        | DayOfWeek.Tuesday -> "Вторник"
        | DayOfWeek.Wednesday -> "Среда"
        | DayOfWeek.Thursday -> "Четверг"
        | DayOfWeek.Friday -> "Пятница"
        | DayOfWeek.Saturday -> "Суббота"
        | DayOfWeek.Sunday -> "Воскресенье"
        | _ -> "Неизвестно"

    // ИСПРАВЛЕНО: Вынесено форматирование даты, чтобы избежать ошибки FS3373
    let getFullDateString (date: DateTime) weekType =
        let ru = CultureInfo("ru-RU")
        let dayName = getDayOfWeekName date
        let formattedDate = date.ToString("dd MMMM yyyy года", ru)
        $"{formattedDate}, {dayName}, {getWeekName weekType} неделя"


// === Встроенный JSON ===
module EmbeddedSchedule =
    open System.Text.Json

    // Типы для десериализации (имена полей должны совпадать с JSON)
    type ClassItemJson = {
        time: string
        weekType: string
        classroom: string
        group: string
        subject: string
        classType: string
        teacher: string
        examType: string
    }

    type DayScheduleJson = {
        dayOfWeek: string
        classes: ClassItemJson list
    }

    type ScheduleJson = {
        groupName: string
        days: DayScheduleJson list
    }

    let inlineScheduleJson = """
{
  "groupName": "20490",
  "days": [
    {
      "dayOfWeek": "Понедельник",
      "classes": [
        { "time": "10:10-11:40", "weekType": "Both", "classroom": "У 167", "group": "20490", "subject": "Инженерная психология", "classType": "Lecture", "teacher": "Мохов Александр Геннадьевич", "examType": "Exam" },
        { "time": "11:50-13:20", "weekType": "Upper", "classroom": "Конгресс-Центр 427", "group": "20490", "subject": "Инженерная психология (ПЗ)", "classType": "Practice", "teacher": "Мохов Александр Геннадьевич", "examType": "DifferentiatedCredit" },
        { "time": "11:50-13:20", "weekType": "Lower", "classroom": "У 416", "group": "20490", "subject": "Сети и телекоммуникации (ЛК)", "classType": "Lecture", "teacher": "Акуленок Ирина Николаевна", "examType": "Exam" },
        { "time": "14:00-15:30", "weekType": "Both", "classroom": "У 416", "group": "20490", "subject": "Сети и телекоммуникации", "classType": "Lecture", "teacher": "Акуленок Ирина Николаевна", "examType": "Exam" },
        { "time": "15:40-17:10", "weekType": "Both", "classroom": "У 416", "group": "20490", "subject": "Сети и телекоммуникации", "classType": "Practice", "teacher": "Акуленок Ирина Николаевна", "examType": "DifferentiatedCredit" }
      ]
    },
    {
      "dayOfWeek": "Вторник",
      "classes": [
        { "time": "08:30-10:00", "weekType": "Both", "classroom": "Конгресс-Центр 306", "group": "20490", "subject": "Функциональное и логическое программирование", "classType": "Lecture", "teacher": "Петров Олег Николаевич", "examType": "Exam" },
        { "time": "10:10-11:40", "weekType": "Upper", "classroom": "Конгресс-Центр 306", "group": "20490", "subject": "ФЛП (Лаб.)", "classType": "Practice", "teacher": "Петров Олег Николаевич", "examType": "DifferentiatedCredit" },
        { "time": "10:10-11:40", "weekType": "Lower", "classroom": "Конгресс-Центр 306", "group": "20490", "subject": "ФЛП (ЛК)", "classType": "Lecture", "teacher": "Петров Олег Николаевич", "examType": "Exam" },
        { "time": "11:50-13:20", "weekType": "Both", "classroom": "Конгресс-Центр 306", "group": "20490", "subject": "Системы искусственного интеллекта", "classType": "Practice", "teacher": "Петров Олег Николаевич", "examType": "DifferentiatedCredit" }
      ]
    },
    {
      "dayOfWeek": "Среда",
      "classes": [
        { "time": "08:30-10:00", "weekType": "Both", "classroom": "У 415", "group": "20490", "subject": "Цифровые технологии в ЖЦМТ", "classType": "Lecture", "teacher": "Акуленок Ирина Николаевна", "examType": "Exam" },
        { "time": "10:10-11:40", "weekType": "Both", "classroom": "Б 508", "group": "20490", "subject": "Управление качеством", "classType": "Practice", "teacher": "Мальцева Юлия Евгеньевна", "examType": "Credit" },
        { "time": "11:50-13:20", "weekType": "Both", "classroom": "Б 401", "group": "20490", "subject": "Управление качеством (ЛК)", "classType": "Lecture", "teacher": "Мальцева Юлия Евгеньевна", "examType": "Credit" },
        { "time": "14:00-15:30", "weekType": "Both", "classroom": "У 415", "group": "20490", "subject": "Цифровые технологии в ЖЦМТ (ПЗ)", "classType": "Practice", "teacher": "Акуленок Ирина Николаевна", "examType": "DifferentiatedCredit" }
      ]
    },
    {
      "dayOfWeek": "Четверг",
      "classes": [
        { "time": "08:30-10:00", "weekType": "Both", "classroom": "А ВУЦ", "group": "20490", "subject": "Военная подготовка (офицеры запаса)", "classType": "Lecture", "teacher": "Не указан", "examType": "Credit" }
      ]
    },
    {
      "dayOfWeek": "Пятница",
      "classes": [
        { "time": "08:30-10:00", "weekType": "Both", "classroom": "Конгресс-Центр 307", "group": "20490", "subject": "Системы искусственного интеллекта (ПЗ)", "classType": "Practice", "teacher": "Петров Олег Николаевич", "examType": "DifferentiatedCredit" },
        { "time": "10:10-11:40", "weekType": "Both", "classroom": "Конгресс-Центр 307", "group": "20490", "subject": "Системы искусственного интеллекта (ЛК)", "classType": "Lecture", "teacher": "Петров Олег Николаевич", "examType": "Exam" },
        { "time": "11:50-13:20", "weekType": "Both", "classroom": "У 435", "group": "20490", "subject": "Прикладная информатика", "classType": "Lecture", "teacher": "Дубин Марат Мухаметханович", "examType": "Exam" },
        { "time": "14:00-15:30", "weekType": "Both", "classroom": "У 440", "group": "20490", "subject": "Инженерная психология (ПЗ)", "classType": "Practice", "teacher": "Мохов Александр Геннадьевич", "examType": "DifferentiatedCredit" },
        { "time": "15:40-17:10", "weekType": "Both", "classroom": "У 414", "group": "20490", "subject": "Прикладная информатика (ПЗ)", "classType": "Practice", "teacher": "Дубин Марат Мухаметханович", "examType": "Credit" }
      ]
    },
    {
      "dayOfWeek": "Суббота",
      "classes": [
        { "time": "10:10-11:40", "weekType": "Both", "classroom": "Конгресс-Центр 207", "group": "20490", "subject": "Защита информации (ЛК)", "classType": "Lecture", "teacher": "Гарькушев Александр Юрьевич", "examType": "Exam" },
        { "time": "10:10-11:40", "weekType": "Both", "classroom": "У 518", "group": "20490", "subject": "Технико-экономическое обоснование проектов", "classType": "Practice", "teacher": "Марченко Сергей Сергеевич", "examType": "DifferentiatedCredit" },
        { "time": "14:00-15:30", "weekType": "Both", "classroom": "Конгресс-Центр 207", "group": "20490", "subject": "Защита информации (ПЗ)", "classType": "Practice", "teacher": "Гарькушев Александр Юрьевич", "examType": "DifferentiatedCredit" }
      ]
    }
  ]
}
"""

    let loadInlineSchedule () =
        try
            let options = JsonSerializerOptions(PropertyNameCaseInsensitive = true)
            // Используем ScheduleJson для десериализации, т.к. ее поля соответствуют JSON
            let parsed = JsonSerializer.Deserialize<ScheduleJson>(inlineScheduleJson, options)
            parsed
        with ex ->
            printfn "Ошибка при загрузке JSON: %s" ex.Message
            Unchecked.defaultof<ScheduleJson>


// === Главное окно ===
type MainWindow() as this =
    inherit Window()
    let lessons = ObservableCollection<ClassItem>()
    let mutable dateLabel: TextBlock = null
    let mutable fullDateLabel: TextBlock = null
    let mutable scheduleList: ItemsControl = null
    let mutable statusLabel: TextBlock = null
    let mutable btnPrev: Button = null
    let mutable btnNext: Button = null

    // Используем тип EmbeddedSchedule.ScheduleJson, т.к. он соответствует десериализованным данным
    let mutable schedule: EmbeddedSchedule.ScheduleJson option = None
    let mutable currentDate = DateTime.Now
    let mutable currentWeekType = ScheduleHelpers.getWeekType DateTime.Now

    do
        this.InitializeComponent()

        dateLabel <- this.FindControl<TextBlock>("DateLabel")
        fullDateLabel <- this.FindControl<TextBlock>("FullDateLabel")
        scheduleList <- this.FindControl<ItemsControl>("ScheduleList")
        statusLabel <- this.FindControl<TextBlock>("StatusLabel")
        btnPrev <- this.FindControl<Button>("PrevButton")
        btnNext <- this.FindControl<Button>("NextButton")

        scheduleList.ItemsSource <- lessons

        btnPrev.Click.Add(fun _ -> this.ChangeDay(-1))
        btnNext.Click.Add(fun _ -> this.ChangeDay(1))

        let s = EmbeddedSchedule.loadInlineSchedule()
        schedule <- Some s

        // Очищенный код инициализации
        if s.groupName <> null then
            printfn "✅ Загружено расписание группы %s" s.groupName
        else
            printfn "❌ Не удалось загрузить встроенное расписание"

        this.UpdateScheduleDisplay()

    member private this.InitializeComponent() =
#if DEBUG
        this.AttachDevTools()
#endif
        AvaloniaXamlLoader.Load(this)

    member private this.ChangeDay(delta: int) =
        let mutable newDate = currentDate.AddDays(float delta)
        
        // Добавляем цикл, чтобы пропустить Воскресенье (DayOfWeek.Sunday)
        while newDate.DayOfWeek = DayOfWeek.Sunday do
            newDate <- newDate.AddDays(float delta)

        currentDate <- newDate
        currentWeekType <- ScheduleHelpers.getWeekType currentDate
        this.UpdateScheduleDisplay()

    member private this.UpdateScheduleDisplay() =
        lessons.Clear()

        match schedule with
        | None -> statusLabel.Text <- "Нет данных о расписании"
        | Some s ->
            let dayName = ScheduleHelpers.getDayOfWeekName currentDate
            let dayOpt = s.days |> List.tryFind (fun d -> d.dayOfWeek = dayName)

            fullDateLabel.Text <- ScheduleHelpers.getFullDateString currentDate currentWeekType
            dateLabel.Text <- $"{dayName} / {ScheduleHelpers.getWeekName currentWeekType} неделя"

            match dayOpt with
            | Some day when day.classes.IsEmpty -> statusLabel.Text <- "Сегодня выходной!"
            | Some day ->
                let filtered =
                    day.classes
                    |> List.filter (fun cls ->
                        // ИСПРАВЛЕНО: Явное преобразование строкового cls.weekType в WeekType для сравнения
                        let classWeekType =
                            match cls.weekType with
                            | "Upper" -> Some Upper
                            | "Lower" -> Some Lower
                            | "Both" -> Some Both
                            | _ -> None
                        
                        match classWeekType, currentWeekType with
                        | Some Both, _ -> true
                        | Some Upper, Upper -> true
                        | Some Lower, Lower -> true
                        | _ -> false)

                if filtered.IsEmpty then
                    statusLabel.Text <- "Сегодня выходной!"
                else
                    // Конвертация из JSON-типа в F# ClassItem (для привязки к ItemsControl)
                    for cls in filtered do
                        lessons.Add {
                            Time = cls.time
                            WeekType =
                                match cls.weekType with
                                | "Upper" -> Upper
                                | "Lower" -> Lower
                                | _ -> Both // По умолчанию Both
                            Classroom = cls.classroom
                            Group = cls.group
                            Subject = cls.subject
                            ClassType =
                                match cls.classType with
                                | "Lecture" -> Lecture
                                | _ -> Practice // По умолчанию Practice
                            Teacher = cls.teacher
                            ExamType =
                                match cls.examType with
                                | "Exam" -> Exam
                                | "DifferentiatedCredit" -> DifferentiatedCredit
                                | _ -> Credit // По умолчанию Credit
                        }
                    statusLabel.Text <- ""
            | None -> statusLabel.Text <- "Сегодня выходной!"