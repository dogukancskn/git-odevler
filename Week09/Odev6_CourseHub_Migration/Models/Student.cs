using System;

namespace Odev5_CourseHub_Ef.Models;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? City { get; set; }
    public DateTime JoinedAt  { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } 
        = new  List<Enrollment>();
}
