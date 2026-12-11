using System;
using System.Collections.Generic;
using System.Linq;

namespace AttendanceApp
{
    /// <summary>
    ///Предоставляет упрощенный интерфейс для работы с данными
    /// </summary>
    public class DatabaseFacade
    {
        private static DatabaseFacade? _instance;
        private readonly string _dataFilePath = "data.json";
        private DataMemento _memento;

        public static DatabaseFacade Instance => _instance ??= new DatabaseFacade();

        private DatabaseFacade()
        {
            var loaded = DataMemento.LoadFromFile(_dataFilePath);
            _memento = loaded ?? new DataMemento();

            if (_memento.Groups.Count == 0)
            {
                InitializeDefaultData();
                SaveState();
            }
        }

        public List<Group> GetGroups() => _memento.Groups;
        public List<Student> GetStudents() => _memento.Students;
        public List<Discipline> GetDisciplines() => _memento.Disciplines;
        public List<User> GetUsers() => _memento.Users;
        public List<Grade> GetGrades() => _memento.Grades;
        public List<AttendanceRecord> GetAttendanceRecords() => _memento.AttendanceRecords;
        public User? CurrentUser { get; set; }

        public string GetGroupName(int groupId) => _memento.Groups.Find(g => g.Id == groupId)?.Name ?? "Неизвестно";

        public List<string> GetAllTeacherNames()
        {
            return _memento.Disciplines.Select(d => d.Teacher).Where(t => !string.IsNullOrWhiteSpace(t)).Distinct().ToList();
        }

        public void AddStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            student.Id = _memento.Students.Count > 0 ? _memento.Students.Max(s => s.Id) + 1 : 1;
            _memento.Students.Add(student);
            SaveState();
        }

