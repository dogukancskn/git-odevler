using Odev5_CourseHub_Ef.Data;
using Odev5_CourseHub_Ef.Services;

AppDbContext context = new AppDbContext();
CourseHubService service = new CourseHubService(context);

service.EnsureDatabaseCreated();

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n=== CourseHub (EF Core) ===");
    Console.WriteLine("1  - Eğitmen ekle");
    Console.WriteLine("2  - Kurs ekle (taslak)");
    Console.WriteLine("3  - Kursu yayına al");
    Console.WriteLine("4  - Öğrenci kaydet");
    Console.WriteLine("5  - Kursa kayıt yap");
    Console.WriteLine("6  - Kursları listele");
    Console.WriteLine("7  - Öğrencinin kayıtlarını göster");
    Console.WriteLine("8  - Puan gir");
    Console.WriteLine("9  - Kurs ortalama puanı");
    Console.WriteLine("10 - Kurs sil");
    Console.WriteLine("11 - Eğitmen raporu");
    Console.WriteLine("0  - Çıkış");

    Console.Write("Seçiminiz: ");
    string input = Console.ReadLine() ?? "";

    if (!int.TryParse(input, out int choice))
    {
        Console.WriteLine("Geçerli bir sayı giriniz.");
        continue;
    }

    switch (choice)
    {
        case 1:
        {
            Console.Write("Eğitmen adı: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("E-posta: ");
            string email = Console.ReadLine() ?? "";

            service.AddInstructor(name, email);
            break;
        }

        case 2:
        {
            Console.Write("Kurs başlığı: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Eğitmen Id: ");
            string instructorInput = Console.ReadLine() ?? "";

            if (!int.TryParse(instructorInput, out int instructorId))
            {
                Console.WriteLine("Geçersiz eğitmen Id.");
                break;
            }

            Console.Write("Fiyat: ");
            string priceInput = Console.ReadLine() ?? "";

            if (!decimal.TryParse(priceInput, out decimal price))
            {
                Console.WriteLine("Geçersiz fiyat.");
                break;
            }

            Console.Write("Kontenjan: ");
            string capacityInput = Console.ReadLine() ?? "";

            if (!int.TryParse(capacityInput, out int capacity))
            {
                Console.WriteLine("Geçersiz kontenjan.");
                break;
            }

            Console.Write("Seviye (Başlangıç/Orta/İleri): ");
            string level = Console.ReadLine() ?? "";

            service.AddCourse(title, instructorId, price, capacity, level);
            break;
        }

        case 3:
        {
            Console.Write("Yayına alınacak kurs Id: ");
            string inputId = Console.ReadLine() ?? "";

            if (!int.TryParse(inputId, out int courseId))
            {
                Console.WriteLine("Geçersiz kurs Id.");
                break;
            }

            service.PublishCourse(courseId);
            break;
        }

        case 4:
        {
            Console.Write("Öğrenci adı: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("E-posta: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Şehir: ");
            string city = Console.ReadLine() ?? "";

            service.RegisterStudent(name, email, city);
            break;
        }

        case 5:
        {
            Console.Write("Öğrenci Id: ");
            string studentInput = Console.ReadLine() ?? "";

            if (!int.TryParse(studentInput, out int studentId))
            {
                Console.WriteLine("Geçersiz öğrenci Id.");
                break;
            }

            Console.Write("Kurs Id: ");
            string courseInput = Console.ReadLine() ?? "";

            if (!int.TryParse(courseInput, out int courseId))
            {
                Console.WriteLine("Geçersiz kurs Id.");
                break;
            }

            service.Enroll(studentId, courseId);
            break;
        }

        case 6:
        {
            service.ListCourses();
            break;
        }

        case 7:
        {
            Console.Write("Öğrenci Id: ");
            string inputId = Console.ReadLine() ?? "";

            if (!int.TryParse(inputId, out int studentId))
            {
                Console.WriteLine("Geçersiz öğrenci Id.");
                break;
            }

            service.ListEnrollmentsOfStudent(studentId);
            break;
        }

        case 8:
        {
            Console.Write("Enrollment Id: ");
            string enrollmentInput = Console.ReadLine() ?? "";

            if (!int.TryParse(enrollmentInput, out int enrollmentId))
            {
                Console.WriteLine("Geçersiz kayıt Id.");
                break;
            }

            Console.Write("Puan (0-100): ");
            string scoreInput = Console.ReadLine() ?? "";

            if (!int.TryParse(scoreInput, out int score))
            {
                Console.WriteLine("Geçersiz puan.");
                break;
            }

            service.SetScore(enrollmentId, score);
            break;
        }

        case 9:
        {
            Console.Write("Kurs Id: ");
            string inputId = Console.ReadLine() ?? "";

            if (!int.TryParse(inputId, out int courseId))
            {
                Console.WriteLine("Geçersiz kurs Id.");
                break;
            }

            service.ShowCourseAverage(courseId);
            break;
        }

        case 10:
        {
            Console.Write("Silinecek kurs Id: ");
            string inputId = Console.ReadLine() ?? "";

            if (!int.TryParse(inputId, out int courseId))
            {
                Console.WriteLine("Geçersiz kurs Id.");
                break;
            }

            service.DeleteCourse(courseId);
            break;
        }

        case 11:
        {
            service.ShowInstructorReport();
            break;
        }

        case 0:
        {
            isRunning = false;
            Console.WriteLine("Programdan çıkılıyor.");
            break;
        }

        default:
        {
            Console.WriteLine("Geçersiz menü seçimi.");
            break;
        }
    }
}

context.Dispose();