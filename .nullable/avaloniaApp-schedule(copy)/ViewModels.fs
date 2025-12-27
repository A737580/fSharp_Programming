namespace avaloniaApp_fsharp_schedule

open System
open System.Collections.ObjectModel
open ReactiveUI
open Models

module ViewModels =
    
    // ViewModel для одного занятия
    type ClassItemViewModel(classInfo: ClassInfo) as this =
        inherit ReactiveObject()
        
        member _.Time = classInfo.Time
        member _.WeekType = weekTypeToString classInfo.WeekType
        member _.WeekColorBrush = weekTypeToColor classInfo.WeekType
        member _.Classroom = classInfo.Classroom
        member _.Group = classInfo.Group
        member _.Subject = classInfo.Subject
        member _.ClassType = classTypeToString classInfo.ClassType
        member _.Teacher = classInfo.Teacher
        member _.ExamType = classInfo.ExamType
        member _.ClassInfo = classInfo
        
    // ViewModel для дня
    type DayScheduleViewModel(daySchedule: DaySchedule) =
        inherit ReactiveObject()
        
        let classes = ObservableCollection<ClassItemViewModel>(
            daySchedule.Classes |> List.map ClassItemViewModel
        )
        
        member _.DayOfWeek = daySchedule.DayOfWeek
        member _.Classes = classes
        
        member this.UpdateClasses(newClasses: ClassInfo list) =
            classes.Clear()
            newClasses |> List.iter (ClassItemViewModel >> classes.Add)
    
    // Главная ViewModel
    type MainWindowViewModel() as this =
        inherit ReactiveObject()
        
        let mutable currentFilter = All
        let mutable fullSchedule: Schedule option = None
        let mutable statusText = "Расписание не загружено"
        
        let dailySchedules = ObservableCollection<DayScheduleViewModel>()
        
        // Текущая дата и неделя
        let currentDate = DateTime.Now
        let currentWeek = getCurrentWeekType currentDate
        
        let currentDateText = 
            sprintf "Сегодня: %s, %s" 
                (getDayNameRussian currentDate.DayOfWeek) 
                (currentDate.ToString("dd.MM.yyyy"))
                
        let currentWeekText = 
            sprintf "Текущая неделя: %s" (weekTypeToString currentWeek)
        
        // Команды
        let filterAllCommand = ReactiveUI.ReactiveCommand.Create(fun () -> this.ApplyFilter All)
        let filterUpperCommand = ReactiveUI.ReactiveCommand.Create(fun () -> this.ApplyFilter UpperOnly)
        let filterLowerCommand = ReactiveUI.ReactiveCommand.Create(fun () -> this.ApplyFilter LowerOnly)
        let loadScheduleCommand = ReactiveUI.ReactiveCommand.Create(fun () -> this.LoadSchedule())
        let showExamTypeCommand = ReactiveUI.ReactiveCommand.Create<ClassItemViewModel>(fun classVm -> 
            this.ShowExamType(classVm))
        
        member _.CurrentDateText = currentDateText
        member _.CurrentWeekText = currentWeekText
        member _.DailySchedules = dailySchedules
        
        member _.StatusText 
            with get() = statusText
            and set(value) = 
                this.RaiseAndSetIfChanged(&statusText, value, "StatusText") |> ignore
        
        member _.FilterAllCommand = filterAllCommand
        member _.FilterUpperCommand = filterUpperCommand
        member _.FilterLowerCommand = filterLowerCommand
        member _.LoadScheduleCommand = loadScheduleCommand
        member _.ShowExamTypeCommand = showExamTypeCommand
        
        member private this.ApplyFilter(filter: WeekFilter) =
            currentFilter <- filter
            match fullSchedule with
            | Some schedule -> this.UpdateDisplay(schedule)
            | None -> ()
            
            let filterName = match filter with
                            | All -> "все предметы"
                            | UpperOnly -> "верхняя неделя"
                            | LowerOnly -> "нижняя неделя"
            this.StatusText <- sprintf "Фильтр: %s" filterName
        
        member private this.UpdateDisplay(schedule: Schedule) =
            dailySchedules.Clear()
            
            schedule.Days
            |> List.iter (fun day ->
                let filteredClasses = 
                    day.Classes 
                    |> List.filter (fun c -> shouldShowClass currentFilter c.WeekType)
                    
                if not (List.isEmpty filteredClasses) then
                    let dayVm = DayScheduleViewModel({ 
                        DayOfWeek = day.DayOfWeek
                        Classes = filteredClasses 
                    })
                    dailySchedules.Add(dayVm)
            )
        
        member private this.LoadSchedule() =
            async {
                try
                    // Получаем окно из DataContext
                    let window = Avalonia.Application.Current.ApplicationLifetime
                                 |> function 
                                    | :? Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime as desktop -> 
                                        desktop.MainWindow
                                    | _ -> null
                    
                    if window <> null then
                        let! scheduleOpt = ScheduleImporter.importScheduleAsync(window)
                        
                        match scheduleOpt with
                        | Some schedule ->
                            fullSchedule <- Some schedule
                            this.UpdateDisplay(schedule)
                            this.StatusText <- sprintf "Расписание загружено для группы: %s" schedule.GroupName
                        | None ->
                            this.StatusText <- "Загрузка отменена"
                    else
                        this.StatusText <- "Ошибка: не удалось получить окно приложения"
                        
                with ex ->
                    this.StatusText <- sprintf "Ошибка загрузки: %s" ex.Message
            } |> Async.StartImmediate
        
        member private this.ShowExamType(classVm: ClassItemViewModel) =
            let examTypeStr = examTypeToString classVm.ExamType
            let message = sprintf "%s\n\nФорма контроля: %s" classVm.Subject examTypeStr
            
            // Получаем главное окно
            let window = Avalonia.Application.Current.ApplicationLifetime
                         |> function 
                            | :? Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime as desktop -> 
                                desktop.MainWindow
                            | _ -> null
            
            if window <> null then
                MessageBoxWindow.ShowDialog(window, message, "Информация о предмете")