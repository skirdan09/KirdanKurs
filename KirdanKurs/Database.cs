using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AttendanceApp
{
    /// <summary>
    /// Модель пользователя системы.
    /// </summary>
    public class User
    {
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Модель учебной группы.
    /// </summary>
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Course { get; set; }
        public string Specialty { get; set; } = string.Empty;
        public string Curator { get; set; } = string.Empty;
        public override string ToString() => Name;
    }

    /// <summary>
    /// Модель студента.
    /// </summary>
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int GroupId { get; set; }
        public DateTime BirthDate { get; set; }
        public string Contact { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string GroupName => DatabaseFacade.Instance.GetGroupName(GroupId);
    }

    /// <summary>
    /// Модель учебной дисциплины.
    /// </summary>
    public class Discipline
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Teacher { get; set; } = string.Empty;
        public int Hours { get; set; }
    }

    /// <summary>
    /// Модель записи о посещаемости.
    /// </summary>
    public class AttendanceRecord
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int DisciplineId { get; set; }
        public DateTime Date { get; set; }
        public string Topic { get; set; } = string.Empty;
        public int Status { get; set; }
    }

    /// <summary>
    /// Модель оценки студента.
    /// </summary>
    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int DisciplineId { get; set; }
        public int Value { get; set; }
        public DateTime Date { get; set; }
    }

    /// <summary>
    /// Паттерн Хранитель. Сохраняет и восстанавливает состояние данных.
    /// </summary>
    public class DataMemento
    {
        public List<Group> Groups { get; set; } = new();
        public List<Student> Students { get; set; } = new();
        public List<Discipline> Disciplines { get; set; } = new();
        public List<User> Users { get; set; } = new();
        public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
        public List<Grade> Grades { get; set; } = new();

        public void SaveToFile(string path)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(path, json);
        }

        public static DataMemento? LoadFromFile(string path)
        {
            if (!File.Exists(path)) return null;
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<DataMemento>(json);
        }
    }
}