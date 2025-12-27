namespace avaloniaApp_fsharp_schedule

open System
open System.IO
open System.Text.Json
open System.Text.Json.Serialization
open Avalonia.Controls
open Avalonia.Platform.Storage
open Models

module ScheduleImporter =
    
    // JSON модели для десериализации
    [<CLIMutable>]
    type JsonClassInfo = {
        time: string
        weekType: string
        classroom: string
        group: string
        subject: string
        classType: string
        teacher: string
        examType: string
    }
    
    [<CLIMutable>]
    type JsonDaySchedule = {
        dayOfWeek: string
        classes: JsonClassInfo[]
    }
    
    [<CLIMutable>]
    type JsonSchedule = {
        groupName: string
        days: JsonDaySchedule[]
    }
    
    // Конвертация из JSON моделей в доменные модели
    let private parseWeekType (str: string) =
        match str.ToLower() with
        | "upper" -> Upper
        | "lower" -> Lower
        | "both" -> Both
        | _ -> Both
        
    let private parseClassType (str: string) =
        match str.ToLower() with
        | "lecture" -> Lecture
        | "practice" -> Practice
        | _ -> Lecture
        
    let private parseExamType (str: string) =
        match str.ToLower() with
        | "exam" -> Exam
        | "credit" -> Credit
        | "differentiatedcredit" -> DifferentiatedCredit
        | _ -> Credit
    
    let private convertJsonClass (jsonClass: JsonClassInfo) : ClassInfo =
        {
            Time = jsonClass.time
            WeekType = parseWeekType jsonClass.weekType
            Classroom = jsonClass.classroom
            Group = jsonClass.group
            Subject = jsonClass.subject
            ClassType = parseClassType jsonClass.classType
            Teacher = jsonClass.teacher
            ExamType = parseExamType jsonClass.examType
        }
    
    let private convertJsonDay (jsonDay: JsonDaySchedule) : DaySchedule =
        {
            DayOfWeek = jsonDay.dayOfWeek
            Classes = jsonDay.classes |> Array.map convertJsonClass |> Array.toList
        }
    
    let private convertJsonSchedule (jsonSchedule: JsonSchedule) : Schedule =
        {
            GroupName = jsonSchedule.groupName
            Days = jsonSchedule.days |> Array.map convertJsonDay |> Array.toList
        }
    
    // Чтение JSON файла
    let private readJsonFile (filePath: string) =
        async {
            try
                let! jsonContent = File.ReadAllTextAsync(filePath) |> Async.AwaitTask
                let options = JsonSerializerOptions()
                options.PropertyNameCaseInsensitive <- true
                
                let jsonSchedule = JsonSerializer.Deserialize<JsonSchedule>(jsonContent, options)
                return Ok (convertJsonSchedule jsonSchedule)
            with
            | ex -> return Error (sprintf "Ошибка чтения файла: %s" ex.Message)
        }
    
    // Открытие диалога выбора файла
    let private openFileDialogAsync (window: Window) =
        async {
            let storageProvider = window.StorageProvider
            
            let fileTypeFilter = FilePickerFileType("JSON файлы")
            fileTypeFilter.Patterns <- [| "*.json" |]
            
            let options = FilePickerOpenOptions()
            options.Title <- "Выберите файл расписания"
            options.AllowMultiple <- false
            options.FileTypeFilter <- [| fileTypeFilter |]
            
            let! files = storageProvider.OpenFilePickerAsync(options) |> Async.AwaitTask
            
            if files.Count > 0 then
                let file = files.[0]
                return Some file.Path.LocalPath
            else
                return None
        }
    
    // Главная функция импорта
    let importScheduleAsync (window: Window) =
        async {
            let! filePathOpt = openFileDialogAsync window
            
            match filePathOpt with
            | Some filePath ->
                let! result = readJsonFile filePath
                match result with
                | Ok schedule -> return Some schedule
                | Error msg ->
                    printfn "%s" msg
                    return None
            | None ->
                return None
        }
    
    // Создание примера расписания для тестирования
    let createSampleSchedule() =
        {
            GroupName = "20490"
            Days = [
                {
                    DayOfWeek = "Понедельник"
                    Classes = [
                        {
                            Time = "10:10-11:40"
                            WeekType = Both
                            Classroom = "У 167"
                            Group = "20490"
                            Subject = "Инженерная психология"
                            ClassType = Lecture
                            Teacher = "Мохов Александр Геннадьевич"
                            ExamType = Exam
                        }
                        {
                            Time = "11:50-13:20"
                            WeekType = Upper
                            Classroom = "У 415"
                            Group = "20490"
                            Subject = "Математический анализ"
                            ClassType = Practice
                            Teacher = "Иванова Мария Петровна"
                            ExamType = DifferentiatedCredit
                        }
                    ]
                }
                {
                    DayOfWeek = "Вторник"
                    Classes = [
                        {
                            Time = "08:30-10:00"
                            WeekType = Lower
                            Classroom = "К 201"
                            Group = "20490"
                            Subject = "Программирование"
                            ClassType = Lecture
                            Teacher = "Смирнов Иван Иванович"
                            ExamType = Exam
                        }
                        {
                            Time = "10:10-11:40"
                            WeekType = Both
                            Classroom = "А 305"
                            Group = "20490"
                            Subject = "Физика"
                            ClassType = Practice
                            Teacher = "Петров Петр Петрович"
                            ExamType = Credit
                        }
                    ]
                }
                {
                    DayOfWeek = "Среда"
                    Classes = [
                        {
                            Time = "13:30-15:00"
                            WeekType = Upper
                            Classroom = "У 220"
                            Group = "20490"
                            Subject = "Базы данных"
                            ClassType = Lecture
                            Teacher = "Сидоров Алексей Николаевич"
                            ExamType = Exam
                        }
                    ]
                }
                {
                    DayOfWeek = "Четверг"
                    Classes = [
                        {
                            Time = "08:30-10:00"
                            WeekType = Both
                            Classroom = "К 115"
                            Group = "20490"
                            Subject = "Английский язык"
                            ClassType = Practice
                            Teacher = "Smith Jane"
                            ExamType = DifferentiatedCredit
                        }
                    ]
                }
                {
                    DayOfWeek = "Пятница"
                    Classes = [
                        {
                            Time = "10:10-11:40"
                            WeekType = Lower
                            Classroom = "У 167"
                            Group = "20490"
                            Subject = "Философия"
                            ClassType = Lecture
                            Teacher = "Козлов Дмитрий Владимирович"
                            ExamType = Credit
                        }
                        {
                            Time = "11:50-13:20"
                            WeekType = Upper
                            Classroom = "А 402"
                            Group = "20490"
                            Subject = "Компьютерные сети"
                            ClassType = Practice
                            Teacher = "Волков Сергей Анатольевич"
                            ExamType = Exam
                        }
                    ]
                }
            ]
        }