using System;

namespace Odev5_CourseHub_Ef.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description  { get; set; } = string.Empty;
    public int InstructorId  { get; set; }
    public Instructor? Instructor { get; set; }
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public string Level  { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public string? NullableDescription  { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } 
        = new List<Enrollment>();

}
