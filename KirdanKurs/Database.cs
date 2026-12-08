using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AttendanceApp
{
    /// <summary>
    /// Модель пользователя системы (преподаватель или студент).
    /// </summary>
    public class User
    {
        /// <summary>
        /// Логин пользователя
        /// </summary>
        public string Login { get; set; } = string.Empty;

        /// <summary>
        /// Пароль пользователя
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Роль пользователя (Преподаватель или Студент)
        /// </summary>
        public string Role { get; set; } = string.Empty;

        ///<summary>
        /// Название группы 
        ///</summary>
        public string GroupName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Учебная группа
    /// </summary>
    public class Group
    {
        /// <summary>
        /// Уникальный идентификатор группы
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название группы
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Возвращает название группы для отображения в списках
        /// </summary>
        public override string ToString() => Name;
    }

    /// <summary>
    /// Модель студента
    /// </summary>
    public class Student
    {
        /// <summary>
        /// Уникальный идентификатор студента
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// ФИО студента
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Идентификатор группы, к которой относится студент
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Название группы
        ///</summary>
        public string GroupName => DatabaseFacade.Instance.GetGroupName(GroupId);
    }

    /// <summary>
    /// Модель учебной дисциплины
    /// </summary>
    public class Discipline
    {
        /// <summary>
        /// Уникальный идентификатор дисциплины
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Код дисциплины
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Название дисциплины
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Категория дисциплины МДК, Общепрофессиональные и т.д
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// ФИО преподавателя, ведущего дисциплину
        /// </summary>
        public string Teacher { get; set; } = string.Empty;

        /// <summary>
        /// Кол-во часов по дисциплине
        /// </summary>
        public int Hours { get; set; }
    }

    /// <summary>
    /// Записи о посещаемости с расширенными статусами
    /// </summary>
    public class AttendanceRecord
    {
        /// <summary>
        /// Уникальный идентификатор записи
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор студента
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// Идентификатор дисциплины
        /// </summary>
        public int DisciplineId { get; set; }

        /// <summary>
        /// Дата занятия
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Тема занятия
        /// </summary>
        public string Topic { get; set; } = string.Empty;

        /// <summary>
        /// Статус посещаемости: 0 - Присутствовал, 1 - Уважительная причина, 2 - Неуважительная причина, 3 - Опоздал
        /// </summary>
        public int Status { get; set; }
    }

    /// <summary>
    /// Оценки студента по дисциплине
    /// </summary>
    public class Grade
    {
        /// <summary>
        /// Уникальный идентификатор оценки
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор студента
        /// </summary>
        public int StudentId { get; set; }

        /// <summary>
        /// Идентификатор дисциплины
        /// </summary>
        public int DisciplineId { get; set; }

        /// <summary>
        /// Значение оценки
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Дата выставления оценки
        /// </summary>
        public DateTime Date { get; set; }
    }

    /// <summary>
    /// Сохраняет и восстанавливает состояние данных приложения
    /// </summary>
    public class DataMemento
    {
        /// <summary>
        /// Список групп
        /// </summary>
        public List<Group> Groups { get; set; } = new();

        /// <summary>Список студентов.</summary>
        public List<Student> Students { get; set; } = new();

        /// <summary>
        /// Список дисциплин
        /// </summary>
        public List<Discipline> Disciplines { get; set; } = new();

        /// <summary>Список пользователей.</summary>
        public List<User> Users { get; set; } = new();

        /// <summary>
        /// Список записей о посещаемости
        /// </summary>
        public List<AttendanceRecord> AttendanceRecords { get; set; } = new();

        /// <summary>
        /// Список оценок
        /// </summary>
        public List<Grade> Grades { get; set; } = new();

        /// <summary>
        /// Сохраняет текущее состояние данных в JSON-файл
        /// </summary>
        public void SaveToFile(string path)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(path, json);
        }

        /// <summary>
        /// Загружает состояние данных из JSON-файла
        /// </summary>
        public static DataMemento? LoadFromFile(string path)
        {
            if (!File.Exists(path)) return null;
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<DataMemento>(json);
        }
    }
}