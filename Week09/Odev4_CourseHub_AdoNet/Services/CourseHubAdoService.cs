using System;
using Microsoft.Data.SqlClient;
using Odev4_CourseHub_AdoNet.Models;

namespace Odev4_CourseHub_AdoNet.Services;

public class CourseHubAdoService
{
    private readonly string _connectionString = "Data Source=localhost,1400;Initial Catalog=CourseHubDb;User ID=sa;Password=Doki1978;Trust Server Certificate=True;";


    public List<CourseListItem> GetPublishedCourses()
    {
        List<CourseListItem> courses = new();

        using SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
        SELECT
            c.Id,
            c.Title,
            i.Name AS InstructorName,
            c.Price,
            c.Level,
            COUNT(e.Id) AS EnrolledCount,
            c.Capacity
        FROM Courses c
        INNER JOIN Instructors i ON c.InstructorId = i.Id
        LEFT JOIN Enrollments e ON c.Id = e.CourseId
        WHERE c.IsPublished = 1
        GROUP BY
            c.Id,
            c.Title,
            i.Name,
            c.Price,
            c.Level,
            c.Capacity
        ORDER BY c.Title;";

        using var command = new SqlCommand(query, connection);

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            CourseListItem course = new()
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                InstructorName = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Level = reader.GetString(4),
                EnrolledCount = reader.GetInt32(5),
                Capacity = reader.GetInt32(6)
            };

