USE CourseHubDb;
GO

DELETE FROM Enrollments;
DELETE FROM Courses;
DELETE FROM Students;
DELETE FROM Instructors;
GO

DBCC CHECKIDENT ('Enrollments', RESEED, 0);
DBCC CHECKIDENT ('Courses', RESEED, 0);
DBCC CHECKIDENT ('Students', RESEED, 0);
DBCC CHECKIDENT ('Instructors', RESEED, 0);
GO

ALTER TABLE Students
ADD City NVARCHAR(100) NULL;
GO

INSERT INTO Instructors (Name, Email)
VALUES
    (N'Ayşe Demir', N'ayse.demir@coursehub.com'),
    (N'Mehmet Kaya', N'mehmet.kaya@coursehub.com'),
    (N'Elif Yılmaz', N'elif.yilmaz@coursehub.com'),
    (N'Burak Çelik', N'burak.celik@coursehub.com');
GO

INSERT INTO Students (Name, Email, City)
VALUES
    (N'Can Arslan', N'can@coursehub.com', N'Antalya'),
    (N'Zeynep Şahin', N'zeynep@coursehub.com', N'İstanbul'),
    (N'Emre Yıldız', N'emre@coursehub.com', N'Ankara'),
    (N'Deniz Koç', N'deniz@coursehub.com', NULL),
    (N'Merve Aydın', N'merve@coursehub.com', N'İzmir'),
    (N'Kerem Öz', N'kerem@coursehub.com', NULL),
    (N'Selin Kurt', N'selin@coursehub.com', N'Antalya'),
    (N'Onur Polat', N'onur@coursehub.com', N'Bursa');
GO

INSERT INTO Courses
    (Title, Description, InstructorId, Price, Capacity, Level, IsPublished)
VALUES
    (N'SQL Temelleri', N'SQL başlangıç eğitimi', 1, 500, 3, N'Başlangıç', 1),
    (N'C# Programlama', N'C# programlama temelleri', 1, 1200, 10, N'Başlangıç', 0),
    (N'Web Geliştirme', N'HTML CSS ve JavaScript', 1, 1000, 12, N'Başlangıç', 1),
    (N'İleri SQL', N'İleri SQL teknikleri', 2, 1800, 15, N'Orta', 1),
    (N'ASP.NET Core', N'Web API geliştirme', 2, 1500, 10, N'Orta', 1),
    (N'API Geliştirme', N'REST API geliştirme', 3, 2000, 12, N'Orta', 0),
    (N'Mikroservisler', N'Mikroservis mimarisi', 3, 2500, 10, N'İleri', 0),
    (N'Veri Analizi', N'Veri analizine giriş', 2, 900, 20, N'İleri', 1);
GO

SELECT
    c.Title AS CourseName,
    c.Capacity AS CourseCapacity,
    COUNT(e.Id) AS EnrollmentCount
FROM Courses c
LEFT JOIN Enrollments e ON c.Id = e.CourseId
GROUP BY c.Id, c.Title, c.Capacity
ORDER BY c.Id;


SELECT
    Title AS CourseName,
    Price AS CoursePrice,
    Level AS CourseLevel
FROM Courses
WHERE IsPublished = 1
ORDER BY Price DESC;

SELECT
    Title AS CourseName,
    Price AS CoursePrice,
    Level AS CourseLevel
FROM Courses
WHERE Price BETWEEN 500 AND 1500
  AND (Level = N'Başlangıç' OR Level = N'Orta');



SELECT
    c.Title AS CourseName,
    i.Name AS InstructorName,
    c.Price AS CoursePrice
FROM Courses c
INNER JOIN Instructors i
    ON c.InstructorId = i.Id;



SELECT
    i.Name AS InstructorName,
    COUNT(c.Id) AS CourseCount
FROM Instructors i
LEFT JOIN Courses c
    ON i.Id = c.InstructorId
GROUP BY i.Id, i.Name
ORDER BY CourseCount DESC;


SELECT
    c.Title AS CourseName,
    c.Price AS CoursePrice,
    c.Capacity AS CourseCapacity
FROM Courses c
LEFT JOIN Enrollments e
    ON c.Id = e.CourseId
WHERE c.IsPublished = 1
  AND e.Id IS NULL;

  SELECT
    c.Title AS CourseName,
    c.Price AS CoursePrice
FROM Courses c
WHERE c.IsPublished = 1
  AND NOT EXISTS
  (
      SELECT 1
      FROM Enrollments e
      WHERE e.CourseId = c.Id
  );


SELECT
    c.Title AS CourseName,
    c.Capacity AS CourseCapacity,
    COUNT(e.Id) AS EnrollmentCount,
    CAST(COUNT(e.Id) * 100.0 / c.Capacity AS DECIMAL(5,2))
        AS OccupancyPercentage
