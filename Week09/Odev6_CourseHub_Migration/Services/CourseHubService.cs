using System;
using Microsoft.EntityFrameworkCore;
using Odev5_CourseHub_Ef.Data;
using Odev5_CourseHub_Ef.Models;

namespace Odev5_CourseHub_Ef.Services;

public class CourseHubService
{
    private readonly AppDbContext _appDbContext;

    public CourseHubService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public void EnsureDatabaseCreated()
    {
        _appDbContext.Database.EnsureCreated();
    }

    public void AddInstructor(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName)
            || string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("İsim yada Email boş olamaz");
            return;
        }

        bool emailExists = _appDbContext.Instructor.Any(i => i.Email == email);
        if (emailExists)
        {
            Console.WriteLine("Bu e-posta zaten kayıtlı.");
            return;
        }

        Instructor instructor = new()
        {
            Name = fullName,
            Email = email
        };

        _appDbContext.Instructor.Add(instructor);
        _appDbContext.SaveChanges();

        Console.WriteLine("Eğitmen başarıyla eklendi.");
    }

    public void AddCourse(string title, int instructorId, decimal price, int capacity, string level)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Kurs başlığı boş olamaz.");
            return;
        }

        if (price < 0)
        {
            Console.WriteLine("Fiyat negatif olamaz.");
            return;
        }

        if (capacity <= 0)
        {
            Console.WriteLine("Kontenjan 0'dan büyük olmalıdır.");
            return;
        }

        if (level != "Başlangıç" && level != "Orta" && level != "İleri")
        {
            Console.WriteLine("Geçersiz kurs seviyesi.");
            return;
        }

        Instructor? instructor = _appDbContext.Instructor.Find(instructorId);

        if (instructor == null)
        {
            Console.WriteLine("Eğitmen bulunamadı.");
            return;
        }

        Course? course = new()
        {

            Title = title,
            InstructorId = instructorId,
            Price = price,
            Capacity = capacity,
            Level = level,
            IsPublished = false
        };
        _appDbContext.Courses.Add(course);
        _appDbContext.SaveChanges();

        Console.WriteLine("Kurs taslak olarak eklendi.");
    }

    public async Task PublishCourse(int courseId)
    {
        Course? course = _appDbContext.Courses.Find(courseId);

        if (course == null)
        {
            Console.WriteLine("Kurs bulunamadı.");
            return;
        }

        if (course.IsPublished)
        {
            Console.WriteLine("Kurs zaten yayında.");
            return;
        }

        course.IsPublished = true;

        _appDbContext.SaveChanges();

        Console.WriteLine("Kurs başarıyla yayına alındı.");
    }

    public void RegisterStudent(string fullName, string email, string? city)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("Öğrenci adı veya email boş olamaz.");
            return;
        }

        bool emailExists = _appDbContext.Students.Any(s => s.Email == email);

        if (emailExists)
        {
            Console.WriteLine("Bu e-posta zaten kayıtlı.");
            return;
        }

        Student student = new()
        {
            FullName = fullName,
            Email = email,
            City = string.IsNullOrWhiteSpace(city) ? null : city,
            JoinedAt = DateTime.Now
        };

        _appDbContext.Students.Add(student);
        _appDbContext.SaveChanges();

        Console.WriteLine("Öğrenci başarıyla kaydedildi.");
    }

    public void Enroll(int studentId, int courseId)
    {
        Student? student = _appDbContext.Students.Find(studentId);

        if (student == null)
        {
            Console.WriteLine("Öğrenci bulunamadı.");
            return;
        }

        Course? course = _appDbContext.Courses.Find(courseId);

        if (course == null)
        {
            Console.WriteLine("Öğrenci bulunamadı.");
            return;
        }

        if (!course.IsPublished)
        {
            Console.WriteLine("Bu kurs henüz yayında değil.");
            return;
        }

        bool alreadyEnrolled = _appDbContext.Enrollments.Any(e =>
            e.StudentId == studentId && e.CourseId == courseId
        );

        if (alreadyEnrolled)
        {
            Console.WriteLine("Öğrenci bu kursa zaten kayıtlı.");
            return;
        }

        int enrolledCount = _appDbContext.Enrollments.Count(e =>
            e.CourseId == courseId
        );

        if (enrolledCount >= course.Capacity)
        {

            Console.WriteLine("Kursun kontenjanı dolu.");
            return;
        }

        Enrollment enrollment = new()
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrolledAt = DateTime.Now
        };

        _appDbContext.Enrollments.Add(enrollment);
        _appDbContext.SaveChanges();

        Console.WriteLine("Öğrenci kursa başarıyla kaydedildi.");
    }

    public void ListCourses()
    {
        List<Course> courses = _appDbContext.Courses
         .Include(c => c.Instructor)
         .Include(c => c.Enrollments)
         .ToList();

        foreach (Course course in courses)
        {
            int enrolledCount = course.Enrollments.Count;

            string status = "";

            if (!course.IsPublished)
            {
                status = "[TASLAK]";
            }
            else if (enrolledCount >= course.Capacity)
            {
                status = "[DOLU]";
            }

            Console.WriteLine(
                $"[{course.Id}] {course.Title} — {course.Instructor?.Name} | " +
                $"{course.Level} | {course.Price} TL | " +
                $"{enrolledCount}/{course.Capacity} kontenjan {status}");
        }
    }

    public void ListEnrollmentsOfStudent(int studentId)
    {
        Student? student = _appDbContext.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                    .ThenInclude(c => c.Instructor)
            .FirstOrDefault(s => s.Id == studentId);

        if (student == null)
        {
            Console.WriteLine("Öğrenci bulunamadı.");
            return;
        }

        if (student.Enrollments.Count == 0)
        {
            Console.WriteLine("Öğrencinin kayıt olduğu kurs bulunmuyor.");
            return;
        }

        Console.WriteLine($"Öğrenci: {student.FullName}");

        foreach (Enrollment enrollment in student.Enrollments)
        {
            string score = enrollment.Score?.ToString() ?? "-";

            Console.WriteLine(
                $"{enrollment.Course?.Title} | " +
                $"{enrollment.Course?.Instructor?.Name} | " +
                $"Puan: {score}");
        }
    }

    public void SetScore(int enrollmentId, int score)
    {
        if (score < 0 || score > 100)
        {
            Console.WriteLine("Puan 0 ile 100 arasında olmalıdır.");
            return;
        }

        Enrollment? enrollment = _appDbContext.Enrollments.Find(enrollmentId);

        if (enrollment == null)
        {
            Console.WriteLine("Kayıt bulunamadı.");
            return;
        }

        enrollment.Score = score;

        _appDbContext.SaveChanges();

        Console.WriteLine("Puan başarıyla kaydedildi.");
    }

    public void ShowCourseAverage(int courseId)
    {
        Course? course = _appDbContext.Courses.Find(courseId);
        if (course == null)
        {
            Console.WriteLine("Kurs bulunamadı.");
            return;
        }

        List<int> scores = _appDbContext.Enrollments
            .Where(e => e.CourseId == courseId && e.Score != null)
            .Select(e => e.Score!.Value)
            .ToList();

        if (!scores.Any())
        {
            Console.WriteLine("Henüz puan yok.");
            return;
        }

        double avg = scores.Average();
        Console.WriteLine($"{course.Title} ortalama puanı: {avg:F2}");
    }

    public void DeleteCourse(int courseId)
    {
         Course? course = _appDbContext.Courses.Find(courseId);

    if (course == null)
    {
        Console.WriteLine("Kurs bulunamadı.");
        return;
    }

    bool hasEnrollments = _appDbContext.Enrollments.Any(e =>
        e.CourseId == courseId);

    if (hasEnrollments)
    {
        Console.WriteLine("Önce kayıtlar iptal edilmeli.");
        return;
    }

    _appDbContext.Courses.Remove(course);
    _appDbContext.SaveChanges();

    Console.WriteLine("Kurs silindi.");
    }

public void ShowInstructorReport()
{
    var report = _appDbContext.Instructor
        .Select(i => new
        {
            InstructorName = i.Name,

            CourseCount = i.Courses.Count(),

            PotentialIncome = i.Courses.Sum(c =>
                c.Price * c.Enrollments.Count)
        })
        .ToList();

    foreach (var item in report)
    {
        Console.WriteLine(
            $"Eğitmen: {item.InstructorName} | " +
            $"Kurs Sayısı: {item.CourseCount} | " +
            $"Potansiyel Gelir: {item.PotentialIncome:N2} TL");
    }
}
}