            courses.Add(course);
        }

        return courses;
    }

    public List<CourseListItem> SearchCoursesByTitle(string keyword)
    {
        List<CourseListItem> courses = new();

        using SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
        SELECT
            c.Id,
            c.Title,
            i.Name AS InstructorName,
            c.Price,
            c.Level,
            COUNT(e.Id) AS EnrolledCount,
            c.Capacity
        FROM Courses c
        INNER JOIN Instructors i ON c.InstructorId = i.Id
        LEFT JOIN Enrollments e ON c.Id = e.CourseId
        WHERE c.IsPublished = 1
          AND c.Title LIKE @keyword
        GROUP BY
            c.Id,
            c.Title,
            i.Name,
            c.Price,
            c.Level,
            c.Capacity
        ORDER BY c.Title;";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@keyword", keyword);

        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            CourseListItem course = new()
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                InstructorName = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Level = reader.GetString(4),
                EnrolledCount = reader.GetInt32(5),
                Capacity = reader.GetInt32(6)
            };

            courses.Add(course);
        }

        return courses;

    }

    public string GetAverageScoreText(int courseId)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
        SELECT AVG(Score)
        FROM Enrollments
        WHERE CourseId = @courseId;";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@courseId", courseId);

        object? score = command.ExecuteScalar();
        if (score == null || score == DBNull.Value)
        {
            return "Henüz Puan Yok";
        }

        decimal average = Convert.ToDecimal(score);

        return average.ToString("0.00");
    }

    public int AddStudent(string fullName, string email, string? city)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
        INSERT INTO Students (Name, Email, City)
        OUTPUT inserted.Id
        VALUES (@name, @email, @city);";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@name", fullName);
        command.Parameters.AddWithValue("@email", email);

        command.Parameters.AddWithValue("@city", string.IsNullOrWhiteSpace(city) ? DBNull.Value : city);

        try
        {
            object result = command.ExecuteScalar()!;

            return Convert.ToInt32(result);
        }
        catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
        {
            Console.WriteLine("Bu e-posta zaten kayıtlı.");
            return -1;
        }
    }

    public void Enroll(int studentId, int courseId)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();

        // 1. Öğrenci kontrolü
        string studentQuery = @"
        SELECT COUNT(*)
        FROM Students
        WHERE Id = @studentId;";

        using SqlCommand studentCommand = new SqlCommand(studentQuery, connection);
        studentCommand.Parameters.AddWithValue("@studentId", studentId);

        int studentExist = Convert.ToInt32(studentCommand.ExecuteScalar());

        if (studentExist == 0)
        {
            Console.WriteLine("Öğrenci bulunamadı.");
            return;
        }

        string courseQuery = @"
        SELECT IsPublished, Capacity
        FROM Courses
        WHERE Id = @courseId;";

        using SqlCommand courseCommand = new SqlCommand(courseQuery, connection);
        studentCommand.Parameters.AddWithValue("@courseId", courseId);

        using SqlDataReader courseReader = courseCommand.ExecuteReader();
        if (!courseReader.Read())
        {
            Console.WriteLine("Kurs bulunamadı.");
            return;
        }

        bool isPublished = courseReader.GetBoolean(0);
        int capacity = courseReader.GetInt32(1);

        courseReader.Close();
        if (!isPublished)
        {
            Console.WriteLine("Bu kurs yayında değil.");
            return;
        }


        string enrollmentQuery = @"
        SELECT COUNT(*)
        FROM Enrollments
        WHERE StudentId = @studentId
          AND CourseId = @courseId;";

        using SqlCommand enrollmentCommand = new SqlCommand(enrollmentQuery, connection);

        enrollmentCommand.Parameters.AddWithValue("@studentId", studentId);
        enrollmentCommand.Parameters.AddWithValue("@courseId", courseId);

        int alreadyEnrolled = Convert.ToInt32(enrollmentCommand.ExecuteScalar());

        if (alreadyEnrolled > 0)
        {
            Console.WriteLine("Öğrenci bu kursa zaten kayıtlı.");
            return;
        }

        string countQuery = @"
        SELECT COUNT(*)
        FROM Enrollments
        WHERE CourseId = @courseId;";

        using SqlCommand countCommand = new SqlCommand(countQuery, connection);
        countCommand.Parameters.AddWithValue("@courseId", courseId);

        int enrolledCount = Convert.ToInt32(countCommand.ExecuteScalar());

        if (enrolledCount >= capacity)
        {
            Console.WriteLine("Kurs kontenjanı dolu.");
            return;
        }

        string insertQuery = @"
        INSERT INTO Enrollments (StudentId, CourseId)
        VALUES (@studentId, @courseId);";

        using SqlCommand insertCommand = new SqlCommand(insertQuery, connection);

        insertCommand.Parameters.AddWithValue("@studentId", studentId);
        insertCommand.Parameters.AddWithValue("@courseId", courseId);

        int affectedRows = insertCommand.ExecuteNonQuery();

        if (affectedRows > 0)
        {
            Console.WriteLine("Kursa kayıt başarıyla oluşturuldu.");
        }
    }

    public void SetScore(int enrollmentId, int score)
    {
        if (score < 0 || score > 100)
        {
            Console.WriteLine("Puan 0 ile 100 arasında olmalıdır.");
            return;
        }

        using SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
        UPDATE Enrollments
        SET Score = @score
        WHERE Id = @enrollmentId;";

        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@score", score);
        command.Parameters.AddWithValue("@studentId", enrollmentId);

        int affectedRows = command.ExecuteNonQuery();

        if (affectedRows == 0)
        {
            Console.WriteLine("Kayıt bulunamadı.");
        }
        else
        {
            Console.WriteLine("Puan başarıyla güncellendi.");
        }
    }

    public void CancelEnrollment(int enrollmentId)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();

        string query = @"
        DELETE FROM Enrollments
        WHERE Id = @enrollmentId;";

        using SqlCommand command = new SqlCommand(query, connection);

        int affectedRows = command.ExecuteNonQuery();

        if (affectedRows == 0)
        {
            Console.WriteLine("Kayıt bulunamadı.");
        }
        else
        {
            Console.WriteLine($"{affectedRows} kayıt iptal edildi.");
        }
    }


    public List<CourseListItem> UnsafeSearchCoursesByTitle(string keyword)
    {
        List<CourseListItem> courses = new List<CourseListItem>();

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            string sql = "SELECT Id, Title FROM Courses WHERE Title LIKE '%"
                         + keyword + "%'";

            SqlCommand command = new SqlCommand(sql, connection);

            connection.Open();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                CourseListItem course = new CourseListItem();

                course.Id = reader.GetInt32(0);
                course.Title = reader.GetString(1);

                courses.Add(course);
            }

            reader.Close();
        }

        return courses;
    }
}
