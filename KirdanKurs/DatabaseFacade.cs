using System;
using System.Collections.Generic;
using System.Linq;

namespace AttendanceApp
{
    /// <summary>
    ///  Предоставляет упрощенный интерфейс для работы с данными приложения
    /// </summary>
    public class DatabaseFacade
    {
        private static DatabaseFacade? _instance;
        private readonly string _dataFilePath = "data.json";
        private DataMemento _memento;

     
        public static DatabaseFacade Instance => _instance ??= new DatabaseFacade();

        /// <summary>
        /// Загружает данные из файла или создает начальные данные
        /// </summary>
        private DatabaseFacade()
        {
            var loaded = DataMemento.LoadFromFile(_dataFilePath);
            _memento = loaded ?? new DataMemento();
            if (_memento.Groups.Count == 0) { InitializeDefaultData(); SaveState(); }
        }

        /// <summary>
        /// Возвращает список всех групп
        /// </summary>
        public List<Group> GetGroups() => _memento.Groups;

        /// <summary>
        /// Возвращает список всех студентов
        /// </summary>
        public List<Student> GetStudents() => _memento.Students;

        /// <summary>
        /// Возвращает список всех дисциплин
        /// </summary>
        public List<Discipline> GetDisciplines() => _memento.Disciplines;

        /// <summary>
        /// Возвращает список всех пользователей
        /// </summary>
        public List<User> GetUsers() => _memento.Users;

        /// <summary>
        /// Возвращает список всех оценок
        /// </summary>
        public List<Grade> GetGrades() => _memento.Grades;

        /// <summary>
        /// Текущий авторизованный пользователь
        /// </summary>
        public User? CurrentUser { get; set; }

        /// <summary>
        /// Возвращает название группы по её идентификатору
        /// </summary>
        public string GetGroupName(int groupId) => _memento.Groups.Find(g => g.Id == groupId)?.Name ?? "Неизвестно";

        /// <summary>
        /// Возвращает список ФИО всех преподавателей, ведущих дисциплины
        /// </summary>
        public List<string> GetAllTeacherNames()
        {
            return _memento.Disciplines
                .Select(d => d.Teacher)
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// Добавляет нового студента в бд
        /// </summary>
        public void AddStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            student.Id = _memento.Students.Count > 0 ? _memento.Students.Max(s => s.Id) + 1 : 1;
            _memento.Students.Add(student);
            SaveState();
        }

        /// <summary>
        /// Удаляет студента из бд
        /// </summary>
        public void DeleteStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            _memento.Students.Remove(student);
            SaveState();
        }

