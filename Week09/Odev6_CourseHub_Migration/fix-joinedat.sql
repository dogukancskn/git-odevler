UPDATE Students
SET JoinedAt = '2025-01-01'
WHERE JoinedAt = '0001-01-01';

SELECT Id, FullName, JoinedAt
FROM Students;

SELECT * FROM Instructor;