FROM Courses c
LEFT JOIN Enrollments e
    ON c.Id = e.CourseId
GROUP BY c.Id, c.Title, c.Capacity
ORDER BY OccupancyPercentage DESC;

SELECT
    c.Title AS CourseName,
    COALESCE(
        CONVERT(NVARCHAR(20),
            CAST(AVG(CAST(e.Score AS DECIMAL(10,2))) AS DECIMAL(10,2))
        ),
        N'Henüz puan yok'
    ) AS AverageScore
FROM Courses c
LEFT JOIN Enrollments e
    ON c.Id = e.CourseId
GROUP BY c.Id, c.Title
ORDER BY c.Title;

SELECT
    c.Title AS CourseName,
    COUNT(e.Id) AS EnrollmentCount
FROM Courses c
INNER JOIN Enrollments e
    ON c.Id = e.CourseId
GROUP BY c.Id, c.Title
HAVING COUNT(e.Id) >= 3
ORDER BY EnrollmentCount DESC;


SELECT
    s.Name AS StudentName,
    COUNT(e.CourseId) AS CourseCount
FROM Students s
INNER JOIN Enrollments e
    ON s.Id = e.StudentId
GROUP BY s.Id, s.Name
HAVING COUNT(e.CourseId) > 1
ORDER BY CourseCount DESC;



SELECT
    COALESCE(s.City, N'Belirtilmemiş') AS CityName,
    COUNT(s.Id) AS StudentCount
FROM Students s
GROUP BY COALESCE(s.City, N'Belirtilmemiş')
ORDER BY StudentCount DESC;


SELECT
    s.Name AS StudentName,
    ISNULL(SUM(c.Price), 0) AS TotalCoursePrice
FROM Students s
LEFT JOIN Enrollments e
    ON s.Id = e.StudentId
LEFT JOIN Courses c
    ON e.CourseId = c.Id
GROUP BY s.Id, s.Name
ORDER BY TotalCoursePrice DESC;


SELECT
    c.Title AS CourseName,
    c.Level AS CourseLevel,
    c.Price AS CoursePrice
FROM Courses c
WHERE c.Price >
(
    SELECT AVG(c2.Price)
    FROM Courses c2
    WHERE c2.Level = c.Level
)
ORDER BY c.Price DESC;



SELECT
    c.Title AS CourseName,
    c.Capacity AS CourseCapacity,
    COUNT(e.Id) AS EnrollmentCount
FROM Courses c
INNER JOIN Enrollments e
    ON c.Id = e.CourseId
GROUP BY c.Id, c.Title, c.Capacity
HAVING COUNT(e.Id) = c.Capacity;


SELECT
    i.Name AS InstructorName,
    ISNULL(
        SUM(
            c.Price *
            CASE
                WHEN e.Id IS NOT NULL THEN 1
                ELSE 0
            END
        ),
        0
    ) AS TotalRevenue
FROM Instructors i
LEFT JOIN Courses c
    ON i.Id = c.InstructorId
LEFT JOIN Enrollments e
    ON c.Id = e.CourseId
GROUP BY i.Id, i.Name
ORDER BY TotalRevenue DESC;


SELECT
    Id AS CourseId,
    Title AS CourseName,
    Price AS CurrentPrice,
    Price * 1.10 AS NewPrice
FROM Courses
WHERE Level = N'Başlangıç'
  AND IsPublished = 1;

  UPDATE Courses
SET Price = Price * 1.10
WHERE Level = N'Başlangıç'
  AND IsPublished = 1;

  SELECT
    Title AS CourseName,
    Price AS UpdatedPrice
FROM Courses
WHERE Level = N'Başlangıç'
  AND IsPublished = 1;


SELECT
    c.Id AS CourseId,
    c.Title AS CourseName,
    c.IsPublished AS PublishedStatus
FROM Courses c
WHERE c.IsPublished = 0
  AND NOT EXISTS
  (
      SELECT 1
      FROM Enrollments e
      WHERE e.CourseId = c.Id
  );

  DELETE FROM Courses
WHERE IsPublished = 0
  AND NOT EXISTS
  (
      SELECT 1
      FROM Enrollments e
      WHERE e.CourseId = Courses.Id
  );

  SELECT
    c.Id AS CourseId,
    c.Title AS CourseName,
    e.Id AS EnrollmentId,
    e.StudentId AS StudentId
FROM Courses c
INNER JOIN Enrollments e
    ON c.Id = e.CourseId
WHERE c.Id = 1;

DELETE FROM Courses
WHERE Id = 1;

-- Kurs silinmeden önce ona bağlı Enrollment kayıtları silinmeli
-- veya ilişkiler uygun şekilde yeniden düzenlenmelidir.