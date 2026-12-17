using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace AttendanceApp
{
    /// <summary>
    /// Паттерн Фасад. Работа с базой данных SQL Server
    /// </summary>
    public class DatabaseFacade
    {
        private static DatabaseFacade? _instance;
        private readonly string _connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=KirdanKurs;Trusted_Connection=True;TrustServerCertificate=True;";

        public static DatabaseFacade Instance => _instance ??= new DatabaseFacade();

        private DatabaseFacade() { }

        public List<Group> GetGroups()
        {
            var list = new List<Group>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT Id, Name, Course, Specialty, Curator FROM Groups", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Group
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Course = r.GetInt32(2),
                    Specialty = r.IsDBNull(3) ? "" : r.GetString(3),
                    Curator = r.IsDBNull(4) ? "" : r.GetString(4)
                });
            }
            return list;
        }

        public List<Student> GetStudents()
        {
            var list = new List<Student>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT Id, FullName, GroupId, BirthDate, Contact, Status FROM Students", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Student
                {
                    Id = r.GetInt32(0),
                    FullName = r.GetString(1),
                    GroupId = r.IsDBNull(2) ? 0 : r.GetInt32(2),
                    BirthDate = r.IsDBNull(3) ? DateTime.MinValue : r.GetDateTime(3),
                    Contact = r.IsDBNull(4) ? "" : r.GetString(4),
                    Status = r.IsDBNull(5) ? "" : r.GetString(5)
                });
            }
            return list;
        }

        public List<Discipline> GetDisciplines()
        {
            var list = new List<Discipline>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT Id, Code, Name, Category, Teacher, Hours, ControlType FROM Disciplines", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Discipline
                {
                    Id = r.GetInt32(0),
                    Code = r.IsDBNull(1) ? "" : r.GetString(1),
                    Name = r.GetString(2),
                    Category = r.IsDBNull(3) ? "" : r.GetString(3),
                    Teacher = r.IsDBNull(4) ? "" : r.GetString(4),
                    Hours = r.IsDBNull(5) ? 0 : r.GetInt32(5),
                    ControlType = r.IsDBNull(6) ? "" : r.GetString(6)
                });
            }
            return list;
        }

        public List<User> GetUsers()
        {
            var list = new List<User>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT Login, Password, Role, GroupName FROM Users", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new User
                {
                    Login = r.GetString(0),
                    Password = r.GetString(1),
                    Role = r.GetString(2),
                    GroupName = r.IsDBNull(3) ? "" : r.GetString(3)
                });
            }
            return list;
        }

        public List<AttendanceRecord> GetAttendanceRecords()
        {
            var list = new List<AttendanceRecord>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT Id, StudentId, DisciplineId, Date, Topic, Status FROM AttendanceRecords", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new AttendanceRecord
                {
                    Id = r.GetInt32(0),
                    StudentId = r.GetInt32(1),
                    DisciplineId = r.GetInt32(2),
                    Date = r.GetDateTime(3),
                    Topic = r.IsDBNull(4) ? "" : r.GetString(4),
                    Status = r.GetInt32(5)
                });
            }
            return list;
        }

        public List<Grade> GetGrades()
        {
            var list = new List<Grade>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT Id, StudentId, DisciplineId, Value, Date FROM Grades", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Grade
                {
                    Id = r.GetInt32(0),
                    StudentId = r.GetInt32(1),
                    DisciplineId = r.GetInt32(2),
                    Value = r.GetInt32(3),
                    Date = r.GetDateTime(4)
                });
            }
            return list;
        }

        public void AddStudent(Student student)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(
                "INSERT INTO Students (FullName, GroupId, BirthDate, Contact, Status) OUTPUT INSERTED.Id VALUES (@FullName, @GroupId, @BirthDate, @Contact, @Status)", conn);
            cmd.Parameters.AddWithValue("@FullName", student.FullName);
            cmd.Parameters.AddWithValue("@GroupId", student.GroupId);
            cmd.Parameters.AddWithValue("@BirthDate", student.BirthDate);
            cmd.Parameters.AddWithValue("@Contact", student.Contact);
            cmd.Parameters.AddWithValue("@Status", student.Status);
            student.Id = (int)cmd.ExecuteScalar()!;
        }

        public void DeleteStudent(Student student)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM Students WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", student.Id);
            cmd.ExecuteNonQuery();
        }

        public void AddGroup(Group group)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(
                "INSERT INTO Groups (Name, Course, Specialty, Curator) OUTPUT INSERTED.Id VALUES (@Name, @Course, @Specialty, @Curator)", conn);
            cmd.Parameters.AddWithValue("@Name", group.Name);
            cmd.Parameters.AddWithValue("@Course", group.Course);
            cmd.Parameters.AddWithValue("@Specialty", group.Specialty);
            cmd.Parameters.AddWithValue("@Curator", group.Curator);
            group.Id = (int)cmd.ExecuteScalar()!;
        }

        public void DeleteGroup(Group group)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM Groups WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", group.Id);
            cmd.ExecuteNonQuery();
        }

        public void AddDiscipline(Discipline discipline)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(
                "INSERT INTO Disciplines (Code, Name, Category, Teacher, Hours, ControlType) OUTPUT INSERTED.Id VALUES (@Code, @Name, @Category, @Teacher, @Hours, @ControlType)", conn);
            cmd.Parameters.AddWithValue("@Code", discipline.Code ?? "");
            cmd.Parameters.AddWithValue("@Name", discipline.Name ?? "");
            cmd.Parameters.AddWithValue("@Category", discipline.Category ?? "");
            cmd.Parameters.AddWithValue("@Teacher", discipline.Teacher ?? "");
            cmd.Parameters.AddWithValue("@Hours", discipline.Hours);
            cmd.Parameters.AddWithValue("@ControlType", discipline.ControlType ?? "");
            discipline.Id = (int)cmd.ExecuteScalar()!;
        }

        public void DeleteDiscipline(Discipline discipline)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM Disciplines WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", discipline.Id);
            cmd.ExecuteNonQuery();
        }

        public void UpdateDiscipline(Discipline discipline)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(
                "UPDATE Disciplines SET Code = @Code, Name = @Name, Category = @Category, Teacher = @Teacher, Hours = @Hours, ControlType = @ControlType WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Code", discipline.Code ?? "");
            cmd.Parameters.AddWithValue("@Name", discipline.Name ?? "");
            cmd.Parameters.AddWithValue("@Category", discipline.Category ?? "");
            cmd.Parameters.AddWithValue("@Teacher", discipline.Teacher ?? "");
            cmd.Parameters.AddWithValue("@Hours", discipline.Hours);
            cmd.Parameters.AddWithValue("@ControlType", discipline.ControlType ?? "");
            cmd.Parameters.AddWithValue("@Id", discipline.Id);
            cmd.ExecuteNonQuery();
        }

        public void AddAttendance(AttendanceRecord record)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(
                "INSERT INTO AttendanceRecords (StudentId, DisciplineId, Date, Topic, Status) VALUES (@StudentId, @DisciplineId, @Date, @Topic, @Status)", conn);
            cmd.Parameters.AddWithValue("@StudentId", record.StudentId);
            cmd.Parameters.AddWithValue("@DisciplineId", record.DisciplineId);
            cmd.Parameters.AddWithValue("@Date", record.Date);
            cmd.Parameters.AddWithValue("@Topic", record.Topic);
            cmd.Parameters.AddWithValue("@Status", record.Status);
            cmd.ExecuteNonQuery();
        }

        public void SaveGradeWithDate(int studentId, int disciplineId, int value, DateTime date)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand(
                "IF EXISTS (SELECT 1 FROM Grades WHERE StudentId = @StudentId AND DisciplineId = @DisciplineId) " +
                "UPDATE Grades SET Value = @Value, Date = @Date WHERE StudentId = @StudentId AND DisciplineId = @DisciplineId " +
                "ELSE " +
                "INSERT INTO Grades (StudentId, DisciplineId, Value, Date) VALUES (@StudentId, @DisciplineId, @Value, @Date)", conn);
            cmd.Parameters.AddWithValue("@StudentId", studentId);
            cmd.Parameters.AddWithValue("@DisciplineId", disciplineId);
            cmd.Parameters.AddWithValue("@Value", value);
            cmd.Parameters.AddWithValue("@Date", date);
            cmd.ExecuteNonQuery();
        }

        public string GetGroupName(int groupId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT Name FROM Groups WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", groupId);
            var res = cmd.ExecuteScalar();
            return res?.ToString() ?? "Неизвестно";
        }

        public List<string> GetAllTeacherNames()
        {
            var list = new List<string>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT DISTINCT Teacher FROM Disciplines WHERE Teacher IS NOT NULL", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(r.GetString(0));
            return list;
        }

        public void SaveUser(User user)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("UPDATE Users SET Password = @Password WHERE Login = @Login", conn);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Login", user.Login);
            cmd.ExecuteNonQuery();
        }

        public User? CurrentUser { get; set; }

        public void SaveState() { }
        public void Save() { }
    }
}