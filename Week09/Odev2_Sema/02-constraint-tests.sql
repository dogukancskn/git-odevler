USE CourseHubDb;
GO

-- Eğitmen ekle
INSERT INTO Instructors (Name, Email)
VALUES (N'Ahmet Yılmaz', N'ahmet@example.com');
GO

-- Öğrenciler ekle
INSERT INTO Students (Name, Email)
VALUES
    (N'Ayşe Demir', N'ayse@example.com'),
    (N'Mehmet Kaya', N'mehmet@example.com');
GO

-- Kurs ekle
INSERT INTO Courses
    (Title, Description, InstructorId, Price, Capacity, Level)
VALUES
    (N'SQL Temelleri', N'SQL eğitim kursu', 1, 500, 30, N'Başlangıç');
GO

-- Kurs kaydı ekle
INSERT INTO Enrollments (StudentId, CourseId, Score)
VALUES (1, 1, 85);
GO

INSERT INTO Courses
    (Title, InstructorId, Price, Capacity, Level)
VALUES
    (N'Negatif Fiyat Testi', 1, -100, 20, N'Başlangıç');
GO

INSERT INTO Courses
    (Title, InstructorId, Price, Capacity, Level)
VALUES
    (N'Negatif Fiyat Testi', 1, -100, 20, N'Başlangıç');
GO

INSERT INTO Courses
    (Title, InstructorId, Price, Capacity, Level)
VALUES
    (N'Uzman Kursu', 1, 100, 20, N'Uzman');
GO


INSERT INTO Courses
    (Title, InstructorId, Price, Capacity, Level)
VALUES
    (N'FK Test Kursu', 9999, 100, 20, N'Orta');
GO

INSERT INTO Students (Name, Email)
VALUES (N'Başka Öğrenci', N'ayse@example.com');
GO

INSERT INTO Enrollments (StudentId, CourseId, Score)
VALUES (2, 1, 150);
GO

INSERT INTO Enrollments (StudentId, CourseId, Score)
VALUES (1, 1, 90);
GO


INSERT INTO Students (Name, Email)
VALUES (N'Email Olmayan Öğrenci', NULL);
GO

DELETE FROM Instructors
WHERE Id = 1;
GO

SELECT * FROM Instructors;
SELECT * FROM Students;
SELECT * FROM Courses;
SELECT * FROM Enrollments;

SELECT
    Id,
    Name,
    HireDate
FROM Instructors;

SELECT
    Id,
    Title,
    IsPublished
FROM Courses;

SELECT
    Id,
    StudentId,
    CourseId,
    EnrolledAt,
    Score
FROM Enrollments;