        /// <summary>
        /// Добавляет новую группу в бд
        /// </summary>
        public void AddGroup(Group group)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            group.Id = _memento.Groups.Count > 0 ? _memento.Groups.Max(g => g.Id) + 1 : 1;
            _memento.Groups.Add(group);
            SaveState();
        }

        /// <summary>
        /// Удаляет группу из бд
        /// </summary>
        public void DeleteGroup(Group group)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            _memento.Groups.Remove(group);
            SaveState();
        }

        /// <summary>
        /// Добавляет запись о посещаемости в бд
        /// </summary>
        public void AddAttendance(AttendanceRecord record)
        {
            if (record == null) throw new ArgumentNullException(nameof(record));
            record.Id = _memento.AttendanceRecords.Count > 0 ? _memento.AttendanceRecords.Max(a => a.Id) + 1 : 1;
            _memento.AttendanceRecords.Add(record);
            SaveState();
        }

        /// <summary>
        /// Добавляет или обновляет оценку студента с указанной датой
        /// </summary>
        public void SaveGradeWithDate(int studentId, int disciplineId, int value, DateTime date)
        {
            var existingGrade = _memento.Grades.FirstOrDefault(g => g.StudentId == studentId && g.DisciplineId == disciplineId);
            if (existingGrade != null)
            {
                existingGrade.Value = value;
                existingGrade.Date = date;
            }
            else
            {
                _memento.Grades.Add(new Grade
                {
                    Id = _memento.Grades.Count > 0 ? _memento.Grades.Max(g => g.Id) + 1 : 1,
                    StudentId = studentId,
                    DisciplineId = disciplineId,
                    Value = value,
                    Date = date
                });
            }
            SaveState();
        }

        /// <summary>
        /// Загружает данные из указанного JSON-файла и сохраняет как текущее состояние
        /// </summary>
        public void LoadStateFromFile(string filePath)
        {
            var loaded = DataMemento.LoadFromFile(filePath);
            if (loaded != null) { _memento = loaded; SaveState(); }
            else throw new Exception("Не удалось загрузить данные из файла.");
        }
        /// <summary>
        /// Возвращает список всех записей о посещаемости
        /// </summary>
        public List<AttendanceRecord> GetAttendanceRecords() => _memento.AttendanceRecords;

        /// <summary>
        /// Сохраняет текущее состояние в файл
        /// </summary>
        private void SaveState() => _memento.SaveToFile(_dataFilePath);

        /// <summary>
        /// Инициализирует бд начальными демонстрационными данными
        /// </summary>
        private void InitializeDefaultData()
        {
            _memento.Groups.Add(new Group { Id = 1, Name = "3ПК1" });
            _memento.Groups.Add(new Group { Id = 2, Name = "3ПК2" });
            _memento.Groups.Add(new Group { Id = 3, Name = "3СА1" });
            _memento.Groups.Add(new Group { Id = 4, Name = "3СА3" });
            _memento.Groups.Add(new Group { Id = 5, Name = "3ВБ1" });
            _memento.Groups.Add(new Group { Id = 6, Name = "3ВБ3" });
            _memento.Groups.Add(new Group { Id = 7, Name = "1ПК1" });
            _memento.Groups.Add(new Group { Id = 8, Name = "1БУ1" });
            _memento.Groups.Add(new Group { Id = 9, Name = "2БД1" });

            _memento.Disciplines.Add(new Discipline { Id = 1, Code = "ОП.01", Name = "Экономика организации", Category = "Общепрофессиональные", Teacher = "Иванова А.П.", Hours = 120 });
            _memento.Disciplines.Add(new Discipline { Id = 2, Code = "ОП.02", Name = "Статистика", Category = "Общепрофессиональные", Teacher = "Петров С.И.", Hours = 90 });
            _memento.Disciplines.Add(new Discipline { Id = 3, Code = "ОП.03", Name = "Менеджмент", Category = "Общепрофессиональные", Teacher = "Сидорова Е.В.", Hours = 108 });
            _memento.Disciplines.Add(new Discipline { Id = 4, Code = "МДК.01.01", Name = "Разработка программных модулей", Category = "МДК", Teacher = "Козлов Д.А.", Hours = 250 });
            _memento.Disciplines.Add(new Discipline { Id = 5, Code = "МДК.01.02", Name = "Системное программирование", Category = "МДК", Teacher = "Смирнов В.В.", Hours = 180 });
            _memento.Disciplines.Add(new Discipline { Id = 6, Code = "МДК.03.01", Name = "Разработка мобильных приложений", Category = "МДК", Teacher = "Федоров А.А.", Hours = 160 });
            _memento.Disciplines.Add(new Discipline { Id = 7, Code = "ЕН.01", Name = "Математика", Category = "Общеобразовательные", Teacher = "Николаева О.М.", Hours = 150 });
            _memento.Disciplines.Add(new Discipline { Id = 8, Code = "ОГСЭ.01", Name = "Основы философии", Category = "Общеобразовательные", Teacher = "Михайлова Т.Н.", Hours = 48 });
            _memento.Disciplines.Add(new Discipline { Id = 9, Code = "ОП.04", Name = "Базы данных", Category = "Общепрофессиональные", Teacher = "Кузнецов А.С.", Hours = 130 });
            _memento.Disciplines.Add(new Discipline { Id = 10, Code = "ОП.05", Name = "ООП", Category = "Общепрофессиональные", Teacher = "Морозов Д.Д.", Hours = 110 });
            _memento.Disciplines.Add(new Discipline { Id = 11, Code = "ЕН.02", Name = "Информатика", Category = "Общеобразовательные", Teacher = "Федоров А.А.", Hours = 140 });
            _memento.Disciplines.Add(new Discipline { Id = 12, Code = "МДК.02.01", Name = "Web-технологии", Category = "МДК", Teacher = "Соколова Е.Ю.", Hours = 200 });
            _memento.Disciplines.Add(new Discipline { Id = 13, Code = "ОГСЭ.02", Name = "История", Category = "Общеобразовательные", Teacher = "Васильев П.П.", Hours = 56 });
            _memento.Disciplines.Add(new Discipline { Id = 14, Code = "МДК.04.01", Name = "Тестирование ПО", Category = "МДК", Teacher = "Дмитриев О.К.", Hours = 120 });

            string[] lastNames = { "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов", "Попов", "Васильев", "Соколов", "Михайлов", "Новиков", "Федоров", "Морозов", "Волков", "Алексеев", "Лебедев" };
            string[] firstNames = { "Иван", "Петр", "Сидор", "Алексей", "Дмитрий", "Сергей", "Андрей", "Николай", "Михаил", "Владимир", "Егор", "Максим", "Артем", "Илья", "Кирилл" };
            string[] patronymics = { "Иванович", "Петрович", "Сидорович", "Алексеевич", "Дмитриевич", "Сергеевич", "Андреевич", "Николаевич", "Михайлович", "Владимирович", "Егорович", "Максимович", "Артемович", "Ильич", "Кириллович" };

            Random rnd = new Random();
            int studentId = 1;

            foreach (var group in _memento.Groups)
            {
                for (int i = 0; i < 15; i++)
                {
                    _memento.Students.Add(new Student
                    {
                        Id = studentId++,
                        FullName = $"{lastNames[rnd.Next(lastNames.Length)]} {firstNames[rnd.Next(firstNames.Length)].Substring(0, 1)}.{patronymics[rnd.Next(patronymics.Length)].Substring(0, 1)}.",
                        GroupId = group.Id
                    });
                }
            }
        }
    }
}