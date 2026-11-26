using Microsoft.Data.SqlClient;
using Odev4_CourseHub_AdoNet.Models;
using Odev4_CourseHub_AdoNet.Services;

CourseHubAdoService service = new();

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("=== CourseHub (ADO.NET) ===");
    Console.WriteLine("1 - Yayındaki kursları listele");
    Console.WriteLine("2 - Kurs ara");
    Console.WriteLine("3 - Öğrenci ekle");
    Console.WriteLine("4 - Kursa kayıt yap");
    Console.WriteLine("5 - Puan gir");
    Console.WriteLine("6 - Kaydı iptal et");
    Console.WriteLine("7 - Kurs ortalama puanı");
    Console.WriteLine("9 - [DENEY] Güvensiz arama");
    Console.WriteLine("0 - Çıkış");
    Console.Write("Seçiminiz: ");

    string? input = Console.ReadLine();

    if (int.TryParse(input, out int choice))
    {
        try
        {
            switch (choice)
            {
                case 1:
                    {
                        List<CourseListItem> courses = service.GetPublishedCourses();

                        if (courses.Count == 0)
                        {
                            Console.WriteLine("Yayında kurs bulunamadı.");
                        }
                        else
                        {
                            foreach (CourseListItem course in courses)
                            {
                                PrintCourse(course);
                            }
                        }

                        break;
                    }

                case 2:
                    {
                        Console.Write("Aranacak kurs adı: ");
                        string keyword = Console.ReadLine() ?? string.Empty;

                        List<CourseListItem> courses =
                            service.SearchCoursesByTitle(keyword);

                        if (courses.Count == 0)
                        {
                            Console.WriteLine("Kurs bulunamadı.");
                        }
                        else
                        {
                            foreach (CourseListItem course in courses)
                            {
                                PrintCourse(course);
                            }
                        }

                        break;
                    }

                case 3:
                    {
                        Console.Write("Öğrenci adı: ");
                        string fullName = Console.ReadLine() ?? string.Empty;

                        Console.Write("E-posta: ");
                        string email = Console.ReadLine() ?? string.Empty;

                        Console.Write("Şehir (boş bırakılabilir): ");
                        string? cityInput = Console.ReadLine();

                        string? city = string.IsNullOrWhiteSpace(cityInput)
                            ? null
                            : cityInput.Trim();

                        int studentId = service.AddStudent(fullName, email, city);

                        if (studentId != -1)
                        {
                            Console.WriteLine(
                                $"Öğrenci başarıyla eklendi. Id: {studentId}");
                        }

                        break;
                    }

                case 4:
                    {
                        Console.Write("Öğrenci Id: ");
                        string? studentInput = Console.ReadLine();

                        if (int.TryParse(studentInput, out int studentId))
                        {
                            Console.Write("Kurs Id: ");
                            string? courseInput = Console.ReadLine();

                            if (int.TryParse(courseInput, out int courseId))
                            {
                                service.Enroll(studentId, courseId);
                            }
                            else
                            {
                                Console.WriteLine("Geçerli bir kurs Id giriniz.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Geçerli bir öğrenci Id giriniz.");
                        }

                        break;
                    }

                case 5:
                    {
                        Console.Write("Kayıt Id: ");
                        string? enrollmentInput = Console.ReadLine();

                        if (int.TryParse(enrollmentInput, out int enrollmentId))
                        {
                            Console.Write("Puan (0-100): ");
                            string? scoreInput = Console.ReadLine();

                            if (int.TryParse(scoreInput, out int score))
                            {
                                service.SetScore(enrollmentId, score);
                            }
                            else
                            {
                                Console.WriteLine("Geçerli bir puan giriniz.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Geçerli bir kayıt Id giriniz.");
                        }

                        break;
                    }

                case 6:
                    {
                        Console.Write("Silinecek kayıt Id: ");
                        string? enrollmentInput = Console.ReadLine();

                        if (int.TryParse(enrollmentInput, out int enrollmentId))
                        {
                            service.CancelEnrollment(enrollmentId);
                        }
                        else
                        {
                            Console.WriteLine("Geçerli bir kayıt Id giriniz.");
                        }

                        break;
                    }

                case 7:
                    {
                        Console.Write("Kurs Id: ");
                        string? courseInput = Console.ReadLine();

                        if (int.TryParse(courseInput, out int courseId))
                        {
                            string averageScore =
                                service.GetAverageScoreText(courseId);

                            Console.WriteLine(
                                $"Kurs ortalama puanı: {averageScore}");
                        }
                        else
                        {
                            Console.WriteLine("Geçerli bir kurs Id giriniz.");
                        }

                        break;
                    }

                case 9:
                    {
                        Console.Write("Aranacak kurs adı: ");
                        string keyword = Console.ReadLine() ?? "";

                        List<CourseListItem> courses =
                            service.UnsafeSearchCoursesByTitle(keyword);

                        if (courses.Count == 0)
                        {
                            Console.WriteLine("Kurs bulunamadı.");
                        }
                        else
                        {
                            foreach (CourseListItem course in courses)
                            {
                                Console.WriteLine(
                                    $"{course.Id} - {course.Title}");
                            }
                        }

                        break;
                    }

                case 0:
                    {
                        isRunning = false;
                        Console.WriteLine("Program kapatılıyor...");
                        break;
                    }

                default:
                    {
                        Console.WriteLine("Menüde olmayan bir seçim yaptınız.");
                        break;
                    }
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine("Veritabanı işlemi sırasında hata oluştu.");

            if (ex.Number == -1 || ex.Number == 2 || ex.Number == 53)
            {
                Console.WriteLine(
                    "SQL Server bağlantısı kurulamadı. " +
                    "Bağlantı bilgilerini kontrol edin.");
            }
            else
            {
                Console.WriteLine($"SQL hata numarası: {ex.Number}");
                Console.WriteLine($"Hata detayı: {ex.Message}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Beklenmeyen bir hata oluştu: {ex.Message}");
        }
    }
    else
    {
        Console.WriteLine("Menü seçimi için geçerli bir sayı giriniz.");
    }
}


static void PrintCourse(CourseListItem course)
{
    Console.WriteLine("----------------------------------");
    Console.WriteLine($"Id          : {course.Id}");
    Console.WriteLine($"Kurs        : {course.Title}");
    Console.WriteLine($"Eğitmen    : {course.InstructorName}");
    Console.WriteLine($"Fiyat       : {course.Price:N2} TL");
    Console.WriteLine($"Seviye     : {course.Level}");
    Console.WriteLine($"Kayıt       : {course.EnrolledCount}/{course.Capacity}");
    Console.WriteLine("----------------------------------");
}

/*
Güvensiz sorguya ' OR 1=1 -- girdisini verdiğimde 
SQL sorgusunun yapısı değişti ve koşul her kayıt için doğru hale geldiğinden 
tüm kurslar listelendi.
*/