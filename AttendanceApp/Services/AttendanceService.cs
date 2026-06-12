using System;
using System.Collections.Generic;
using System.Linq;
using AttendanceApp.Models;

namespace AttendanceApp.Services
{
    public class AttendanceService
    {
        private List<Student> students = new List<Student>();
        private List<AttendanceRecord> attendances = new List<AttendanceRecord>();
        private int nextStudentId = 1;
        private int nextAttendanceId = 1;

        public event Action<string> DataChanged;

        // Добавление студента
        public void AddStudent(string firstName, string lastName, string groupName)
        {
            var student = new Student
            {
                Id = nextStudentId++,
                FirstName = firstName,
                LastName = lastName,
                GroupName = groupName
            };
            students.Add(student);
            DataChanged?.Invoke($"Студент {student.FullName} добавлен (ID: {student.Id})");
        }

        // Получить всех студентов
        public List<Student> GetAllStudents() => students.ToList();

        // Найти студента по ID
        public Student GetStudentById(int id) => students.FirstOrDefault(s => s.Id == id);

        // Фильтр по группе
        public List<Student> GetStudentsByGroup(string groupName)
        {
            if (string.IsNullOrWhiteSpace(groupName)) return students.ToList();
            return students.Where(s => s.GroupName.Contains(groupName)).ToList();
        }

        // Удалить студента (и его посещаемость)
        public bool DeleteStudent(int id)
        {
            var student = GetStudentById(id);
            if (student == null) return false;
            attendances.RemoveAll(a => a.StudentId == id);
            students.Remove(student);
            DataChanged?.Invoke($"Студент {student.FullName} удален");
            return true;
        }

        // Отметить посещаемость
        public void MarkAttendance(int studentId, DateTime date, bool isPresent)
        {
            var student = GetStudentById(studentId);
            if (student == null)
            {
                DataChanged?.Invoke("Студент не найден");
                return;
            }

            var existing = attendances.FirstOrDefault(a => a.StudentId == studentId && a.Date.Date == date.Date);
            if (existing != null)
            {
                existing.IsPresent = isPresent;
                DataChanged?.Invoke($"Изменена посещаемость {student.FullName} за {date:dd.MM.yyyy}: {(isPresent ? "Был" : "Не был")}");
            }
            else
            {
                var record = new AttendanceRecord
                {
                    Id = nextAttendanceId++,
                    StudentId = studentId,
                    Date = date.Date,
                    IsPresent = isPresent
                };
                attendances.Add(record);
                DataChanged?.Invoke($"Отмечен {student.FullName} за {date:dd.MM.yyyy}: {(isPresent ? "Присутствовал" : "Отсутствовал")}");
            }
        }

        // Получить посещаемость студента
        public List<AttendanceRecord> GetAttendanceByStudent(int studentId) =>
            attendances.Where(a => a.StudentId == studentId).ToList();

        // Процент посещаемости студента
        public double GetAttendancePercent(int studentId)
        {
            var records = attendances.Where(a => a.StudentId == studentId).ToList();
            if (records.Count == 0) return 0;
            return (double)records.Count(r => r.IsPresent) / records.Count * 100;
        }

        // Статистика студента
        public (int total, int present, double percent) GetStudentStats(int studentId)
        {
            var records = GetAttendanceByStudent(studentId);
            int total = records.Count;
            int present = records.Count(r => r.IsPresent);
            double percent = total == 0 ? 0 : (double)present / total * 100;
            return (total, present, percent);
        }

        // Тестовые данные
        public void AddTestData()
        {
            AddStudent("Иван", "Иванов", "П-41");
            AddStudent("Мария", "Петрова", "П-41");
            AddStudent("Алексей", "Сидоров", "П-42");
            AddStudent("Елена", "Кузнецова", "П-41");
            AddStudent("Дмитрий", "Смирнов", "П-42");

            MarkAttendance(1, new DateTime(2026, 6, 1), true);
            MarkAttendance(1, new DateTime(2026, 6, 2), true);
            MarkAttendance(1, new DateTime(2026, 6, 3), false);
            MarkAttendance(2, new DateTime(2026, 6, 1), true);
            MarkAttendance(2, new DateTime(2026, 6, 2), true);
            MarkAttendance(3, new DateTime(2026, 6, 1), false);
            MarkAttendance(3, new DateTime(2026, 6, 2), true);
            MarkAttendance(4, new DateTime(2026, 6, 1), true);
        }
    }
}