        public void DeleteStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            _memento.Students.Remove(student);
            SaveState();
        }

        public void AddGroup(Group group)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            group.Id = _memento.Groups.Count > 0 ? _memento.Groups.Max(g => g.Id) + 1 : 1;
            _memento.Groups.Add(group);
            SaveState();
        }

        public void DeleteGroup(Group group)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            _memento.Groups.Remove(group);
            SaveState();
        }

        public void AddAttendance(AttendanceRecord record)
        {
            if (record == null) throw new ArgumentNullException(nameof(record));
            record.Id = _memento.AttendanceRecords.Count > 0 ? _memento.AttendanceRecords.Max(a => a.Id) + 1 : 1;
            _memento.AttendanceRecords.Add(record);
            SaveState();
        }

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

        public void LoadStateFromFile(string filePath)
        {
            var loaded = DataMemento.LoadFromFile(filePath);
            if (loaded != null) { _memento = loaded; SaveState(); }
            else throw new Exception("Не удалось загрузить данные из файла.");
        }

        public void SaveState() => _memento.SaveToFile(_dataFilePath);
        public void Save() => SaveState();

        private void InitializeDefaultData()
        {
            _memento.Users.Add(new User { Login = "admin", Password = "0904", Role = "Администратор", GroupName = "" });

            _memento.Groups.Add(new Group { Id = 1, Name = "3ПК1", Course = 3, Specialty = "Программирование в компьютерных системах", Curator = "Иванова А.П." });
            _memento.Groups.Add(new Group { Id = 2, Name = "3ПК2", Course = 3, Specialty = "Программирование в компьютерных системах", Curator = "Петров С.И." });
            _memento.Groups.Add(new Group { Id = 3, Name = "3СА1", Course = 3, Specialty = "Системное администрирование", Curator = "Сидорова Е.В." });
            _memento.Groups.Add(new Group { Id = 4, Name = "3СА3", Course = 3, Specialty = "Системное администрирование", Curator = "Козлов Д.А." });
            _memento.Groups.Add(new Group { Id = 5, Name = "3ВБ1", Course = 3, Specialty = "Веб-разработка", Curator = "Смирнов В.В." });
            _memento.Groups.Add(new Group { Id = 6, Name = "3ВБ3", Course = 3, Specialty = "Веб-разработка", Curator = "Федоров А.А." });
            _memento.Groups.Add(new Group { Id = 7, Name = "1ПК1", Course = 1, Specialty = "Программирование в компьютерных системах", Curator = "Николаева О.М." });
            _memento.Groups.Add(new Group { Id = 8, Name = "1БУ1", Course = 1, Specialty = "Бухгалтерский учет", Curator = "Михайлова Т.Н." });
            _memento.Groups.Add(new Group { Id = 9, Name = "2БД1", Course = 2, Specialty = "Банковское дело", Curator = "Кузнецов А.С." });

            _memento.Disciplines.Add(new Discipline { Id = 1, Code = "ОП.01", Name = "Экономика организации", Category = "Общепрофессиональные", Teacher = "Иванова А.П.", Hours = 120, ControlType = "Экзамен" });
            _memento.Disciplines.Add(new Discipline { Id = 2, Code = "ОП.02", Name = "Статистика", Category = "Общепрофессиональные", Teacher = "Петров С.И.", Hours = 90, ControlType = "Зачёт" });
            _memento.Disciplines.Add(new Discipline { Id = 3, Code = "ОП.03", Name = "Менеджмент", Category = "Общепрофессиональные", Teacher = "Сидорова Е.В.", Hours = 108, ControlType = "Экзамен" });
            _memento.Disciplines.Add(new Discipline { Id = 4, Code = "МДК.01.01", Name = "Разработка программных модулей", Category = "МДК", Teacher = "Козлов Д.А.", Hours = 250, ControlType = "Экзамен" });
            _memento.Disciplines.Add(new Discipline { Id = 5, Code = "МДК.01.02", Name = "Системное программирование", Category = "МДК", Teacher = "Смирнов В.В.", Hours = 180, ControlType = "Зачёт" });
            _memento.Disciplines.Add(new Discipline { Id = 6, Code = "МДК.03.01", Name = "Разработка мобильных приложений", Category = "МДК", Teacher = "Федоров А.А.", Hours = 160, ControlType = "Экзамен" });
            _memento.Disciplines.Add(new Discipline { Id = 7, Code = "ЕН.01", Name = "Математика", Category = "Общеобразовательные", Teacher = "Николаева О.М.", Hours = 150, ControlType = "Экзамен" });
            _memento.Disciplines.Add(new Discipline { Id = 8, Code = "ОГСЭ.01", Name = "Основы философии", Category = "Общеобразовательные", Teacher = "Михайлова Т.Н.", Hours = 48, ControlType = "Зачёт" });
            _memento.Disciplines.Add(new Discipline { Id = 9, Code = "ОП.04", Name = "Базы данных", Category = "Общепрофессиональные", Teacher = "Кузнецов А.С.", Hours = 130, ControlType = "Экзамен" });
            _memento.Disciplines.Add(new Discipline { Id = 10, Code = "ОП.05", Name = "ООП", Category = "Общепрофессиональные", Teacher = "Морозов Д.Д.", Hours = 110, ControlType = "Зачёт" });
            _memento.Disciplines.Add(new Discipline { Id = 11, Code = "ЕН.02", Name = "Информатика", Category = "Общеобразовательные", Teacher = "Федоров А.А.", Hours = 140, ControlType = "Экзамен" });
            _memento.Disciplines.Add(new Discipline { Id = 12, Code = "МДК.02.01", Name = "Web-технологии", Category = "МДК", Teacher = "Соколова Е.Ю.", Hours = 200, ControlType = "Экзамен" });
            _memento.Disciplines.Add(new Discipline { Id = 13, Code = "ОГСЭ.02", Name = "История", Category = "Общеобразовательные", Teacher = "Васильев П.П.", Hours = 56, ControlType = "Зачёт" });
            _memento.Disciplines.Add(new Discipline { Id = 14, Code = "МДК.04.01", Name = "Тестирование ПО", Category = "МДК", Teacher = "Дмитриев О.К.", Hours = 120, ControlType = "Экзамен" });

            string[] lastNames = { "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов", "Попов", "Васильев", "Соколов", "Михайлов", "Новиков", "Федоров", "Морозов", "Волков", "Алексеев", "Лебедев" };
            string[] firstNames = { "Иван", "Петр", "Сидор", "Алексей", "Дмитрий", "Сергей", "Андрей", "Николай", "Михаил", "Владимир", "Егор", "Максим", "Артем", "Илья", "Кирилл" };
            string[] patronymics = { "Иванович", "Петрович", "Сидорович", "Алексеевич", "Дмитриевич", "Сергеевич", "Андреевич", "Николаевич", "Михайлович", "Владимирович", "Егорович", "Максимович", "Артемович", "Ильич", "Кириллович" };

            Random rnd = new Random();
            int studentId = 1;

            foreach (var group in _memento.Groups)
            {
                int baseYear = 2026 - (group.Course == 1 ? 16 : group.Course == 2 ? 17 : 18);

                for (int i = 0; i < 15; i++)
                {
                    string phone = $"+7 (9{rnd.Next(10, 99)}) {rnd.Next(100, 999)}-{rnd.Next(10, 99)}-{rnd.Next(10, 99)}";
                    string status = rnd.Next(0, 10) > 8 ? "Отчислен" : "Обучается";

                    _memento.Students.Add(new Student
                    {
                        Id = studentId++,
                        FullName = $"{lastNames[rnd.Next(lastNames.Length)]} {firstNames[rnd.Next(firstNames.Length)].Substring(0, 1)}.{patronymics[rnd.Next(patronymics.Length)].Substring(0, 1)}.",
                        GroupId = group.Id,
                        BirthDate = new DateTime(baseYear, rnd.Next(1, 13), rnd.Next(1, 29)),
                        Contact = phone,
                        Status = status
                    });
                }
            }
        }
    }
}