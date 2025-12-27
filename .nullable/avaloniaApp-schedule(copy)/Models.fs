namespace avaloniaApp_fsharp_schedule

open System

module Models =
    
    // Тип недели
    type WeekType =
        | Upper
        | Lower
        | Both
        
    // Тип занятия
    type ClassType =
        | Lecture
        | Practice
        
    // Тип экзамена/зачета
    type ExamType =
        | Exam
        | DifferentiatedCredit
        | Credit
        
    // Фильтр для отображения
    type WeekFilter =
        | All
        | UpperOnly
        | LowerOnly
    
    // Модель одного занятия
    type ClassInfo = {
        Time: string              // "10:10-11:40"
        WeekType: WeekType        // Upper/Lower/Both
        Classroom: string         // "У 167"
        Group: string             // "20490"
        Subject: string           // "Инженерная психология"
        ClassType: ClassType      // Lecture/Practice
        Teacher: string           // "Мохов Александр Геннадьевич"
        ExamType: ExamType        // Exam/Credit/DifferentiatedCredit
    }
    
    // День недели с занятиями
    type DaySchedule = {
        DayOfWeek: string
        Classes: ClassInfo list
    }
    
    // Полное расписание
    type Schedule = {
        GroupName: string
        Days: DaySchedule list
    }
    
    // Вспомогательные функции
    let weekTypeToString = function
        | Upper -> "Верхняя"
        | Lower -> "Нижняя"
        | Both -> "Обе"
        
    let classTypeToString = function
        | Lecture -> "Лекция"
        | Practice -> "Практика"
        
    let examTypeToString = function
        | Exam -> "Экзамен"
        | DifferentiatedCredit -> "Дифференцированный зачет"
        | Credit -> "Зачет"
        
    let weekTypeToColor = function
        | Upper -> "#9B59B6"
        | Lower -> "#E67E22"
        | Both -> "#16A085"
        
    // Проверка, должно ли занятие отображаться при данном фильтре
    let shouldShowClass (filter: WeekFilter) (weekType: WeekType) =
        match filter, weekType with
        | All, _ -> true
        | UpperOnly, Upper -> true
        | UpperOnly, Both -> true
        | LowerOnly, Lower -> true
        | LowerOnly, Both -> true
        | _ -> false
        
    // Получение текущей недели (простая реализация: четная/нечетная неделя года)
    let getCurrentWeekType (date: DateTime) =
        let weekOfYear = System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
            date, 
            System.Globalization.CalendarWeekRule.FirstDay, 
            DayOfWeek.Monday)
        if weekOfYear % 2 = 0 then Upper else Lower
        
    // Русские названия дней недели
    let getDayNameRussian (dayOfWeek: DayOfWeek) =
        match dayOfWeek with
        | DayOfWeek.Monday -> "Понедельник"
        | DayOfWeek.Tuesday -> "Вторник"
        | DayOfWeek.Wednesday -> "Среда"
        | DayOfWeek.Thursday -> "Четверг"
        | DayOfWeek.Friday -> "Пятница"
        | DayOfWeek.Saturday -> "Суббота"
        | DayOfWeek.Sunday -> "Воскресенье"
        | _ -> ""