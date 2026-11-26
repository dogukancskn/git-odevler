USE master;
GO

CREATE DATABASE CourseHubDb;
GO

USE CourseHubDb;
GO

CREATE TABLE Instructors
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    HireDate DATE NOT NULL
        CONSTRAINT DF_Instructors_HireDate
        DEFAULT CAST(GETDATE() AS DATE),

    CONSTRAINT UQ_Instructors_Email UNIQUE (Email)
);
GO

CREATE TABLE Students
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,

    CONSTRAINT UQ_Students_Email UNIQUE (Email)
);
GO

CREATE TABLE Courses
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500) NULL,
    InstructorId INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Capacity INT NOT NULL,
    Level NVARCHAR(20) NOT NULL,
    IsPublished BIT NOT NULL
        CONSTRAINT DF_Courses_IsPublished DEFAULT 0,

    CONSTRAINT CK_Courses_Price
        CHECK (Price >= 0),

    CONSTRAINT CK_Courses_Capacity
        CHECK (Capacity > 0),

    CONSTRAINT CK_Courses_Level
        CHECK (Level IN (N'Başlangıç', N'Orta', N'İleri')),

    CONSTRAINT FK_Courses_Instructors
        FOREIGN KEY (InstructorId)
        REFERENCES Instructors(Id)
);
GO

CREATE TABLE Enrollments
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    CourseId INT NOT NULL,
    EnrolledAt DATETIME2 NOT NULL
        CONSTRAINT DF_Enrollments_EnrolledAt
        DEFAULT SYSDATETIME(),
    Score INT NULL,

    CONSTRAINT CK_Enrollments_Score
        CHECK (Score IS NULL OR Score BETWEEN 0 AND 100),

    CONSTRAINT FK_Enrollments_Students
        FOREIGN KEY (StudentId)
        REFERENCES Students(Id),

    CONSTRAINT FK_Enrollments_Courses
        FOREIGN KEY (CourseId)
        REFERENCES Courses(Id),

    CONSTRAINT UQ_Enrollments_Student_Course
        UNIQUE (StudentId, CourseId)
);
GO
