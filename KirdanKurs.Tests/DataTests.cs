using System;
using System.Linq;
using AttendanceApp;
using Xunit;

namespace KirdanKurs.Tests
{
    /// <summary>
    /// Модульные тесты для проверки работы с базой данных.
    /// </summary>
    public class DataTests
    {
        /// <summary>
        /// Проверяет, что список групп не пустой.
        /// </summary>
        [Fact]
        public void GetGroups_ShouldReturnNotEmpty()
        {
            var groups = DatabaseFacade.Instance.GetGroups();
            Assert.NotEmpty(groups);
        }

        /// <summary>
        /// Проверяет, что список студентов не пустой.
        /// </summary>
        [Fact]
        public void GetStudents_ShouldReturnNotEmpty()
        {
            var students = DatabaseFacade.Instance.GetStudents();
            Assert.NotEmpty(students);
        }

        /// <summary>
        /// Проверяет, что список дисциплин не пустой.
        /// </summary>
        [Fact]
        public void GetDisciplines_ShouldReturnNotEmpty()
        {
            var disciplines = DatabaseFacade.Instance.GetDisciplines();
            Assert.NotEmpty(disciplines);
        }

        /// <summary>
        /// Проверяет добавление и удаление группы.
        /// </summary>
        [Fact]
        public void AddAndDeleteGroup_ShouldWork()
        {
            var group = new Group
            {
                Name = "Тестовая группа",
                Course = 1,
                Specialty = "Тест",
                Curator = "Тест"
            };

            DatabaseFacade.Instance.AddGroup(group);
            Assert.Contains(DatabaseFacade.Instance.GetGroups(), g => g.Name == "Тестовая группа");

            DatabaseFacade.Instance.DeleteGroup(group);
            Assert.DoesNotContain(DatabaseFacade.Instance.GetGroups(), g => g.Name == "Тестовая группа");
        }

        /// <summary>
        /// Проверяет добавление и удаление студента.
        /// </summary>
        [Fact]
        public void AddAndDeleteStudent_ShouldWork()
        {
            var group = DatabaseFacade.Instance.GetGroups().First();
            var student = new Student
            {
                FullName = "Тестов Тест Тестович",
                GroupId = group.Id,
                BirthDate = DateTime.Now,
                Contact = "+7 (999) 000-00-00",
                Status = "Обучается"
            };

            DatabaseFacade.Instance.AddStudent(student);
            Assert.Contains(DatabaseFacade.Instance.GetStudents(), s => s.FullName == "Тестов Тест Тестович");

            DatabaseFacade.Instance.DeleteStudent(student);
            Assert.DoesNotContain(DatabaseFacade.Instance.GetStudents(), s => s.FullName == "Тестов Тест Тестович");
        }

        /// <summary>
        /// Проверяет получение списка преподавателей.
        /// </summary>
        [Fact]
        public void GetAllTeacherNames_ShouldReturnNotEmpty()
        {
            var teachers = DatabaseFacade.Instance.GetAllTeacherNames();
            Assert.NotEmpty(teachers);
        }

        /// <summary>
        /// Проверяет получение списка пользователей.
        /// </summary>
        [Fact]
        public void GetUsers_ShouldReturnNotEmpty()
        {
            var users = DatabaseFacade.Instance.GetUsers();
            Assert.NotEmpty(users);
        }
    }
}