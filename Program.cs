using System;
using System.Collections.Generic;
using System.Linq;

public class CourseProgress
{
    public string CourseName { get; set; }
    public double CurrentScore { get; set; }
    public List<string> CompletedTopics { get; set; } = new List<string>();
    public string CurrentTopic { get; set; }

    public void PrintProgress()
    {
        Console.WriteLine($"  Курс: {CourseName} | Бал: {CurrentScore} | Поточна тема: {CurrentTopic}");
        Console.WriteLine($"  Пройдені теми: {string.Join(", ", CompletedTopics)}");
    }
}

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Group { get; set; }

    public override bool Equals(object obj)
    {
        if (obj is Student other)
        {
            return Id == other.Id;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public override string ToString()
    {
        return $"[{Id}] {FullName} (Група: {Group})";
    }
}

public class LmsManager
{
    private Dictionary<Student, List<CourseProgress>> _database = new Dictionary<Student, List<CourseProgress>>();

    public void AddOrUpdateStudent(Student student)
    {
        if (!_database.ContainsKey(student))
        {
            _database[student] = new List<CourseProgress>();
            Console.WriteLine($"[+] Студента {student.FullName} успішно додано.");
        }
        else
        {
            var existingStudent = _database.Keys.First(s => s.Id == student.Id);
            existingStudent.FullName = student.FullName;
            existingStudent.Group = student.Group;
            Console.WriteLine($"[*] Дані студента з ID {student.Id} оновлено.");
        }
    }

    public void AddOrUpdateCourseProgress(int studentId, CourseProgress newProgress)
    {
        var student = _database.Keys.FirstOrDefault(s => s.Id == studentId);

        if (student == null)
        {
            Console.WriteLine($"[-] Помилка: Студента з ID {studentId} не знайдено.");
            return;
        }

        var courses = _database[student];
        var existingCourse = courses.FirstOrDefault(c => c.CourseName == newProgress.CourseName);

        if (existingCourse != null)
        {
            existingCourse.CurrentScore = newProgress.CurrentScore;
            existingCourse.CurrentTopic = newProgress.CurrentTopic;
            existingCourse.CompletedTopics = newProgress.CompletedTopics;
            Console.WriteLine($"[*] Прогрес курсу '{newProgress.CourseName}' для {student.FullName} оновлено.");
        }
        else
        {
            courses.Add(newProgress);
            Console.WriteLine($"[+] Курс '{newProgress.CourseName}' додано студенту {student.FullName}.");
        }
    }

    public List<Student> GetStudentsByGroup(string group)
    {
        return _database.Keys.Where(s => s.Group == group).ToList();
    }

    public Dictionary<Student, CourseProgress> FilterByCourseScore(string courseName, double minScore)
    {
        return _database
            .Where(kvp => kvp.Value.Any(c => c.CourseName == courseName && c.CurrentScore >= minScore))
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.First(c => c.CourseName == courseName)
            );
    }

    public List<KeyValuePair<Student, CourseProgress>> SortStudentsByPerformance(string courseName)
    {
        return _database
            .Where(kvp => kvp.Value.Any(c => c.CourseName == courseName))
            .OrderByDescending(kvp => kvp.Value.First(c => c.CourseName == courseName).CurrentScore)
            .Select(kvp => new KeyValuePair<Student, CourseProgress>(kvp.Key, kvp.Value.First(c => c.CourseName == courseName)))
            .ToList();
    }

    public void PrintAllRecords()
    {
        Console.WriteLine("\n=== БАЗА ДАНИХ СТУДЕНТІВ ===");
        foreach (var record in _database)
        {
            Console.WriteLine(record.Key.ToString());
            if (record.Value.Count == 0)
            {
                Console.WriteLine("  [Немає активних курсів]");
            }
            foreach (var course in record.Value)
            {
                course.PrintProgress();
            }
            Console.WriteLine(new string('-', 30));
        }
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        LmsManager manager = new LmsManager();

        var s1 = new Student { Id = 1, FullName = "Іван Петренко", Group = "КН-21" };
        var s2 = new Student { Id = 2, FullName = "Марія Коваленко", Group = "КН-21" };
        var s3 = new Student { Id = 3, FullName = "Олег Сидоренко", Group = "ПІ-22" };

        manager.AddOrUpdateStudent(s1);
        manager.AddOrUpdateStudent(s2);
        manager.AddOrUpdateStudent(s3);

        manager.AddOrUpdateCourseProgress(1, new CourseProgress
        {
            CourseName = "C# Basics",
            CurrentScore = 85.5,
            CurrentTopic = "LINQ",
            CompletedTopics = new List<string> { "Змінні", "Цикли", "Колекції" }
        });

        manager.AddOrUpdateCourseProgress(2, new CourseProgress
        {
            CourseName = "C# Basics",
            CurrentScore = 95.0,
            CurrentTopic = "Асинхронне програмування",
            CompletedTopics = new List<string> { "Змінні", "Цикли", "Колекції", "LINQ" }
        });

        manager.AddOrUpdateCourseProgress(3, new CourseProgress
        {
            CourseName = "Python",
            CurrentScore = 70.0,
            CurrentTopic = "ООП",
            CompletedTopics = new List<string> { "Синтаксис", "Функції" }
        });

        manager.PrintAllRecords();

        Console.WriteLine("\n=== Рейтинг з курсу 'C# Basics' ===");
        var topStudents = manager.SortStudentsByPerformance("C# Basics");
        foreach (var record in topStudents)
        {
            Console.WriteLine($"{record.Key.FullName} - {record.Value.CurrentScore} балів");
        }
    }
}